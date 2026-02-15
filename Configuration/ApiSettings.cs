namespace PatentValidator.API.Configuration
{
    public class ApiSettings
    {
        public string PatentsViewApiUrl { get; set; } = string.Empty;
        public string PatentsViewApiKey { get; set; } = string.Empty;
        public string GeminiApiUrl { get; set; } = string.Empty;
        public string GeminiApiKey { get; set; } = string.Empty;
        public string? DeepLApiUrl { get; set; }
        public string? DeepLApiKey { get; set; }
    }
}
