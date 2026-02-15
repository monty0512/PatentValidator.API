using PatentValidator.API.Models;
using PatentValidator.API.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;

namespace PatentValidator.API.Services
{
    public class GeminiService : IGeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly ApiSettings _apiSettings;
        private readonly ILogger<GeminiService> _logger;

        public GeminiService(
            HttpClient httpClient,
            IOptions<ApiSettings> apiSettings,
            ILogger<GeminiService> logger)
        {
            _httpClient = httpClient;
            _apiSettings = apiSettings.Value;
            _logger = logger;
        }

        public async Task<string> AnalyzePatentSimilarityAsync(string userInvention, List<Patent> existingPatents)
        {
            try
            {
                _logger.LogInformation("Analyzing patent similarity with Gemini AI");

                var patentsInfo = string.Join("\n\n", existingPatents.Select((p, i) => 
                    $"PATENTE {i + 1}:\n" +
                    $"Número: {p.Patent_number}\n" +
                    $"Título: {p.Patent_title}\n" +
                    $"Resumen: {p.Patent_abstract}\n" +
                    $"Fecha: {p.Patent_date}"));

                var prompt = $@"Eres un experto en análisis de patentes. Tu tarea es determinar si una invención es innovadora o si ya existe una patente similar.

INVENCIÓN DEL USUARIO:
{userInvention}

PATENTES EXISTENTES ENCONTRADAS:
{patentsInfo}

Analiza cuidadosamente y proporciona:
1. Un porcentaje de innovación (0-100) donde:
   - 0-30: Ya existe una patente muy similar
   - 31-60: Hay patentes relacionadas pero con diferencias
   - 61-85: Es innovadora con algunos elementos conocidos
   - 86-100: Altamente innovadora y única

2. Estado: 'existing' (ya existe), 'similar' (similar pero diferente), o 'innovative' (innovadora)

3. Análisis detallado explicando:
   - Similitudes con patentes existentes
   - Diferencias clave
   - Aspectos únicos de la invención

4. Recomendaciones específicas para el inventor

Responde SOLO en formato JSON con esta estructura exacta:
{{
  ""innovation_score"": [número 0-100],
  ""status"": ""[existing/similar/innovative]"",
  ""analysis"": ""[tu análisis detallado]"",
  ""recommendations"": [""recomendación 1"", ""recomendación 2"", ""recomendación 3""]
}}";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    }
                };

                var jsonContent = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var url = $"{_apiSettings.GeminiApiUrl}?key={_apiSettings.GeminiApiKey}";
                var response = await _httpClient.PostAsync(url, content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var geminiResponse = JsonConvert.DeserializeObject<dynamic>(responseContent);

                // Extraer el texto de la respuesta
                string aiResponse = geminiResponse?.candidates?[0]?.content?.parts?[0]?.text?.ToString() ?? "";

                _logger.LogInformation("Gemini AI analysis completed successfully");

                return aiResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing patent with Gemini AI");
                throw new Exception("Error al analizar la patente con IA", ex);
            }
        }

        public async Task<string> TranslateTextAsync(string text, string targetLanguage)
        {
            try
            {
                _logger.LogInformation($"Translating text to {targetLanguage} with Gemini AI");

                var prompt = targetLanguage.ToLower() == "en"
                    ? $"Translate the following text from Spanish to English. Return ONLY the translation, no explanations:\n\n{text}"
                    : $"Translate the following text from English to Spanish. Return ONLY the translation, no explanations:\n\n{text}";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    }
                };

                var jsonContent = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var url = $"{_apiSettings.GeminiApiUrl}?key={_apiSettings.GeminiApiKey}";
                var response = await _httpClient.PostAsync(url, content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var geminiResponse = JsonConvert.DeserializeObject<dynamic>(responseContent);

                string translation = geminiResponse?.candidates?[0]?.content?.parts?[0]?.text?.ToString() ?? text;

                _logger.LogInformation("Translation completed successfully");

                return translation.Trim();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error translating text with Gemini AI");
                return text; // Devolver el texto original si falla la traducción
            }
        }
    }
}
