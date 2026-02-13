using FourPrime.Infrastructure;
using FourPrime.Infrastructure.Persistence;
using FourPrime.Web.Services;
using FourPrime.Web.Areas.Admin.Services;
using Microsoft.EntityFrameworkCore;
using FourPrime.Web.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ✅ ATUALIZAR: Usar AddInfrastructure do projeto Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// ✅ ADICIONAR: Session para manter estado
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ✅ CORREÇÃO COMPLETA: HttpClient que NÃO redireciona para HTTPS
builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5138/"); // ← FORÇAR HTTP explicitamente
    client.DefaultRequestHeaders.Add("Accept", "application/json");
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    // ✅ IGNORAR ERROS DE SSL
    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true,
    // ✅ IMPEDIR REDIRECIONAMENTO AUTOMÁTICO PARA HTTPS
    AllowAutoRedirect = false
});

// ✅ ADICIONAR: Serviços customizados
builder.Services.AddScoped<DashboardService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// ✅ ADICIONAR: Session
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

// ✅ MANTER: Rota para a área Admin
app.MapAreaControllerRoute(
    name: "Admin",
    areaName: "Admin",
    pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}");

// ✅ MANTER: Rota default
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ✅ ATUALIZAR: Seed completo do banco
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        // ✅ USAR: DataBaseSeeder completo do Infrastructure
        await FourPrime.Infrastructure.Persistence.Seed.DataBaseSeeder.SeedAsync(services);
        Console.WriteLine("Seed do banco concluído com sucesso!");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Erro ao executar seed do banco durante a inicialização.");
    }
}

// DEBUG: Testar conexão com API
using (var scope = app.Services.CreateScope())
{
    try
    {
        var apiClient = scope.ServiceProvider.GetRequiredService<IApiClient>();

        Console.WriteLine("🔍 TESTANDO CONEXÃO COM API...");

        // Testar cada endpoint
        var marcas = await apiClient.GetMarcasAsync();
        Console.WriteLine($"✅ Marcas: {marcas.Count} encontradas");

        var categorias = await apiClient.GetCategoriasAsync();
        Console.WriteLine($"✅ Categorias: {categorias.Count} encontradas");

        var carros = await apiClient.GetCarrosAsync(new CatalogFilterModel());
        Console.WriteLine($"✅ Carros: {carros.Count} encontrados");

        Console.WriteLine("🎉 CONEXÃO COM API FUNCIONANDO!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ ERRO NA CONEXÃO COM API: {ex.Message}");
        if (ex.InnerException != null)
        {
            Console.WriteLine($"🔍 Detalhe: {ex.InnerException.Message}");
        }
    }
}

app.Run();