using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using TeamServer.Models.Agents;
using TeamServer.Services;

namespace TeamServer.Models.Listeners
{
    [Controller]
    public class HttpListenerController : ControllerBase
    {
        private readonly IAgentService _agent;

        public HttpListenerController(IAgentService agent)
        {
            _agent = agent;
        }

        public async Task<IActionResult> HandleImplant()
        {
            var metadata = ExtractMetadata(HttpContext.Request.Headers);
            if (metadata is null) return NotFound();
            var agent = _agent.GetAgent(metadata.Id);
            if(agent is null)
            {
                agent = new Agent(metadata);
                _agent.AddAgent(agent);
            }
            agent.CheckIn();
            if(HttpContext.Request.Method == "POST")
            {
                string json;
                using (var sr  = new StreamReader(HttpContext.Request.Body))    
                {
                    json = await sr.ReadToEndAsync();
                }
                var results = JsonConvert.DeserializeObject<IEnumerable<AgentTaskResult>>(json);
                agent.AddTaskResults(results);
            }
            var tasks = agent.GetPendingTasks();
            return Ok(tasks);
        }
        private AgentMetadata ExtractMetadata(IHeaderDictionary headers)
        {
            if (!headers.TryGetValue("Authorization", out var encodedMetadata))
                return null;
            encodedMetadata = encodedMetadata.ToString().Remove(0, 7);

            var json = Encoding.UTF8.GetString(Convert.FromBase64String(encodedMetadata));
            return JsonConvert.DeserializeObject<AgentMetadata>(json);
        }
    }
}
