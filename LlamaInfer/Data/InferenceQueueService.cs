using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace LlamaInfer.Data
{
    public class InferenceQueueService
    {
        private readonly ConcurrentQueue<(InferenceRequest Request, TaskCompletionSource<string> ResponseSource)> _requests = new();
        private readonly SemaphoreSlim _signal = new(0);
        private readonly LlmModelService _modelService;

        public InferenceQueueService(LlmModelService modelService)
        {
            _modelService = modelService;
            Task.Run(() => ProcessQueueAsync());
        }

        public async Task<string> EnqueueAndProcess(InferenceRequest request)
        {
            var responseSource = new TaskCompletionSource<string>();
            _requests.Enqueue((request, responseSource));
            _signal.Release();
            return await responseSource.Task;
        }

        private async Task ProcessQueueAsync()
        {
            while (true)
            {
                await _signal.WaitAsync();

                if (_requests.TryDequeue(out var item))
                {
                    try
                    {
                        var result = await _modelService.InferAsync(item.Request.Prompt, item.Request.AntiPrompt, item.Request.MaxTokens, item.Request.Temperature, item.Request.DoEmbeddings);
                        item.ResponseSource.SetResult(result);
                    }
                    catch (Exception ex)
                    {
                        item.ResponseSource.SetException(ex);
                    }
                }
            }
        }
    }
}
