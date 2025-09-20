using System.ComponentModel.DataAnnotations;

namespace RecipeApp.Models
{
    public class Recipe
    {
        public int RecipeId { get; set; }  // Primary key
        
        [Required(ErrorMessage = "Recipe name is required.")]
        [StringLength(100, ErrorMessage = "Recipe name cannot exceed 100 characters.")]
        [Display(Name = "Recipe Name")]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        [Display(Name = "Description")]
        public string? Description { get; set; }
        
        [Display(Name = "Recipe Image URL")]
        [StringLength(500, ErrorMessage = "Image URL cannot exceed 500 characters.")]
        public string? ImageUrl { get; set; }

        // Navigation property for related Ingredients
        public ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
    }
}
