using Microsoft.EntityFrameworkCore;
using ProyectoGymPlan.Controllers;
using ProyectoGymPlan.Data;
using ProyectoGymPlan.Web.Services;
using ProyectoGymPlanWeb.Components; // Si sale en rojo, cámbielo por el nombre exacto de su proyecto Web + .Components

var builder = WebApplication.CreateBuilder(args);

// 1. TODOS los builder.Services van AQUÍ ARRIBA (antes de builder.Build)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<GymPlanDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexionSqlServer")));

builder.Services.AddScoped<UsuarioController>();
builder.Services.AddScoped<AdministracionController>();
builder.Services.AddScoped<AdministracionUsuariosService>();
builder.Services.AddScoped<FiltroEstadisticas>();
builder.Services.AddScoped<Notificaciones>();
builder.Services.AddScoped<SesionService>();

// 2. Aquí se construye la app (después de esta línea NO puede ir ningún builder.Services)
var app = builder.Build();

// 3. Inicializar Base de Datos en SSMS
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GymPlanDbContext>();
    GeneraDatos.InicializarBaseDeDatos(db);
}

// 4. Configuración del servidor web Blazor
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();