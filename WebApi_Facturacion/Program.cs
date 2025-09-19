using FacturacionApp.Data.Implementations;
using FacturacionApp.Data.Interfaces;
using FacturacionApp.Models;
using FacturacionApp.Services.Implementations;
using FacturacionApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<FacturacionAppContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("miConexion")));
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Repositorios
// Repositorios
builder.Services.AddScoped<IFacturaRepository, FacturaRepository>();
builder.Services.AddScoped<IArticuloRepository, ArticuloRepository>();
builder.Services.AddScoped<IArticuloManager, ArticuloManager>();
builder.Services.AddScoped<IFacturaManager, FacturaManager>();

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
