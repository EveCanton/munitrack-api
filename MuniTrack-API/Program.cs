using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json.Serialization;
using Application.Common;
using Application.Interfaces;
using Application.Services;
using Domain.Enum;
using Domain.Interfaces;
using Infrastructure;
using Infrastructure.ExternalServices;
using Infrastructure.Repository;
using Infrastructure.Security;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MuniTrack_API;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Ingresá el token JWT obtenido al iniciar sesión."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
        }] = Array.Empty<string>()
    });
});

if (builder.Configuration["DatabaseProvider"] == "SqlServer")
{
    builder.Services.AddDbContext<MuniDbContext, SqlServerMuniDbContext>((services, options) =>
    {
        var connectionString = services.GetRequiredService<IConfiguration>()
            .GetConnectionString("MuniAPIDBConnectionString")
            ?? throw new InvalidOperationException("Falta configurar la conexión de SQL Server.");
        options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure());
    });
}
else
{
    builder.Services.AddDbContext<MuniDbContext>((services, options) =>
    {
        var connectionString = services.GetRequiredService<IConfiguration>()
            .GetConnectionString("MuniAPIDBConnectionString")
            ?? throw new InvalidOperationException("Falta configurar la conexión de SQLite.");
        options.UseSqlite(connectionString);
    });
}

var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
    ?? new JwtSettings();

if (string.IsNullOrWhiteSpace(jwtSettings.Issuer) || string.IsNullOrWhiteSpace(jwtSettings.Audience))
{
    throw new InvalidOperationException("Authentication:Issuer y Authentication:Audience son obligatorios.");
}

if (jwtSettings.SecretForKey.Length < 32)
{
    throw new InvalidOperationException("Authentication:SecretForKey debe tener al menos 32 caracteres.");
}

if (!builder.Environment.IsDevelopment())
{
    var secretPath = $"{JwtSettings.SectionName}:{nameof(JwtSettings.SecretForKey)}";
    var usesLocalSecret = ((IConfigurationRoot)builder.Configuration).Providers
        .OfType<JsonConfigurationProvider>()
        .Any(provider => provider.Source.Path == "appsettings.json" &&
            provider.TryGet(secretPath, out var localSecret) && localSecret == jwtSettings.SecretForKey);

    if (usesLocalSecret)
    {
        throw new InvalidOperationException(
            "Fuera de Development, Authentication:SecretForKey debe configurarse con una clave distinta a la local.");
    }
}

if (jwtSettings.ExpirationMinutes <= 0)
{
    throw new InvalidOperationException("La duración del token debe ser positiva.");
}

builder.Services.AddSingleton(jwtSettings);
builder.Services.Configure<SysAdminSettings>(
    builder.Configuration.GetSection(SysAdminSettings.SectionName));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretForKey)),
            RoleClaimType = "role",
            NameClaimType = JwtRegisteredClaimNames.Sub,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AuthorizationPolicies.MunicipalAccess, policy =>
        policy.RequireRole(Role.SysAdmin.ToString(), Role.OperatorElite.ToString(), Role.OperatorBasic.ToString()));
    options.AddPolicy(AuthorizationPolicies.OperatorManagement, policy =>
        policy.RequireRole(Role.SysAdmin.ToString(), Role.OperatorElite.ToString()));
    options.AddPolicy(AuthorizationPolicies.CitizenAccess, policy =>
        policy.RequireRole(Role.Citizen.ToString()));
});

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
{
    if (allowedOrigins.Length > 0)
    {
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
    }
}));

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IOperatorService, OperatorService>();
builder.Services.AddScoped<ICitizenService, CitizenService>();
builder.Services.AddScoped<IIncidenceService, IncidenceService>();
builder.Services.AddScoped<IAreaService, AreaService>();
builder.Services.AddScoped<IOperatorRepository, OperatorRepository>();
builder.Services.AddScoped<ICitizenRepository, CitizenRepository>();
builder.Services.AddScoped<IIncidenceRepository, IncidenceRepository>();
builder.Services.AddScoped<IAreaRepository, AreaRepository>();
builder.Services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
builder.Services.AddSingleton<ITemporaryPasswordGenerator, TemporaryPasswordGenerator>();
builder.Services.AddScoped<SysAdminSeeder>();

builder.Services.AddHttpClient<IGeographyService, GeorefClient>(client =>
    {
        client.BaseAddress = new Uri(builder.Configuration["Georef:BaseUrl"]
            ?? "https://apis.datos.gob.ar/georef/api/v2.0/");
        client.Timeout = TimeSpan.FromSeconds(20);
        client.DefaultRequestHeaders.UserAgent.ParseAdd("MuniTrack/1.0");
    })
    .AddPolicyHandler(GeorefResiliencePolicies.CreateCircuitBreakerPolicy())
    .AddPolicyHandler(GeorefResiliencePolicies.CreateRetryPolicy());

var app = builder.Build();

app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    var (status, title) = exception switch
    {
        ValidationException => (StatusCodes.Status400BadRequest, exception.Message),
        UnauthorizedException or UnauthorizedAccessException =>
            (StatusCodes.Status401Unauthorized, exception.Message),
        ForbiddenException => (StatusCodes.Status403Forbidden, exception.Message),
        NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
        ConflictException => (StatusCodes.Status409Conflict, exception.Message),
        DbUpdateException => (StatusCodes.Status409Conflict, "Los datos entran en conflicto con un registro existente."),
        ExternalServiceException => (StatusCodes.Status503ServiceUnavailable, exception.Message),
        _ => (StatusCodes.Status500InternalServerError, "Ocurrió un error inesperado.")
    };

    await Results.Problem(title: title, statusCode: status).ExecuteAsync(context);
}));
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await app.InitializeDatabaseAsync();
await app.RunAsync();

public partial class Program;
