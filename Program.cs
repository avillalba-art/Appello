using Appello.Web.Components;
using Appello.Web.Data;
using Appello.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Blazor con componentes interactivos del lado del servidor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// DbContext con SQL Server. Se usa una "factory" porque en Blazor Server un mismo
// circuito vive mucho tiempo y es más seguro crear un DbContext por operación.
builder.Services.AddDbContextFactory<AppelloDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AppelloDb")));

// Inicio de sesión con cookie. Hay dos roles: "Administrador" (personal) y "Cliente".
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.Cookie.Name = "Appello.Auth";
        opciones.Cookie.HttpOnly = true;
        opciones.LoginPath = "/ingresar";
        opciones.AccessDeniedPath = "/ingresar";
        opciones.ExpireTimeSpan = TimeSpan.FromHours(8);
        opciones.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// Servicios de lógica de negocio
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IInteresService, InteresService>();
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

// Crea el primer administrador si todavía no existe (requiere que la BD ya esté creada)
await using (var alcance = app.Services.CreateAsyncScope())
{
    try
    {
        await DatosIniciales.AsegurarAdministradorAsync(alcance.ServiceProvider, app.Configuration);
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "No se pudo crear el administrador inicial. ¿Ya ejecutaste Update-Database?");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// Cerrar sesión (se llama con un formulario POST desde el encabezado)
app.MapPost("/salir", async (HttpContext http) =>
{
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
