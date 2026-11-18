
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReceipeVault1.Models
{
    public class Ingredient
    {
        [Key]
        public int IngredientId { get; set; }

        [Required(ErrorMessage = "Ingredient name is required.")]
        [StringLength(100)]
        [Display(Name = "Ingredient Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 10000)]
        public decimal Quantity { get; set; }

        [Required]
        [StringLength(30)]
        public string Unit { get; set; } = string.Empty;

        // Foreign key to Recipe
        [Required]
        [ForeignKey(nameof(Recipe))]
        public int RecipeId { get; set; }

        // Navigation property
        public Recipe? Recipe { get; set; }
    }
}
