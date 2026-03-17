using Microsoft.AspNetCore.Mvc;
using TreadmillLogisticApi.EventBus;
using TreadmillLogisticApi.Interfaces;

namespace TreadmillLogisticApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController(IEventService _eventService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> PublishMessage()
        {
            //var collectEvent = new CollectEvent
            //{
            //    CollectId = 1,
            //    Name = "teste do gui"
            //};

            await _eventService.SendEvent();

            return Ok("Mensagem publicada na fila");
        }
    }
}
