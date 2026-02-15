using PatentValidator.API.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;

namespace PatentValidator.API.Services
{
    public class TranslationService : ITranslationService
    {
        private readonly HttpClient _httpClient;
        private readonly ApiSettings _apiSettings;
        private readonly ILogger<TranslationService> _logger;
        private readonly IGeminiService _geminiService;

        public TranslationService(
            HttpClient httpClient,
            IOptions<ApiSettings> apiSettings,
            ILogger<TranslationService> logger,
            IGeminiService geminiService)
        {
            _httpClient = httpClient;
            _apiSettings = apiSettings.Value;
            _logger = logger;
            _geminiService = geminiService;
        }

        public async Task<string> TranslateAsync(string text, string targetLanguage)
        {
            // Si DeepL está configurado, usarlo; sino usar Gemini
            if (!string.IsNullOrEmpty(_apiSettings.DeepLApiKey))
            {
                return await TranslateWithDeepLAsync(text, targetLanguage);
            }
            else
            {
                return await _geminiService.TranslateTextAsync(text, targetLanguage);
            }
        }

        private async Task<string> TranslateWithDeepLAsync(string text, string targetLanguage)
        {
            try
            {
                _logger.LogInformation($"Translating with DeepL to {targetLanguage}");

                var targetLang = targetLanguage.ToUpper() == "EN" ? "EN-US" : "ES";

                var formContent = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("text", text),
                    new KeyValuePair<string, string>("target_lang", targetLang),
                    new KeyValuePair<string, string>("auth_key", _apiSettings.DeepLApiKey!)
                });

                var response = await _httpClient.PostAsync(_apiSettings.DeepLApiUrl, formContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var deepLResponse = JsonConvert.DeserializeObject<dynamic>(responseContent);

                string translation = deepLResponse?.translations?[0]?.text?.ToString() ?? text;

                _logger.LogInformation("DeepL translation completed successfully");

                return translation;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error translating with DeepL, falling back to Gemini");
                return await _geminiService.TranslateTextAsync(text, targetLanguage);
            }
        }
    }
}
