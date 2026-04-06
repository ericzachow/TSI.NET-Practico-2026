using Microsoft.EntityFrameworkCore;
using TSI.Practico.Web.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar la conexión a SQL Express (la que verificamos antes)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// --- SECCIÓN DE SERVICIOS (Antes del builder.Build()) ---
builder.Services.AddControllersWithViews(); // Ya lo tienes para MVC
builder.Services.AddEndpointsApiExplorer(); // <--- AGREGAR ESTA
builder.Services.AddSwaggerGen();           // <--- AGREGAR ESTA

var app = builder.Build();

/// 1. Esto ya lo tienes (Configuración de errores para Producción)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 2. AGREGA ESTO AQUÍ (Configuración de Swagger para Desarrollo)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TSI Practico API v1");
    });
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();