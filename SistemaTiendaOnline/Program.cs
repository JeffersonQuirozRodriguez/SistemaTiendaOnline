using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SistemaTiendaOnline.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true; // opcional
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<TiendaDbContext>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("cnx")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Biblioteca API V1");
        c.RoutePrefix = string.Empty; // 🔹 Esto hace que se abra en la raíz "/"
    });
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
