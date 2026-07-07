using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Necessário para o Swagger descobrir os endpoints
builder.Services.AddEndpointsApiExplorer();

// Configuração do Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API de Estudo",
        Version = "v1",
        Description = "API para estudos utilizando ASP.NET Core"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Gera o JSON da documentação
    app.UseSwagger();

    // Interface do Swagger 
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "API de Estudo V1");

        options.DocumentTitle = "Documentação da API";

        options.DisplayRequestDuration();

        options.EnableFilter();

        options.EnablePersistAuthorization();

        options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

var logger = app.Services.GetRequiredService<ILogger<Program>>();

logger.LogInformation("=======================================");
logger.LogInformation("API AppEstudo iniciada com sucesso!");
logger.LogInformation("Ambiente: {Environment}", app.Environment.EnvironmentName);
logger.LogInformation("Swagger disponível em: /swagger");
logger.LogInformation("=======================================");

app.Run();