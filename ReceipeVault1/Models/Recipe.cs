
using System.ComponentModel.DataAnnotations;

namespace RecipeVault.Models
{
    public class Recipe
    {
        public int RecipeId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public int CookingTime { get; set; }

        [Required]
        public string Instructions { get; set; } = string.Empty;

        // One recipe can have many ingredients
        public ICollection<Ingredient> Ingredients { get; set; }
            = new List<Ingredient>();
    }
}
