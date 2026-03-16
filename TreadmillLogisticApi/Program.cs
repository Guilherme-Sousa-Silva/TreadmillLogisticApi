using TreadmillLogisticApi.EventBus;
using TreadmillLogisticApi.RabbitConnection;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<RabbitMQConnection>();
builder.Services.AddSingleton<IEventBus, EventBusRabbitMQ>();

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