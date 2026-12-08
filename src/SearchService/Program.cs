using Mapster;
using Meilisearch;
using SearchService.Data;
using SearchService.EndPoints;
using Wolverine;
using Wolverine.ErrorHandling;
using Wolverine.RabbitMQ;

TypeAdapterConfig.GlobalSettings.Scan(typeof(Program).Assembly);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.





builder.Services.AddSingleton(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    return new MeilisearchClient(
        config["Meilisearch:Url"],
        config["Meilisearch:ApiKey"]
    );
});

builder.Host.UseWolverine(opts =>
{
    opts.UseRabbitMq(rabbit =>
    {
        rabbit.HostName = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
        rabbit.UserName = builder.Configuration["RabbitMQ:UserName"] ?? "guest";
        rabbit.Password = builder.Configuration["RabbitMQ:Password"] ?? "guest";
    })
    .DeclareExchange("auction-created",ex => ex.ExchangeType = ExchangeType.Fanout)
    .BindExchange("auction-created").ToQueue("search-auction-created")
    .AutoProvision();
    opts.ListenToRabbitQueue("search-auction-created");
    
    opts.OnException<Exception>()
        .RetryWithCooldown(
            TimeSpan.FromMicroseconds(1000),
                        TimeSpan.FromMicroseconds(1000),
                        TimeSpan.FromMicroseconds(5000)).Then.MoveToErrorQueue();
});

var app = builder.Build();
// Configure the HTTP request pipeline.

app.MapGet("/api/search", SearchEndPoints.GetSearchResults);

try
{
    await DbInitializer.InitDb(app);
}
catch (Exception e)
{
    app.Logger.LogError(e, "Failed to initialize search index");
    throw;
}

app.Run();
