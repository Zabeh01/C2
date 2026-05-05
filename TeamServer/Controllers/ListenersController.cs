using ApiModels.Requests;
using Microsoft.AspNetCore.Mvc;
using TeamServer.Models;
using TeamServer.Models.Listeners;
using TeamServer.Services;

namespace TeamServer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ListenersController : ControllerBase
    {
        private readonly IListenerService _listeners;
        private readonly IAgentService _agentService;
        public ListenersController(IListenerService listener, IAgentService agentService)
        {
            _listeners = listener;
            _agentService = agentService;
        }
        [HttpGet]
        public IActionResult GetListerners()
        {
            var listeners = _listeners.GetListerners(); 
            return Ok(listeners);
        }
        [HttpGet("{name}")]
        public IActionResult GetListener(string name)
        {
            var listeners = _listeners.GetListener(name);
            if (listeners == null) return NotFound();
            return Ok(listeners);
        }
        [HttpPost]
        public IActionResult StartListener([FromBody] StartHttpListenerRequest request)
        {
            var listener = new HttpListener(request.Name, request.BindPort);
            listener.Init(_agentService);
            listener.Start();       
            _listeners.AddListener(listener);
            var root = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}{HttpContext.Request.Path}";
            var path = $"{root}/{listener.Name}";
            return Created(path, listener);
        }
        [HttpDelete("{name}")]

        public IActionResult StopListener(string name)
        {
            var listener = _listeners.GetListener(name);
            if (listener is null) return NotFound();
            listener.Stop();
            _listeners.RemoveListener(listener);
            return NoContent();
        }
    }
}
