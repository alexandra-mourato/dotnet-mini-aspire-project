using Confluent.Kafka;
using MiniAspire.OrderApi.Endpoints;
using MiniAspire.OrderApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient("catalog-api", client =>
{
    client.BaseAddress = new Uri("http://catalog-api");
});

var kafkaConnectionString = builder.Configuration.GetConnectionString("kafka");

if (string.IsNullOrWhiteSpace(kafkaConnectionString))
{
    throw new InvalidOperationException("Kafka connection string not found. Check AppHost .WithReference(kafka).");
}

builder.Services.AddSingleton<IProducer<Null, string>>(_ =>
{
    var config = new ProducerConfig
    {
        BootstrapServers = kafkaConnectionString
    };

    return new ProducerBuilder<Null, string>(config).Build();
});

builder.Services.AddSingleton<List<Order>>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Redirect("/swagger/index.html"))
    .ExcludeFromDescription();

app.MapCatalogEndpoints();
app.MapOrderEndpoints();

app.MapDefaultEndpoints();

app.Run();