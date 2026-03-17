using MassTransit;
using TreadmillLogisticApi.Interfaces;
//using TreadmillLogisticApi.RabbitConnection;
using TreadmillLogisticApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

//builder.Services.AddSingleton<RabbitMQConnection>();
//builder.Services.AddSingleton<IEventBus, EventBusRabbitMQ>();
builder.Services.AddScoped<IEventService, EventService>();

builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });
    });
});

var app = builder.Build();

// pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();