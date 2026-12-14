using TecladoAlfabeticoWeb.Components;

var builder = WebApplication.CreateBuilder(args);

// Codespaces: escuchar en todas las interfaces por el puerto 8080,
// que es el puerto que el Codespace reenvía al navegador.
builder.WebHost.UseUrls("http://0.0.0.0:8080");

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Sin UseHttpsRedirection: en Codespaces el HTTPS lo termina la URL reenviada
// y la app escucha por HTTP en el puerto 8080.
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
