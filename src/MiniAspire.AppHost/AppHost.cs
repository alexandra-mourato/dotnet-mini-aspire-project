var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("redis");
var kafka = builder.AddKafka("kafka")
       .WithKafkaUI();

var catalogApi = builder.AddProject<Projects.MiniAspire_CatalogApi>("catalog-api")
       .WithReference(redis)
       .WaitFor(redis);

builder.AddProject<Projects.MiniAspire_OrderApi>("order-api")
       .WithReference(catalogApi)
       .WithReference(redis)
       .WithReference(kafka)
       .WaitFor(kafka);

builder.Build().Run();