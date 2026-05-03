using MassTransit;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using TimoteoBank.AccountService.Messaging.Consumers;

var builder = WebApplication.CreateBuilder(args);


// DbContext
builder.Services.AddDbContext<AccountDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddMassTransit(massTransitConfigurator =>
{
    massTransitConfigurator.AddConsumer<UserCreatedConsumer>();
    massTransitConfigurator.UsingRabbitMq((context, busConfigurator) =>
    {
        busConfigurator.Host("localhost", "/", rabbitMqHost =>
        {
            rabbitMqHost.Username("timoteo");
            rabbitMqHost.Password("timoteo");
        });

        busConfigurator.ReceiveEndpoint("account-service.user-created", queue =>
        {
            queue.ConfigureConsumeTopology = false;
            queue.Bind("timoteobank.events", bind =>
            {
                bind.ExchangeType = ExchangeType.Topic;
                bind.RoutingKey = "auth.user.created";
            });
            queue.ConfigureConsumer<UserCreatedConsumer>(context);
        });

        busConfigurator.AddRawJsonSerializer();

    });
});

var app = builder.Build();

// ❌ nenhum app.MapControllers();

app.Run();