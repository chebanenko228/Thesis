using System.Text.Json.Serialization;

namespace Blazor_chat_analysis.Models
{
    public class WordCount
    {
        [JsonPropertyName("word")]
        public string Word { get; set; } = string.Empty;

        [JsonPropertyName("count")]
        public int Count { get; set; }
    }

    public class TopWordsResponse
    {
        [JsonPropertyName("top_words")]
        public List<WordCount> TopWords { get; set; } = new();

        [JsonPropertyName("total_words")]
        public int TotalWords { get; set; }
    }
}
