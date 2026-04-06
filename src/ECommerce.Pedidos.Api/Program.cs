using ECommerce.Pedidos.Aplicacao.Configuracao;
using ECommerce.Pedidos.Infraestrutura.Configuracao;
using ECommerce.Pedidos.Infraestrutura.Persistencia.Contextos;
using ECommerce.Pedidos.Infraestrutura.Persistencia.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddProblemDetails();

builder.Services
    .AddApiVersioning(options =>
    {
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
        options.ReportApiVersions = true;
    })
    .AddMvc();

builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ECommerce.Pedidos API",
        Version = "v1",
        Description = "API RESTful para gestão de pedidos de e-commerce. "
            + "Permite criar, listar, alterar e cancelar pedidos com regras de transição de status."
    });
});

builder.Services.AddHealthChecks();

builder.Services.AddRouting(options => options.LowercaseUrls = true);

builder.Services.AdicionarAplicacao();
builder.Services.AdicionarInfraestrutura(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetService<PedidosDbContext>();
    if (dbContext is not null)
    {
        await dbContext.Database.MigrateAsync();
        await PedidosDbContextSeed.SeedAsync(dbContext);
    }
}

app.UseExceptionHandler();

app.UseSwagger();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "ECommerce.Pedidos API v1");
    });
}

app.UseStatusCodePages();

app.MapControllers();

app.MapHealthChecks("/health");

app.Run();
