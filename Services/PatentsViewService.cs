using PatentValidator.API.Models;
using PatentValidator.API.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;

namespace PatentValidator.API.Services
{
    public class PatentsViewService : IPatentsViewService
    {
        private readonly HttpClient _httpClient;
        private readonly ApiSettings _apiSettings;
        private readonly ILogger<PatentsViewService> _logger;

        public PatentsViewService(
            HttpClient httpClient,
            IOptions<ApiSettings> apiSettings,
            ILogger<PatentsViewService> logger)
        {
            _httpClient = httpClient;
            _apiSettings = apiSettings.Value;
            _logger = logger;
        }

        public async Task<List<Patent>> SearchPatentsAsync(string query, string? category = null)
        {
            try
            {
                _logger.LogInformation($"Searching patents for query: {query}");

                // Construir la consulta para PatentsView API
                // Simplificamos la query para evitar problemas de tipo implícito
                var searchQuery = new
                {
                    q = new
                    {
                        _text_any = new
                        {
                            patent_abstract = query
                        }
                    },
                    f = new string[]
                    {
                        "patent_number",
                        "patent_title",
                        "patent_abstract",
                        "patent_date",
                        "inventor_first_name",
                        "inventor_last_name",
                        "assignee_organization"
                    },
                    o = new
                    {
                        per_page = 10
                    }
                };

                var jsonContent = JsonConvert.SerializeObject(searchQuery);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // Agregar API key si está configurada
                if (!string.IsNullOrEmpty(_apiSettings.PatentsViewApiKey))
                {
                    _httpClient.DefaultRequestHeaders.Add("X-Api-Key", _apiSettings.PatentsViewApiKey);
                }

                var response = await _httpClient.PostAsync(_apiSettings.PatentsViewApiUrl, content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var patentsResponse = JsonConvert.DeserializeObject<PatentsViewResponse>(responseContent);

                _logger.LogInformation($"Found {patentsResponse?.Patents?.Count ?? 0} patents");

                return patentsResponse?.Patents ?? new List<Patent>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching patents in PatentsView API");
                throw new Exception("Error al buscar patentes en la base de datos", ex);
            }
        }
    }
}
