using AduinJember.Configuration;
using AduinJember.Middleware;
using AduinJember.Repositories;
using AduinJember.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Mengambil konfigurasi Supabase dari appsettings.json agar URL dan API key
// tidak ditulis langsung di dalam kode program.
var supabaseSettings = builder.Configuration.GetSection("Supabase").Get<SupabaseSettings>()!;
builder.Services.Configure<SupabaseSettings>(builder.Configuration.GetSection("Supabase"));

// Mendaftarkan AppDbContext sebagai penghubung Entity Framework Core ke
// database PostgreSQL yang dipakai oleh Supabase.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Client ini digunakan service untuk menjalankan fitur Supabase Auth
// seperti register dan login.
builder.Services.AddScoped<Supabase.Client>(_ =>
    new Supabase.Client(
        supabaseSettings.Url,
        supabaseSettings.AnonKey,
        new Supabase.SupabaseOptions { AutoConnectRealtime = false }
    ));

// Konfigurasi autentikasi JWT. Token yang dikirim dari aplikasi client
// harus berasal dari Supabase Auth dan memiliki audience "authenticated".
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = supabaseSettings.Url + "/auth/v1";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            ValidateIssuer = true,
            ValidIssuer = supabaseSettings.Url + "/auth/v1",
            ValidateAudience = true,
            ValidAudience = "authenticated",
            RoleClaimType = "role",
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Repository berisi akses langsung ke database. Controller tidak menyentuh
// database langsung agar struktur kode lebih rapi.
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<ISambatRepository, SambatRepository>();
builder.Services.AddScoped<IGawatRepository, GawatRepository>();
builder.Services.AddScoped<IWoroWoroRepository, WoroWoroRepository>();
builder.Services.AddScoped<IRiwayatRepository, RiwayatRepository>();

// Service berisi aturan bisnis aplikasi, misalnya validasi kategori,
// pengecekan role, dan mapping data ke DTO.
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ISambatService, SambatService>();
builder.Services.AddScoped<IGawatService, GawatService>();
builder.Services.AddScoped<IWoroWoroService, WoroWoroService>();

// Controller menerima HTTP request. Swagger dipakai untuk dokumentasi dan
// pengujian endpoint API dari browser.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Aduin Jember API",
        Version = "v1",
        Description = "Backend API untuk aplikasi pelaporan digital Aduin Jember"
    });

    // Menampilkan tombol Authorize di Swagger UI untuk memasukkan Bearer token.
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Masukkan JWT token dari Supabase. Contoh: Bearer eyJhbG..."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// CORS mengizinkan aplikasi frontend, misalnya Flutter Web, mengakses API ini.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// Setelah semua dependency didaftarkan, aplikasi ASP.NET dibangun.
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Aduin Jember API v1");
    c.RoutePrefix = string.Empty; // Swagger tampil di root URL, contoh: http://localhost:xxxx
});

app.UseCors("AllowAll");

// Urutan middleware penting:
// 1. ExceptionMiddleware menangkap error agar response tetap berbentuk JSON.
// 2. JwtMiddleware membaca token untuk menambahkan data user dan role.
// 3. Authentication dan Authorization menjalankan proteksi endpoint.
// 4. MapControllers mengarahkan request ke controller yang sesuai.
app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<JwtMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
