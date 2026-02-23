// ======================================================
// USING - CAPAS APPLICATION
// ======================================================

// JWT
using Application.Authentication.Jwt.Interface;
using Application.Authentication.Jwt.Service;

// GOOGLE
using Application.Authentication.Google.Interface;
using Application.Authentication.Google.Service;


// ======================================================
// USING - INFRASTRUCTURE
// ======================================================

using Infrastructure.Authentication.Repository;
using Infrastructure.Authentication.Service;
using Infrastructure.Data;


// ======================================================
// USING - ASP.NET CORE
// ======================================================

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;


// ======================================================
// CREAR BUILDER
// ======================================================

var builder = WebApplication.CreateBuilder(args);


// ======================================================
// CONFIGURACIÓN DE SERVICIOS
// ======================================================


// ------------------------------------------------------
// 1️⃣ Controllers
// ------------------------------------------------------
builder.Services.AddControllers();


// ------------------------------------------------------
// 2️⃣ DbContext - SQL Server
// ------------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));


// ------------------------------------------------------
// 3️⃣ Repositorios
// ------------------------------------------------------
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();


// ------------------------------------------------------
// 4️⃣ Servicios de Authentication
// ------------------------------------------------------

// Hasher de password
builder.Services.AddScoped<IPasswordHasher, PasswordHasherService>();

// Servicio JWT (login normal)
builder.Services.AddScoped<IAuthService, AuthService>();

// 🔥 Servicio GOOGLE (AQUÍ ESTABA EL PROBLEMA)
//builder.Services.AddScoped<IAuthServiceGoogle, AuthServiceGoogle>();
builder.Services.AddScoped<IAuthServiceGoogle>(provider =>
{
    var usuarioRepo = provider.GetRequiredService<IUsuarioRepositorio>();
    var jwtService = provider.GetRequiredService<IJwtService>();
    var configuration = provider.GetRequiredService<IConfiguration>();

    var clientId = configuration["GoogleSettings:ClientId"]!;

    return new AuthServiceGoogle(usuarioRepo, jwtService, clientId);
});

// ------------------------------------------------------
// 5️⃣ Configuración JWT
// ------------------------------------------------------
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

builder.Services.AddScoped<IJwtService>(provider =>
    new JwtService(
        secretKey!,
        jwtSettings["Issuer"]!,
        jwtSettings["Audience"]!,
        int.Parse(jwtSettings["ExpirationMinutes"]!)
    )
);


// ------------------------------------------------------
// 6️⃣ Autenticación JWT
// ------------------------------------------------------
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey!))
    };
});


// ------------------------------------------------------
// 7️⃣ Autorización
// ------------------------------------------------------
builder.Services.AddAuthorization();


// ======================================================
// SWAGGER + JWT (BOTÓN AUTHORIZE)
// ======================================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    // Documento base
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "APPRO API",
        Version = "v1",
        Description = "API con autenticación JWT + Google"
    });

    // 🔐 Definición del esquema Bearer
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Ingrese el token JWT así: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    // 🔐 Aplicar esquema globalmente
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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


// ======================================================
// CONSTRUIR APP
// ======================================================

var app = builder.Build();


// ======================================================
// PIPELINE HTTP
// ======================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ⚠ IMPORTANTE:
// Authentication siempre antes que Authorization
app.UseAuthentication();
app.UseAuthorization();

// Mapear controllers
app.MapControllers();

app.Run();