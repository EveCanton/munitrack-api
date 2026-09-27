using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json.Serialization;
using Application.Interfaces;
using Application.Services;
using Domain.Enum;
using Domain.Interfaces;
using Infrastructure;
using Infrastructure.ExternalServices;
using Infrastructure.Repository;
using Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MuniTrack_API;
using MuniTrack_API.Health;
using MuniTrack_API.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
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

builder.Services.AddDbContext<MuniDbContext>((services, options) =>
{
    var connectionString = services.GetRequiredService<IConfiguration>()
        .GetConnectionString("MuniAPIDBConnectionString")
        ?? throw new InvalidOperationException("Falta configurar la conexión de SQLite.");
    options.UseSqlite(connectionString);
});

builder.Services.AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection(JwtSettings.SectionName))
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.Issuer), "Authentication:Issuer es obligatorio.")
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.Audience), "Authentication:Audience es obligatorio.")
    .Validate(settings => settings.SecretForKey.Length >= 32,
        "Authentication:SecretForKey debe tener al menos 32 caracteres.")
    .Validate(settings => settings.ExpirationMinutes > 0, "La duración del token debe ser positiva.")
    .ValidateOnStart();
builder.Services.Configure<SysAdminSettings>(
    builder.Configuration.GetSection(SysAdminSettings.SectionName));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<Microsoft.Extensions.Options.IOptions<JwtSettings>>((options, jwtOptions) =>
    {
        var jwtSettings = jwtOptions.Value;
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
builder.Services.AddSingleton<ITokenService, JwtTokenService>();
builder.Services.AddScoped<SysAdminSeeder>();

builder.Services.AddHttpClient<IGeographyService, GeorefClient>(client =>
    {
        client.BaseAddress = new Uri(builder.Configuration["Georef:BaseUrl"]
            ?? "https://apis.datos.gob.ar/georef/api/v2.0/");
        client.DefaultRequestHeaders.UserAgent.ParseAdd("MuniTrack/1.0");
    })
    .AddPolicyHandler(GeorefResiliencePolicies.CreateCircuitBreakerPolicy())
    .AddPolicyHandler(GeorefResiliencePolicies.CreateRetryPolicy())
    .AddPolicyHandler(GeorefResiliencePolicies.CreateTimeoutPolicy());

builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("sqlite");
builder.Services.AddApplicationInsightsTelemetry();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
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
app.MapHealthChecks("/health").AllowAnonymous();

await app.InitializeDatabaseAsync();
await app.RunAsync();

public partial class Program;
