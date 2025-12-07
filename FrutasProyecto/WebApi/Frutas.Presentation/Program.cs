// USINGS NECESARIOS (Asegúrate de que tus paquetes NuGet estén instalados)
using Frutas.Domain.Interfaces;
// using Frutas.Infrastructure.Persistence; (se evita el using para prevenir ambigüedades de tipos)
using Frutas.Infrastructure.Interfaces; 
using Frutas.Application.Interfaces;
using Frutas.Application.UseCases;
using Frutas.Infrastructure.Services;
using FluentValidation;
using Frutas.Application.Models.Requests;
using Frutas.Application.Validators;

using System.Text;
using Serilog;
using Prometheus;
using System.Linq;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Hosting.Server;
using System.Diagnostics;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models; 

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // ====================================================================
        // PASO 1: REGISTRO DE SERVICIOS
        // ====================================================================

        builder.Services.AddControllers();

// 1. Configuración de Swagger/OpenAPI (Con botón Authorize)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Frutas API", Version = "v1" });
    
    // Configuración para el botón 'Authorize'
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Ingresa el token JWT de esta forma: Bearer {tu token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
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
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});

// 2. INYECCIÓN DE DEPENDENCIAS (INFRAESTRUCTURA - Dapper)
builder.Services.AddScoped<IDbConnectionFactory, Frutas.Infrastructure.Persistence.SqlDbConnectionFactory>();
builder.Services.AddScoped<Frutas.Domain.Interfaces.IFruitRepository, Frutas.Infrastructure.Persistence.MsSqlFruitRepository>();
builder.Services.AddScoped<Frutas.Domain.Interfaces.IUserRepository, Frutas.Infrastructure.Persistence.MsSqlUserRepository>();

// 3. INYECCIÓN DE DEPENDENCIAS (APPLICATION - Casos de Uso y Servicios)
builder.Services.AddScoped<IGetAllFruitsQuery, GetAllFruitsQuery>();
builder.Services.AddScoped<ILoginUseCase, LoginUseCase>();
// User use-cases
builder.Services.AddScoped<ICreateUserUseCase, CreateUserUseCase>();
builder.Services.AddScoped<IGetUserByUsernameQuery, GetUserByUsernameQuery>();
builder.Services.AddScoped<IUpdateUserUseCase, UpdateUserUseCase>();
builder.Services.AddScoped<IDeleteUserUseCase, DeleteUserUseCase>();
    // Registrar el validador de LoginRequest
    builder.Services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();


// 4. CONFIGURACIÓN DE SEGURIDAD (JWT)
var configuration = builder.Configuration;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = configuration["JwtSettings:Issuer"] ?? "FrutasAPI.Issuer",
            ValidAudience = configuration["JwtSettings:Audience"] ?? "FrutasAPI.Audience",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:SecretKey"] ?? "SuperSecretoDe256bitsParaJWT"))
        };
    });

// NUEVO: Health checks para /api/metrics
builder.Services.AddHealthChecks();

builder.Services.AddAuthorization();


        // Configurar Serilog (Console + Seq opcional)
        builder.Host.UseSerilog((context, services, configuration) =>
        {
            configuration
                .Enrich.FromLogContext()
                .WriteTo.Console();

            var seqUrl = Environment.GetEnvironmentVariable("SEQ_URL") ?? context.Configuration["Seq:Url"];
            if (!string.IsNullOrEmpty(seqUrl))
            {
                configuration.WriteTo.Seq(seqUrl);
            }
        });

        var app = builder.Build();

        // ====================================================================
        // PASO 2: CONFIGURACIÓN DEL MIDDLEWARE (Pipeline de peticiones)
        // ====================================================================

        // Swagger configurado SOLO en Development.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // MIDDLEWARE DE SEGURIDAD: Deben ir en este orden y antes de app.MapControllers()
        app.UseAuthentication();
        app.UseAuthorization(); 

        // Map health checks
        app.MapHealthChecks("/api/metrics");

        // Metrics: prometheus-net middleware (exposes /metrics)
        app.UseHttpMetrics();
        app.UseMetricServer();

        app.MapControllers();

        // --- Mostrar link(s) de Swagger al iniciar ---
        try
        {
            var server = app.Services.GetService(typeof(Microsoft.AspNetCore.Hosting.Server.IServer)) as Microsoft.AspNetCore.Hosting.Server.IServer;
            var serverAddresses = server?.Features.Get<IServerAddressesFeature>()?.Addresses;
            var urlsToShow = new List<string>();

            if (serverAddresses != null && serverAddresses.Any())
            {
                foreach (var addr in serverAddresses)
                {
                    // Normalizar y añadir ruta Swagger
                    var swagger = addr.TrimEnd('/') + "/swagger/index.html";
                    urlsToShow.Add(swagger);
                }
            }
            else
            {
                // Intentar leer variable de entorno ASPNETCORE_URLS
                var envUrls = Environment.GetEnvironmentVariable("ASPNETCORE_URLS") ?? configuration["ASPNETCORE_URLS"];
                if (!string.IsNullOrEmpty(envUrls))
                {
                    foreach (var part in envUrls.Split(';', StringSplitOptions.RemoveEmptyEntries))
                    {
                        urlsToShow.Add(part.TrimEnd('/') + "/swagger/index.html");
                    }
                }
            }

            if (!urlsToShow.Any())
            {
                // Fallback por defecto
                urlsToShow.Add("http://localhost:5000/swagger/index.html");
            }

            Console.WriteLine("\n--- Swagger disponible en: ---");
            foreach (var u in urlsToShow)
            {
                Console.WriteLine(u);
            }
            Console.WriteLine("--- (Abre el link en tu navegador) ---\n");

            // Intentar abrir automáticamente la primera URL en el navegador
            try
            {
                if (app.Environment.IsDevelopment() && urlsToShow.Any())
                {
                    var first = urlsToShow.First();
                    var psi = new ProcessStartInfo
                    {
                        FileName = first,
                        UseShellExecute = true
                    };
                    Process.Start(psi);
                }
            }
            catch
            {
                // Ignorar si no es posible abrir el navegador (entornos CI o sin UI)
            }
        }
        catch
        {
            // No hacer nada si falla la obtención de direcciones
        }

        app.Run();
    }
}