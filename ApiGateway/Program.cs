using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Net.Http;
using System.Net;
using System;

// For local development only: disable SocketsHttpHandler so the ServicePointManager
// ServerCertificateValidationCallback is honored by HttpClient handlers created by the framework.
// Prefer `dotnet dev-certs https --trust` or proper handler configuration instead of this in real projects.
//AppContext.SetSwitch("System.Net.Http.UseSocketsHttpHandler", false);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var proxyBuilder = builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// In development accept untrusted SSL certs for backend services (dev only)
//if (builder.Environment.IsDevelopment())
//{
//    // For local development accept untrusted SSL certs for backend services (dev only).
//    // Using ServicePointManager here keeps the change local and simpler for this sample.
//    // Prefer `dotnet dev-certs https --trust` or proper handler configuration for real projects.
//    ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
//}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = "microservice-auth",
        ValidAudience = "microservice-api", 
        IssuerSigningKey =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"))
    };
});

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Keep existing OpenAPI convenience (maps minimal OpenAPI endpoints)
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Enable Swagger UI in development
    app.UseSwagger();
    app.UseSwaggerUI();

    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Ensure authentication runs before authorization so JWTs are validated
app.UseAuthentication();
app.UseAuthorization();

app.MapReverseProxy();
app.MapControllers();

app.Run();
