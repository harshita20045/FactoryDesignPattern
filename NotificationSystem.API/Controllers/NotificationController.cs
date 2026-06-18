using Microsoft.AspNetCore.Mvc;
using NotificationSystem.Application.Services;

namespace NotificationSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly NotificationService _service;

        public NotificationController(NotificationService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Send(string type, string message)
        {
            _service.Send(type, message);
            return Ok("Notification Sent");
        }
    }
}
