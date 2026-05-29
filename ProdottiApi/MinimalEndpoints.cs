/*
using Microsoft.AspNetCore.Mvc;
using ProdottiApi.Dtos;
using ProdottiApi.Extensions;
using ProdottiApi.Mapping;
using ProdottiApi.Middleware;
using ProdottiApi.Models;
using ProdottiApi.Services;
using Serilog;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, config) =>

    config.ReadFrom.Configuration(

        context.Configuration));

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(opt =>
{
    opt.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    opt.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
}); 
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(c =>

{

    c.SwaggerDoc("v1", new()

    {

        Title = "ProdottiApi",

        Version = "v1",

        Description = "API per gestione prodotti"

    });



    var xmlFile = $"{System.Reflection

        .Assembly.GetExecutingAssembly()

        .GetName().Name}.xml";

    c.IncludeXmlComments(

        Path.Combine(

            AppContext.BaseDirectory, xmlFile));

});
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddBusinessServices();
builder.Services
    .AddOptions<ApiSettings>()
    .BindConfiguration("ApiSettings")
    .ValidateDataAnnotations()
    .ValidateOnStart(); // fallisce subito se invalido 

var app = builder.Build();


var api = app.MapGroup("/api/prodotti").WithTags("Prodotti");

api.MapGet("/", async (IProdottoService svc) => Results.Ok(svc.GetAll()));
api.MapGet("/{id:int}", async (int id, IProdottoService svc) => svc.GetById(id) is { } p ? Results.Ok(p) : Results.NotFound());
api.MapPost("/", async (CreateProdottoDto dto, IProdottoService svc) =>
{
var created = svc.Add(dto.ToEntity());
return Results.Created($"/api/prodotti/{created.Id}", created);
});

api.MapPut("/{id:int}", async (int id, UpdateProdottoDto dto, IProdottoService svc) =>
{
    var existing = svc.GetById(id);
    if (existing is null)
        return Results.NotFound();

    svc.Update(existing with

        {

            Nome = dto.Nome ?? existing.Nome,

            Prezzo = dto.Prezzo ?? existing.Prezzo,

            Categoria = dto.Categoria ?? existing.Categoria

        });
    return Results.Ok(existing);
});

api.MapDelete("/{id:int}", async (int id, IProdottoService svc) =>
{
    var existing = svc.GetById(id);
    if (existing is null)
        return Results.NotFound();

    return svc.Delete(id) ? Results.NoContent() : Results.NotFound();
});

api.MapGet("/search", async ([FromQuery] string? q, IProdottoService svc) =>
{
    var prodotti = svc.GetAll();

        if (!string.IsNullOrEmpty(q))
            prodotti = prodotti
                .Where(p => p.Nome
                    .Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();

        return Results.Ok(prodotti
            .Select(p => p.ToDto())
            .ToList());
});

app.Run();
*/