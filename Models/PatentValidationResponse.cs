namespace PatentValidator.API.Models
{
    public class PatentValidationResponse
    {
        public bool IsInnovative { get; set; }
        public double InnovationScore { get; set; } // 0-100
        public string Status { get; set; } = string.Empty; // "innovative", "similar", "existing"
        public string Message { get; set; } = string.Empty;
        public List<SimilarPatent> SimilarPatents { get; set; } = new();
        public string AiAnalysis { get; set; } = string.Empty;
        public List<string> Recommendations { get; set; } = new();
    }

    public class SimilarPatent
    {
        public string PatentNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Abstract { get; set; } = string.Empty;
        public DateTime? PatentDate { get; set; }
        public double SimilarityScore { get; set; } // 0-100
        public string Url { get; set; } = string.Empty;
        public List<string> Inventors { get; set; } = new();
        public string Assignee { get; set; } = string.Empty;
    }
}
