using System.Text.Json.Serialization;

// Модель для підрахунку активності по днях сесії
namespace Blazor_chat_analysis.Models
{
    public class ActivityCountByDateDto
    {
        [JsonPropertyName("date")]
        public string Date { get; set; } = string.Empty;

        [JsonPropertyName("count")]
        public int Count { get; set; }
    }
}
