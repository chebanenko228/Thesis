using System.Text.Json.Serialization;

namespace Blazor_chat_analysis.Models
{
    public class SessionDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("upload_time")]
        public DateTime UploadTime { get; set; }

        [JsonPropertyName("file_name")]
        public string FileName { get; set; }

        [JsonPropertyName("is_processed")]
        public bool Аnalyzed { get; set; }

        [JsonPropertyName("llama_duration")]
        public float? LlamaDuration { get; set; }

        [JsonPropertyName("nlp_duration")]
        public float? NLPDuration { get; set; }

        [JsonPropertyName("total_duration")]
        public float? TotalDuration { get; set; }

        [JsonPropertyName("empty_messages")]
        public int EmptyMsg { get; set; }
    }

    public class SessionAnalytics
    {
        [JsonPropertyName("session_name")]
        public string SessionName { get; set; }

        [JsonPropertyName("processing_time")]
        public double ProcessingTime { get; set; }

        [JsonPropertyName("message_count")]
        public int MessageCount { get; set; }

        [JsonPropertyName("processing_type")]
        public string ProcessingType { get; set; }
    }
}
