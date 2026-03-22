using Microsoft.EntityFrameworkCore;
using SociosDev.API.Models; // Importante para que encuentre el Context

var builder = WebApplication.CreateBuilder(args);

// 1. Agregar Servicios
builder.Services.AddControllers();

// 2. Configurar la Base de Datos con el nombre CORRECTO
builder.Services.AddDbContext<DbA44a50SociosdevContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. CORS para Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// 4. Configurar el Pipeline
app.UseCors("PermitirTodo");
app.UseAuthorization();
app.MapControllers();

app.Run();