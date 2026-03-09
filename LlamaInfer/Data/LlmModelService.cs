using LLama;
using LLama.Common;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace LlamaInfer.Data
{
    public class LlmModelService
    {
        StatelessExecutor _executor;
        LLamaEmbedder _embedder;
        LLamaWeights model;
        ModelParams parameters;

        public LlmModelService()
        {
            // Assuming this path is correctly set to where your model is stored
            // Set this to the path of your GGUF model file
            string modelPath = @"./Llms/Meta-Llama-3-8B-Instruct-Q4_K_M.gguf";
            parameters = new ModelParams(modelPath)
            {
                //ContextSize = 20000,
                //ContextSize = 16382,
                //ContextSize = 8192,
                //ContextSize = 6000,
                ContextSize = 4096,
                Seed = 1337,
                GpuLayerCount = 33,
                EmbeddingMode = true,
                UseMemorymap = true,
            };

            //this needs to change based on what the request is?

            model = LLamaWeights.LoadFromFile(parameters);
            _executor = new StatelessExecutor(model, parameters);
            _embedder = new LLamaEmbedder(model, parameters);
        }

        string LastPrompt = "1231231231232343532";
        public async Task<string> InferAsync(string prompt, List<string> antiPrompts, int maxTokens, float temperature, bool doEmbeddings)
        {
            //if(prompt == LastPrompt)
            //{
            //    _executor = new StatelessExecutor(model, parameters);
            //}
            //LastPrompt = prompt;

            if (doEmbeddings)
            {
                float[] embeddings = _embedder.GetEmbeddings(prompt).Result;
                var formattedEmbeddings = embeddings.Select(e => e.ToString(CultureInfo.InvariantCulture));
                string embeddingsAsString = string.Join(", ", formattedEmbeddings);
                Console.WriteLine(string.Join(", ", formattedEmbeddings.Take(20)) + ", ...");
                return embeddingsAsString;
            }

            int effectiveMaxTokens = maxTokens == 0 ? 256 : maxTokens;
            var effectiveAntiPrompts = antiPrompts?.Where(ap => !string.IsNullOrWhiteSpace(ap)).ToList() ?? new List<string>();

            var inferenceParams = new InferenceParams
            {
                MaxTokens = effectiveMaxTokens,
                Temperature = temperature,
                AntiPrompts = effectiveAntiPrompts,
                
            };

            string result = "";

            // Start measuring the time before the first token generation
            Stopwatch totalStopwatch = Stopwatch.StartNew();
            Stopwatch latencyStopwatch = Stopwatch.StartNew();

            bool isFirstTokenReceived = false;
            int totalTokensReceived = 0;

            bool shouldBreakOuterLoop = false; // Flag to determine when to break out of the outer loop

            await foreach (var text in _executor.InferAsync(prompt, inferenceParams))
            {
                if (!isFirstTokenReceived)
                {
                    // Stop the latency timer after receiving the first token
                    latencyStopwatch.Stop();
                    isFirstTokenReceived = true;
                }

                totalTokensReceived++; // Assuming text.Length gives the number of tokens
                result += text;

                foreach (var antiPrompt in effectiveAntiPrompts)
                {
                    if (result.Contains(antiPrompt))
                    {
                        result = result.Replace(antiPrompt, string.Empty);

                        shouldBreakOuterLoop = true;
                        break;
                    }
                }
                Console.Write(text);
                if (shouldBreakOuterLoop)
                {
                    break;
                }
            }

            totalStopwatch.Stop();

            // Calculate the metrics
            double latencyInSeconds = latencyStopwatch.ElapsedMilliseconds / 1000.0;
            double totalSeconds = totalStopwatch.ElapsedMilliseconds / 1000.0;
            double tokensPerSecond = totalSeconds > 0 ? totalTokensReceived / totalSeconds : 0;

            // Print the latency with color
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Latency before first token: {latencyInSeconds} seconds");

            // Print the tokens per second with a different color
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Tokens per second: {tokensPerSecond}");

            // Reset the console color to default
            Console.ResetColor();

            return result;
        }
    }
}
