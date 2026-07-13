using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using proyecto_zoologico.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ZoologicoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexDB")));

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key no está configurado");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "zoologico-api";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "zoologico-client";
var signingKey = new SymmetricSecurityKey(SHA256.HashData(Encoding.UTF8.GetBytes(jwtKey)));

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
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = signingKey
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ZoologicoContext>();

    try
    {
        dbContext.Database.CanConnect();
        dbContext.Database.EnsureCreated();
        Console.WriteLine("Conexión a la base de datos establecida correctamente.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"No se pudo conectar a la base de datos: {ex.Message}");
    }
}

app.UseExceptionHandler(c => c.Run(async context =>
{
    var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>()?.Error;
    context.Response.StatusCode = 500;
    context.Response.ContentType = "application/json";
    
    var response = new 
    { 
        mensaje = "Ocurrió un error inesperado en el servidor.",
        detalle = app.Environment.IsDevelopment() ? exception?.Message : null 
    };
    
    await context.Response.WriteAsJsonAsync(response);
}));

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
