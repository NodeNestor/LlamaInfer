# LlamaInfer

> **Archived** -- This project is no longer actively maintained.

Built March 2024.

A lightweight ASP.NET Core Web API that wraps local GGUF language models (via [LLamaSharp](https://github.com/SciSharp/LLamaSharp)) behind an HTTP inference endpoint. Point it at a llama.cpp-compatible model file and get completions and embeddings over REST.

This was an early experiment in local LLM inference -- standing up a simple self-hosted API for querying quantized models on consumer GPUs.

## What it does

- Loads a GGUF model into memory at startup (GPU-offloaded via CUDA 12)
- Exposes a `POST /Inference/infer` endpoint accepting prompt, temperature, max tokens, anti-prompts, and an embeddings flag
- Queues requests through a `ConcurrentQueue` + `SemaphoreSlim` so inference is serialized (single-model, single-GPU)
- Returns text completions or float[] embeddings as a comma-separated string
- Logs first-token latency and tokens/sec to console

## Tech stack

- **C# / .NET 8** (ASP.NET Core Web API)
- **LLamaSharp 0.10.0** + **LLamaSharp.Backend.Cuda12** -- C# bindings for llama.cpp
- **Swagger / Swashbuckle** for API docs in dev mode
- **Docker** support via multi-stage Dockerfile

## Usage

1. Place a GGUF model file in `LlamaInfer/Llms/` (or update the path in `LlmModelService.cs`)
2. `dotnet run` or use the Dockerfile
3. POST to `/Inference/infer`:

```json
{
  "prompt": "Hello, world!",
  "maxTokens": 256,
  "temperature": 0.6,
  "antiPrompt": ["User: "],
  "doEmbeddings": false
}
```

## License

MIT
