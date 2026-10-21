using MaasHesaplama.Application.Interfaces;
using MaasHesaplama.Application.Services;
using MaasHesaplama.Infrastructure.Repositories;
using MaasHesaplama.Infrastructure.SeedData;

var builder = WebApplication.CreateBuilder(args);

// --- CORS (frontend farklı bir port/origin'den çağıracağı için) ---
const string corsPolicy = "FrontendPolicy";
builder.Services.AddCors(options =>
{
    options.AddPolicy(corsPolicy, policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// --- Katmanları DI konteynerine kaydet (composition root burasıdır) ---
var seedKlasoru = Path.Combine(AppContext.BaseDirectory, "SeedData");
builder.Services.AddSingleton(new SeedDataStore(seedKlasoru));

builder.Services.AddScoped<IKadroUnvaniRepository, SeedKadroUnvaniRepository>();
builder.Services.AddScoped<IKatsayilarRepository, SeedKatsayilarRepository>();
builder.Services.AddScoped<IPuanRepository, SeedPuanRepository>();
builder.Services.AddScoped<IMaasHesaplamaService, MaasHesaplamaService>();
builder.Services.AddScoped<IDereceKademeHesaplamaService, DereceKademeHesaplamaService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(corsPolicy);

app.MapControllers();

app.Run();
