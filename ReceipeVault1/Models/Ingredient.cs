
using System.ComponentModel.DataAnnotations;

namespace RecipeVault.Models
{
    public class Ingredient
    {
        public int IngredientId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public decimal Quantity { get; set; }

        [Required]
        [StringLength(30)]
        public string Unit { get; set; } = string.Empty;

        // Foreign key
        public int RecipeId { get; set; }

        // Navigation property
        public Recipe? Recipe { get; set; }
    }
}
