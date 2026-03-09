using LlamaInfer.Data;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LlamaInfer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InferenceController : ControllerBase
    {
        private readonly InferenceQueueService _queueService;
        private readonly LlmModelService _modelService;

        public InferenceController(InferenceQueueService queueService, LlmModelService modelService)
        {
            _queueService = queueService;
            _modelService = modelService;
        }

        [HttpPost("infer")]
        public async Task<IActionResult> Infer([FromBody] InferenceRequest request)
        {
            var response = await _queueService.EnqueueAndProcess(request);
            return Ok(response);
        }

    }
}
