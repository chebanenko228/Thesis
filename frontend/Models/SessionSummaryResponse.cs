using System.Text.Json.Serialization;

namespace Blazor_chat_analysis.Models
{
    public class SessionSummaryResponse
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("average_llama_sentiment")]
        public double? AverageLlamaSentiment { get; set; }

        [JsonPropertyName("average_nlp_sentiment")]
        public double AverageNlpSentiment { get; set; }

        [JsonPropertyName("average_activity")]
        public double AverageActivity { get; set; }

        [JsonPropertyName("max_activity")]
        public int MaxActivity { get; set; }

        [JsonPropertyName("max_activity_day")]
        public string MaxActivityDay { get; set; }

        [JsonPropertyName("close_sentiment_count")]
        public int CloseSentimentCount { get; set; }

        [JsonPropertyName("average_sentiment_diff")]
        public double AverageSentimentDiff { get; set; }

        [JsonPropertyName("pearson_correlation")]
        public double? PearsonCorrelation { get; set; }

        [JsonPropertyName("activity_sentiment_correlation")]
        public double ActivityPearsonCorrelation { get; set; }

        [JsonPropertyName("total_messages")]
        public int TotalMessages { get; set; }

        [JsonPropertyName("empty_messages")]
        public int EmptyMessages { get; set; }

        [JsonPropertyName("total_duration")]
        public double TotalDuration { get; set; }

        [JsonPropertyName("llama_duration")]
        public double LlamaDuration { get; set; }

        [JsonPropertyName("nlp_duration")]
        public double NLPDuration { get; set; }
    }
}
