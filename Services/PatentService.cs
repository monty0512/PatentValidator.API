using PatentValidator.API.Models;
using Newtonsoft.Json;

namespace PatentValidator.API.Services
{
    public class PatentService : IPatentService
    {
        private readonly IPatentsViewService _patentsViewService;
        private readonly IGeminiService _geminiService;
        private readonly ITranslationService _translationService;
        private readonly ILogger<PatentService> _logger;

        public PatentService(
            IPatentsViewService patentsViewService,
            IGeminiService geminiService,
            ITranslationService translationService,
            ILogger<PatentService> logger)
        {
            _patentsViewService = patentsViewService;
            _geminiService = geminiService;
            _translationService = translationService;
            _logger = logger;
        }

        public async Task<PatentValidationResponse> ValidatePatentAsync(PatentValidationRequest request)
        {
            try
            {
                _logger.LogInformation($"Starting patent validation for: {request.Title}");

                // Paso 1: Traducir al inglés si es necesario (PatentsView está en inglés)
                string searchQuery = request.Language.ToLower() == "es"
                    ? await _translationService.TranslateAsync($"{request.Title} {request.Description}", "en")
                    : $"{request.Title} {request.Description}";

                _logger.LogInformation("Translation completed, searching patents...");

                // Paso 2: Buscar patentes similares en PatentsView
                var existingPatents = await _patentsViewService.SearchPatentsAsync(searchQuery, request.Category);

                _logger.LogInformation($"Found {existingPatents.Count} existing patents");

                // Paso 3: Si no hay patentes similares, es innovadora
                if (!existingPatents.Any())
                {
                    return new PatentValidationResponse
                    {
                        IsInnovative = true,
                        InnovationScore = 95,
                        Status = "innovative",
                        Message = "¡Excelente! No se encontraron patentes similares en la base de datos.",
                        SimilarPatents = new List<SimilarPatent>(),
                        AiAnalysis = "No se encontraron patentes similares en la base de datos de PatentsView. Tu invención parece ser única y altamente innovadora.",
                        Recommendations = new List<string>
                        {
                            "Considera realizar una búsqueda más exhaustiva en otras bases de datos de patentes",
                            "Documenta bien todos los aspectos técnicos de tu invención",
                            "Consulta con un abogado de patentes para proceder con el registro",
                            "Considera proteger tu invención con una patente provisional"
                        }
                    };
                }

                // Paso 4: Analizar con IA la similitud
                string userInventionDescription = $"Título: {request.Title}\nDescripción: {request.Description}";
                string aiAnalysisResult = await _geminiService.AnalyzePatentSimilarityAsync(
                    userInventionDescription,
                    existingPatents);

                _logger.LogInformation("AI analysis completed");

                // Paso 5: Parsear la respuesta de la IA
                var aiResponse = ParseAiResponse(aiAnalysisResult);

                // Paso 6: Traducir resultados al español si es necesario
                if (request.Language.ToLower() == "es")
                {
                    aiResponse.Analysis = await _translationService.TranslateAsync(aiResponse.Analysis, "es");
                    for (int i = 0; i < aiResponse.Recommendations.Count; i++)
                    {
                        aiResponse.Recommendations[i] = await _translationService.TranslateAsync(aiResponse.Recommendations[i], "es");
                    }
                }

                // Paso 7: Construir la respuesta final
                var response = new PatentValidationResponse
                {
                    IsInnovative = aiResponse.InnovationScore > 60,
                    InnovationScore = aiResponse.InnovationScore,
                    Status = aiResponse.Status,
                    Message = GetStatusMessage(aiResponse.InnovationScore),
                    AiAnalysis = aiResponse.Analysis,
                    Recommendations = aiResponse.Recommendations,
                    SimilarPatents = existingPatents.Take(5).Select((p, index) => new SimilarPatent
                    {
                        PatentNumber = p.Patent_number,
                        Title = p.Patent_title,
                        Abstract = p.Patent_abstract ?? "Sin resumen disponible",
                        PatentDate = DateTime.TryParse(p.Patent_date, out var date) ? date : null,
                        SimilarityScore = CalculateSimilarityScore(index, existingPatents.Count),
                        Url = $"https://patents.google.com/patent/{p.Patent_number}",
                        Inventors = p.Inventors?.Select(i => $"{i.Inventor_first_name} {i.Inventor_last_name}").ToList() ?? new List<string>(),
                        Assignee = p.Assignees?.FirstOrDefault()?.Assignee_organization ?? "No especificado"
                    }).ToList()
                };

                _logger.LogInformation($"Patent validation completed. Innovation score: {response.InnovationScore}");

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during patent validation");
                throw new Exception("Error al validar la patente", ex);
            }
        }

        private (double InnovationScore, string Status, string Analysis, List<string> Recommendations) ParseAiResponse(string aiResponse)
        {
            try
            {
                // Limpiar la respuesta (remover markdown si existe)
                aiResponse = aiResponse.Trim();
                if (aiResponse.StartsWith("```json"))
                {
                    aiResponse = aiResponse.Substring(7);
                }
                if (aiResponse.EndsWith("```"))
                {
                    aiResponse = aiResponse.Substring(0, aiResponse.Length - 3);
                }

                var parsed = JsonConvert.DeserializeObject<dynamic>(aiResponse);

                return (
                    InnovationScore: (double)(parsed?.innovation_score ?? 50),
                    Status: (string)(parsed?.status ?? "similar"),
                    Analysis: (string)(parsed?.analysis ?? "Análisis no disponible"),
                    Recommendations: parsed?.recommendations?.ToObject<List<string>>() ?? new List<string>()
                );
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not parse AI response, using defaults");
                return (
                    InnovationScore: 50,
                    Status: "similar",
                    Analysis: aiResponse,
                    Recommendations: new List<string> { "Consulta con un experto en patentes para mayor claridad" }
                );
            }
        }

        private string GetStatusMessage(double score)
        {
            return score switch
            {
                <= 30 => "Ya existe una patente muy similar. Se recomienda revisar las patentes encontradas.",
                <= 60 => "Se encontraron patentes relacionadas. Tu idea tiene elementos similares pero con diferencias importantes.",
                <= 85 => "Tu idea es innovadora con algunos elementos conocidos. Buen potencial de patentabilidad.",
                _ => "¡Tu idea es altamente innovadora! Excelente potencial para una nueva patente."
            };
        }

        private double CalculateSimilarityScore(int index, int total)
        {
            // Simulación de score de similitud basado en el ranking
            return Math.Max(95 - (index * 15), 50);
        }
    }
}
