using System.Text.Json.Serialization;

// Модель для підрахунку активності по годинах якоїсь дати
namespace Blazor_chat_analysis.Models
{
    public class ActivityCountByHourDto
    {
        [JsonPropertyName("hour")]
        public int Hour { get; set; }

        [JsonPropertyName("count")]
        public int Count { get; set; }
    }
}
