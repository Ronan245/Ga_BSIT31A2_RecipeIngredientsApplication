using System.ComponentModel.DataAnnotations;

namespace RecipeApp.Models
{
    public class Ingredient
    {
        public int IngredientId { get; set; }  // Primary key
        
        [Required(ErrorMessage = "Ingredient name is required.")]
        [StringLength(50, ErrorMessage = "Ingredient name cannot exceed 50 characters.")]
        [Display(Name = "Ingredient Name")]
        public string Name { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Quantity is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        [Display(Name = "Quantity")]
        public double Quantity { get; set; }
        
        [Required(ErrorMessage = "Unit is required.")]
        [StringLength(20, ErrorMessage = "Unit cannot exceed 20 characters.")]
        [Display(Name = "Unit")]
        public string Unit { get; set; } = string.Empty;

        // Foreign key for Recipe
        public int RecipeId { get; set; }

        // Navigation property for related Recipe
        public Recipe? Recipe { get; set; }
    }
}
