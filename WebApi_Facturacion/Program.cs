using FacturacionApp.Data.Implementations;
using FacturacionApp.Data.Interfaces;
using FacturacionApp.Fachadas;
using FacturacionApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Repositorios
builder.Services.AddScoped<IFacturaRepository, FacturaRepository>();
builder.Services.AddScoped<IArticuloRepository, ArticuloRepository>();

// Managers
builder.Services.AddScoped<IFacturaManager, FacturaManager>();
builder.Services.AddScoped<IArticuloManager, ArticuloManager>();

// Fachada
builder.Services.AddScoped<IFacturacionApi, FacturacionApi>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
