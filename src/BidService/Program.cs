using BidService.Data;
using BidService.Endpoints;
using BidService.Models;
using BidService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<BidDbContext>();

// builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//     .AddJwtBearer(options =>
//     {
//         options.Authority = builder.Configuration["IdentityServiceUrl"];
//         options.RequireHttpsMetadata = false;
//         options.TokenValidationParameters.ValidateAudience = false;
//         options.TokenValidationParameters.NameClaimType = "username";
//     });
//
// builder.Host.UseWolverine(opts =>
// {
//     opts.UseRabbitMq(rabbit =>
//         {
//             rabbit.HostName = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
//             rabbit.UserName = builder.Configuration["RabbitMQ:UserName"] ?? "guest";
//             rabbit.Password = builder.Configuration["RabbitMQ:Password"] ?? "guest";
//         })
//         .AutoProvision();
// });
builder.Services.AddScoped<IBidRepository, BidRepository>();
builder.Services.AddScoped<GrpcAuctionClient>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.MapBidEndpoints();

try
{
    DbInitializer.InitDb(app);
}
catch (Exception e)
{
    Console.WriteLine($"Error initializing bid service: {e.Message}");
}


app.Run();
