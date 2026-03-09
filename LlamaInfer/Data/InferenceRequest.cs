using LLama.Common;

namespace LlamaInfer.Data
{
    public class InferenceRequest
    {
        public string Prompt { get; set; }
        public List<string> AntiPrompt { get; set; } = new List<string>() { "User: "};
        public int MaxTokens { get; set; } = 256; 
        public float Temperature { get; set; } = 0.6f;
        public bool DoEmbeddings { get; set; } = false;
    }
}
