using PatentValidator.API.Models;

namespace PatentValidator.API.Services
{
    public interface IPatentService
    {
        Task<PatentValidationResponse> ValidatePatentAsync(PatentValidationRequest request);
    }

    public interface IPatentsViewService
    {
        Task<List<Patent>> SearchPatentsAsync(string query, string? category = null);
    }

    public interface IGeminiService
    {
        Task<string> AnalyzePatentSimilarityAsync(string userInvention, List<Patent> existingPatents);
        Task<string> TranslateTextAsync(string text, string targetLanguage);
    }

    public interface ITranslationService
    {
        Task<string> TranslateAsync(string text, string targetLanguage);
    }
}
