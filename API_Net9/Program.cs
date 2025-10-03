using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();//se nao informar nada dentro do parentes ( ) vai ser o v1 a rota=== openapi/v1.json

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    //adicionei a rota para  o swagger 
    app.UseSwaggerUI(Options => 
                     Options.SwaggerEndpoint("/openapi/v1.json", "wheather aplicativo"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
