using System.Net.Http.Json;
using System.Text.Json;
using Blazor_chat_analysis.Models;

public class ApiService
{
    private readonly HttpClient _http;

    public ApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<UploadResult> UploadFile(MultipartFormDataContent content)
    {
        var response = await _http.PostAsync("/upload", content);
        if (response.IsSuccessStatusCode)
        {
            var out_content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<UploadResult>(out_content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        else
        {
            var errorContent = await response.Content.ReadAsStringAsync();

            try
            {
                using var doc = JsonDocument.Parse(errorContent);
                if (doc.RootElement.TryGetProperty("detail", out var detailElement))
                {
                        errorContent=detailElement.GetString();
                }
            }
            catch
            {
                // Якщо не вдалось отримати поле "detail", кидаємо повну відповідь
            }

            throw new Exception($"завантаження завершилося з помилкою \"{errorContent}\"");
        }
    }

    public async Task<(bool Success, string ErrorMessage)> SubmitPassword(int sessionId, string password)
    {
        var response = await _http.PostAsJsonAsync($"/session/{sessionId}/password", new { password });

        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        // Якщо є помилка — читаємо повідомлення
        var content = await response.Content.ReadAsStringAsync();

        try
        {
            var error = JsonSerializer.Deserialize<Dictionary<string, string>>(content);
            if (error != null && error.TryGetValue("detail", out var message))
            {
                return (false, message);
            }
        }
        catch
        {
            // Якщо не вдалося десеріалізувати — повертаємо сирове повідомлення
        }

        return (false, "Невідома помилка");
    }

    public async Task<bool> CheckSessionPasswordAsync(int sessionId, string password)
    {
        var requestUri = $"session/{sessionId}/check-password";
        var body = new { password = password };

        var response = await _http.PostAsJsonAsync(requestUri, body);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Dictionary<string, bool>>();
            if (result != null && result.TryGetValue("valid", out bool isValid))
            {
                return isValid;
            }
            return false;
        }
        else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            throw new Exception("Сесію не знайдено або пароль не встановлено");
        }
        else
        {
            throw new Exception($"Помилка сервера: {response.StatusCode}");
        }
    }

    public async Task<List<SessionDto>> GetAllSessionsAsync()
    {
        var response = await _http.GetAsync("sessions");
        response.EnsureSuccessStatusCode();

        var sessions = await response.Content.ReadFromJsonAsync<List<SessionDto>>();
        return sessions ?? new List<SessionDto>();
    }

    public async Task<List<SessionAnalytics>> GetSessionAnalyticsAsync()
    {
        try
        {
            var response = await _http.GetFromJsonAsync<List<SessionAnalytics>>("sessions/analytics");
            return response ?? new List<SessionAnalytics>();
        }
        catch (Exception ex)
        {
            // Обробка помилок (лог, повідомлення тощо)
            Console.WriteLine($"Помилка при отриманні аналітики сесій: {ex.Message}");
            return new List<SessionAnalytics>();
        }
    }

    private async Task<AnalysisResult> RunAnalysisInternal(string endpoint, int sessionId)
    {
        var response = await _http.PostAsync($"{endpoint}/{sessionId}", null);
        var content = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
        {
            return JsonSerializer.Deserialize<AnalysisResult>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            })!;
        }
        else
        {
            throw new Exception($"Аналіз завершився з помилкою: {content}");
        }
    }

    public Task<AnalysisResult> RunAnalysisFast(int sessionId)
        => RunAnalysisInternal("/analyze-fast", sessionId);

    public Task<AnalysisResult> RunAnalysisTime(int sessionId)
        => RunAnalysisInternal("/analyze-time", sessionId);

    public Task<AnalysisResult> RunAnalysisOnlyNlp(int sessionId)
        => RunAnalysisInternal("/analyze-nlp-only", sessionId);


    public async Task<List<MessageDto>> GetMessagesBySession(int sessionId)
    {
        return await _http.GetFromJsonAsync<List<MessageDto>>($"/messages/{sessionId}") ?? new();
    }

    public async Task<(bool IsSuccess, SessionAnalysisDto? Data)> GetUserAnalysisAsync(int sessionId)
    {
        try
        {
            var data = await _http.GetFromJsonAsync<SessionAnalysisDto>($"/sessions/{sessionId}/user-analysis");
            if (data != null)
                return (true, data);
            else
                return (false, null);
        }
        catch
        {
            return (false, null);
        }
    }


    // Отримати активність по сесії (підрахунок за всі дні)
    public async Task<List<ActivityCountByDateDto>> GetActivityCountBySession(int sessionId)
    {
        var response = await _http.GetFromJsonAsync<List<ActivityCountByDateDto>>(
            $"/activity-count/{sessionId}");
        return response ?? new ();
    }

    // Отримати активність по сесії за конкретну дату (підрахунок по годинах)
    public async Task<List<ActivityCountByHourDto>> GetActivityCountBySessionAndDate(int sessionId, string date)
    {
        var response = await _http.GetFromJsonAsync<List<ActivityCountByHourDto>>(
            $"/activity-count/{sessionId}?date={date}");
        return response ?? new();
    }

    public async Task<List<SentimentByDateDto>> GetSentimentBySession(int sessionId)
    {
        var response = await _http.GetFromJsonAsync<List<SentimentByDateDto>>(
            $"/sentiment/{sessionId}");
        return response ?? new();
    }

    public async Task<List<SentimentByHourDto>> GetSentimentBySessionAndDate(int sessionId, string date)
    {
        var response = await _http.GetFromJsonAsync<List<SentimentByHourDto>>(
            $"/sentiment/{sessionId}?date={date}");
        return response ?? new();
    }


    public async Task<TopWordsResponse> GetTopWordsAsync(int sessionId)
    {
        var response = await _http.GetAsync($"/top-words/{sessionId}");

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"Помилка отримання даних: {response.StatusCode}");
        }

        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<TopWordsResponse>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return result ?? new TopWordsResponse();
    }


    public async Task<SessionSummaryResponse?> GetSessionSummaryAsync(int sessionId)
    {
        var response = await _http.GetFromJsonAsync<SessionSummaryResponse>($"/session-summary/{sessionId}");
        return response;
    }

    public async Task<List<SentimentCorrelationPerDayDto>> GetSentimentCorrelationPerDayAsync(int sessionId)
    {
        var response = await _http.GetFromJsonAsync<List<SentimentCorrelationPerDayDto>>(
            $"/pearson-per-day/{sessionId}");

        return response ?? new List<SentimentCorrelationPerDayDto>();
    }

    public async Task<ProgressInfo?> GetProgressAsync(int sessionId, string mode = "fast")
    {
        try
        {
            var response = await _http.GetAsync($"/progress/{sessionId}?mode={mode}");
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return null;

            return JsonSerializer.Deserialize<ProgressInfo>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Помилка отримання прогресу: {ex.Message}");
            return null;
        }
    }

    public async Task<int> CleanupUnprocessedSessionsAsync()
    {
        var response = await _http.DeleteAsync("/cleanup-unprocessed-sessions");

        if (response.IsSuccessStatusCode)
        {
            var contentStream = await response.Content.ReadAsStreamAsync();

            using var jsonDoc = await JsonDocument.ParseAsync(contentStream);
            if (jsonDoc.RootElement.TryGetProperty("deleted_sessions", out var deletedElement) &&
                deletedElement.TryGetInt32(out int deletedSessions))
            {
                return deletedSessions;
            }

            throw new InvalidOperationException("JSON не містить \"deleted_sessions\" як ціле число.");
        }

        throw new HttpRequestException($"Не вдалося очистити сеанси: {response.ReasonPhrase}");
    }

    public async Task<(string fileName, DateTime uploadTime)> DeleteSessionAsync(int sessionId)
    {

        var response = await _http.DeleteAsync($"sessions/{sessionId}");

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"Помилка видалення сесії: {response.StatusCode}");
        }

        // Читаємо JSON як динамічний об'єкт
        var jsonResponse = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();

        if (jsonResponse == null ||
            !jsonResponse.TryGetValue("file_name", out var fileNameObj) ||
            !jsonResponse.TryGetValue("upload_time", out var uploadTimeObj))
        {
            throw new Exception("Неможливо розпарсити відповідь сервера.");
        }

        string fileName = fileNameObj.ToString();

        // Конвертуємо upload_time в DateTime (припускаємо ISO-формат)
        DateTime uploadTime = DateTime.Parse(uploadTimeObj.ToString());

        return (fileName, uploadTime);
    }
}

