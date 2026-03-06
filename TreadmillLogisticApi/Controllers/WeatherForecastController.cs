using Microsoft.AspNetCore.Mvc;
using TreadmillLogisticApi.EventBus;
using TreadmillLogisticApi.Events;

namespace TreadmillLogisticApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController(IEventBus _eventBus) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> PublishMessage()
        {
            var collectEvent = new CollectEvent
            {
                CollectId = 1,
                Name = "teste do gui"
            };
            await _eventBus.PublishAsync(collectEvent);

            return Ok($"Mensagem enviada {collectEvent}");
        }
    }
}
