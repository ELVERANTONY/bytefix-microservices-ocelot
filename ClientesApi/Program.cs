using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var jwt = builder.Configuration.GetSection("Jwt");
var clave = jwt["Clave"] ?? throw new InvalidOperationException(
    "Falta Jwt:Clave. Configúrala mediante la variable de entorno Jwt__Clave.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.TokenValidationParameters =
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
builder.Services.AddAuthorization();

var clientes = new List<Cliente>
{
    new(1, "María Quispe", "maria.quispe@bytefix.pe", "999111222"),
    new(2, "Carlos Flores", "carlos.flores@bytefix.pe", "988333444"),
    new(3, "Elena Ramos", "elena.ramos@bytefix.pe", "977555666")
};

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/clientes", () => Results.Ok(clientes)).RequireAuthorization();

app.MapGet("/api/clientes/{id:int}", (int id) =>
    clientes.FirstOrDefault(cliente => cliente.Id == id) is { } cliente
        ? Results.Ok(cliente)
        : Results.NotFound(new { mensaje = $"No se encontró el cliente con Id {id}." }))
    .RequireAuthorization();

app.Run();

record Cliente(int Id, string NombreCompleto, string Correo, string Telefono);
