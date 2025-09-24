using System.Text.Json.Serialization;

namespace Blazor_chat_analysis.Models
{
    public class UploadResult
    {
        [JsonPropertyName("detail")]
        public string? Detail { get; set; }

        [JsonPropertyName("saved_messages")]
        public int SavedMessages { get; set; }

        [JsonPropertyName("session_id")]
        public int SessionID { get; set; }

        [JsonPropertyName("password")]
        public string? Password { get; set; }

        [JsonPropertyName("file_name")]
        public string FileName { get; set; }

        [JsonPropertyName("upload_time")]
        public DateTime UploadTime { get; set; }
    }
}
