using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// El gateway es el único punto de entrada del cliente. Las rutas se declaran
// fuera del código para cambiar destinos sin modificar los microservicios.
// En la nube (Production) se usa ocelot.Production.json, que apunta a las URLs
// HTTPS públicas de los microservicios; en local, ocelot.json con localhost.
var archivoOcelot = builder.Environment.IsProduction() ? "ocelot.Production.json" : "ocelot.json";
builder.Configuration.AddJsonFile(archivoOcelot, optional: false, reloadOnChange: true);

var jwt = builder.Configuration.GetSection("Jwt");
var clave = jwt["Clave"] ?? throw new InvalidOperationException(
    "Falta Jwt:Clave. Configúrala mediante la variable de entorno Jwt__Clave.");

builder.Services.AddAuthentication()
    .AddJwtBearer("Bearer", options => options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Emisor"],
            ValidateAudience = true,
            ValidAudience = jwt["Audiencia"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)),
            ClockSkew = TimeSpan.Zero
        });

builder.Services.AddOcelot();

var app = builder.Build();

await app.UseOcelot();

app.Run();
