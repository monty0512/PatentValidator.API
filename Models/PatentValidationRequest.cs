using System.ComponentModel.DataAnnotations;

namespace PatentValidator.API.Models
{
    public class PatentValidationRequest
    {
        [Required(ErrorMessage = "El título es requerido")]
        [StringLength(500, ErrorMessage = "El título no puede exceder 500 caracteres")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es requerida")]
        [StringLength(5000, ErrorMessage = "La descripción no puede exceder 5000 caracteres")]
        public string Description { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "La categoría no puede exceder 200 caracteres")]
        public string? Category { get; set; }

        public List<string>? Keywords { get; set; }

        public string Language { get; set; } = "es"; // "es" o "en"
    }
}
