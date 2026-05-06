using Microsoft.OpenApi;
using Teste.API.Controllers.Middlewares;
using Teste.Application.Interfaces;
using Teste.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Teste.API", Version = "v1" });
    c.MapType<decimal>(() => new OpenApiSchema { Type = JsonSchemaType.Number, Format = "decimal"});
});

builder.Services.AddControllers();
//Injeção de dependencias
builder.Services.AddScoped<IOrcamentoService, OrcamentoService>();

var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();


//Abre o swwager ao executar a aplicacao
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => 
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Teste.API v1");
        c.RoutePrefix = string.Empty;
    });
}


app.UseHttpsRedirection();

app.UseAuthorization();



app.MapControllers();

app.Run();