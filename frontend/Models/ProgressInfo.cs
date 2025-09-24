using System.Text.Json.Serialization;

namespace Blazor_chat_analysis.Models
{
    public class ProgressInfo
    {
        [JsonPropertyName("mode")]
        public string Mode { get; set; }

        // Fast
        [JsonPropertyName("processed")]
        public int? Processed { get; set; }

        [JsonPropertyName("total")]
        public int Total { get; set; }

        [JsonPropertyName("percent")]
        public double? Percent { get; set; }

        // Time
        [JsonPropertyName("llama_processed")]
        public int? LlamaProcessed { get; set; }

        [JsonPropertyName("nlp_processed")]
        public int? NlpProcessed { get; set; }

        [JsonPropertyName("llama_percent")]
        public double? LlamaPercent { get; set; }

        [JsonPropertyName("nlp_percent")]
        public double? NlpPercent { get; set; }
    }
}
