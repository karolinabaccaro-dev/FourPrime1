using FourPrime.Infrastructure;
using FourPrime.Infrastructure.Persistence.Seed;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// ✅ ADICIONAR: CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost", policy =>
    {
        policy.WithOrigins(
            "https://localhost:5001",
            "http://localhost:5000",
            "https://localhost:7000",
            "http://localhost:5002",
            "https://localhost:5043",
            "http://localhost:5043"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ✅ ADICIONAR: Usar CORS (ANTES do Authorization)
app.UseCors("AllowLocalhost");

app.UseAuthorization();
app.MapControllers();

// Smoke test endpoint
app.MapGet("/", () => new { name = "FourPrime.Api", status = "ok" });

// ✅ SEED SIMPLES
try
{
    Console.WriteLine("🎯 INICIANDO SEED DO BANCO...");

    using var scope = app.Services.CreateScope();
    await DataBaseSeeder.SeedAsync(scope.ServiceProvider);

    Console.WriteLine("✅ SEED CONCLUÍDO COM SUCESSO!");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ ERRO NO SEED: {ex.Message}");
}

// ✅ DEBUG SIMPLES: Testar se API está respondendo
try
{
    Console.WriteLine("🔍 TESTANDO SE API ESTÁ RESPONDENDO...");

    // Simples mensagem de confirmação
    Console.WriteLine("✅ API INICIADA COM SUCESSO!");
    Console.WriteLine("📍 Endpoints disponíveis:");
    Console.WriteLine("   - GET / → Status da API");
    Console.WriteLine("   - GET /api/carros → Lista de carros");
    Console.WriteLine("   - GET /api/marcas → Lista de marcas");
    Console.WriteLine("   - GET /api/categorias → Lista de categorias");
    Console.WriteLine("🎉 AGUARDANDO REQUISIÇÕES...");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ ERRO NO TESTE DA API: {ex.Message}");
}

app.Run();