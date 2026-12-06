using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WorkflowCore.Interface;
using WorkflowCore.Models;
using System.Text.Json;

namespace WorkflowCore.WebAPI.Controllers
{
    [Route("[controller]")]
    public class WorkflowsController : Controller
    {

        private readonly IWorkflowHost _workflowHost;
        private readonly IWorkflowRegistry _registry;
        private readonly IPersistenceProvider _workflowStore;
        private readonly ILogger _logger;
        private readonly IWorkflowSerializer _serializer;

        public WorkflowsController(IWorkflowHost workflowHost, IWorkflowRegistry registry, IPersistenceProvider workflowStore, ILoggerFactory loggerFactory, IWorkflowSerializer serializer)
        {
            _workflowHost = workflowHost;
            _workflowStore = workflowStore;
            _registry = registry;
            _logger = loggerFactory.CreateLogger<WorkflowsController>();
            _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        }


        [HttpGet]
        public async Task<IActionResult> Get(WorkflowStatus? status, string type, DateTime? createdFrom, DateTime? createdTo, int skip, int take)
        {
            if (skip < 0) skip = 0;
            if (take <= 0) take = 10;
            if (take > 1000) take = 1000;

            var result = await _workflowStore.GetWorkflowInstances(status, type, createdFrom, createdTo, skip, take);
            return Json(result.ToList());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Workflow id is required");

            var result = await _workflowStore.GetWorkflowInstance(id);
            return Json(result);
        }

        [HttpPost("{id}")]
        [HttpPost("{id}/{version}")]        
        public async Task<IActionResult> Post(string id, int? version, string reference, [FromBody]JsonElement? data)
        {
            string workflowId = null;            
            var def = _registry.GetDefinition(id, version);
            if (def == null)
                return NotFound(String.Format("Workflow definition of {0} not found", id));
            if (data.HasValue && data.Value.ValueKind != JsonValueKind.Null && def.DataType != null)
            {
                var dataObj = _serializer.Deserialize(data.Value.GetRawText(), def.DataType);
                workflowId = await _workflowHost.StartWorkflow(id, version, dataObj, reference);
            }
            else
            {
                workflowId = await _workflowHost.StartWorkflow(id, version, null, reference);
            }
            
            return Ok(workflowId);
        }

        [HttpPut("{id}/suspend")]
        public Task<bool> Suspend(string id)
        {
            return _workflowHost.SuspendWorkflow(id);
        }

        [HttpPut("{id}/resume")]
        public Task<bool> Resume(string id)
        {
            return _workflowHost.ResumeWorkflow(id);
        }

        [HttpDelete("{id}")]
        public Task<bool> Terminate(string id)
        {
            return _workflowHost.TerminateWorkflow(id);
        }
    }
}
