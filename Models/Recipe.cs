using System.ComponentModel.DataAnnotations;

namespace RecipeShare.API.Models
{
    public class Recipe
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public string Ingredients { get; set; } = string.Empty;

        public string Steps { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int CookingTimeInMinutes { get; set; }

        public string DietaryTags { get; set; } = string.Empty;
    }
}
