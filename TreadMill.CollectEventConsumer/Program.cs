using MassTransit;
using TreadMill.CollectEventConsumer;

var builder = Host.CreateApplicationBuilder(args);

#region configuração fila (rabbitmq)

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<CollectEventConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ReceiveEndpoint("collect_event_queue", e =>
        {
            e.ConfigureConsumer<CollectEventConsumer>(context);
            e.UseRawJsonDeserializer();
        });
    });
});
#endregion

var host = builder.Build();
host.Run();
