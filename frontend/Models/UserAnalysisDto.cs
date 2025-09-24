namespace Blazor_chat_analysis.Models
{
    public class SessionAnalysisDto
    {
        public List<UserAnalysisDto> Users { get; set; }
        public UserBasicDto MostActive { get; set; }
        public UserBasicDto MostPositive { get; set; }
        public UserBasicDto MostNegative { get; set; }
    }

    public class UserBasicDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class UserAnalysisDto : UserBasicDto
    {
        public int MessageCount { get; set; }
        public double AvgMessagesPerDay { get; set; }
        public double AvgSentiment { get; set; }
        public int WordCount { get; set; }

        public List<SentimentDataPoint> SentimentOverTime { get; set; }
        public List<SentimentColorPoint> SentimentColors { get; set; }
        public List<SentimentCategoryPoint> SentimentDistribution { get; set; }
        public List<WordStat> MostUsedWords { get; set; }

        public SentimentExtremaPoint MaxSentiment { get; set; }
        public SentimentExtremaPoint MinSentiment { get; set; }

        public string? LlamaSummary { get; set; }
    }

    public class SentimentDataPoint { 
        public DateTime Date { get; set; } 
        public double Value { get; set; } 
    }

    public class SentimentColorPoint
    {
        public DateTime Date { get; set; }
        public string? Color { get; set; }
        public double Intensity { get; set; }
    }


    public class SentimentCategoryPoint { 
        public string Category { get; set; } 
        public int Count { get; set; } 
    }


    public class WordStat
    {
        public string Word { get; set; }
        public int Count { get; set; }
        public string? Category { get; set; }
    }

    public class SentimentExtremaPoint
    {
        public DateTime Date { get; set; }
        public double Value { get; set; }
    }

}
