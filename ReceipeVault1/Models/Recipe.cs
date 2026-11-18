
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ReceipeVault1.Models
{
    public class Recipe
    {
        [Key]
        public int RecipeId { get; set; }

        [Required(ErrorMessage = "Recipe name is required.")]
        [StringLength(100)]
        [Display(Name = "Recipe Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(1, 1000)]
        [Display(Name = "Cooking Time (Minutes)")]
        public int CookingTime { get; set; }

        [Required(ErrorMessage = "Instructions are required.")]
        public string Instructions { get; set; } = string.Empty;

        // One recipe can have many ingredients
        public ICollection<Ingredient> Ingredients { get; set; }
            = new List<Ingredient>();
    }
}
