using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeApp.Models;
using System.Linq;
using System.Threading.Tasks;

namespace RecipeApp.Controllers
{
    public class RecipeController : Controller
    {
        private readonly RecipeDbContext _context;

        public RecipeController(RecipeDbContext context)
        {
            _context = context;
        }

        // Index action: Displays all recipes
        public async Task<IActionResult> Index()
        {
            var recipes = await _context.Recipes.Include(r => r.Ingredients).ToListAsync();
            return View(recipes);  // Returns the Index view with the list of recipes
        }

        // Details action: Displays details of a specific recipe
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipes
                .Include(r => r.Ingredients)
                .FirstOrDefaultAsync(m => m.RecipeId == id);

            if (recipe == null)
            {
                return NotFound();
            }

            return View(recipe);  // Return the Details view for the specific recipe
        }

        // Create action (GET): Show the form to create a new recipe
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,Ingredients,ImageUrl")] Recipe recipe)
        {
            if (ModelState.IsValid)
            {
                if (recipe.Ingredients != null && recipe.Ingredients.Any())
                {
                    foreach (var ingredient in recipe.Ingredients)
                    {
                        ingredient.Name = ingredient.Name.Trim();  // Example: trim whitespace from ingredient name
                    }
                }

                _context.Add(recipe);
                await _context.SaveChangesAsync();  // Save the recipe and its ingredients to the database
                return RedirectToAction(nameof(Index));  // Redirect to the Index action after saving
            }

            return View(recipe);  // Return to the view if there are validation errors
        }


        // Edit action (GET): Show the form to edit an existing recipe
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipes
                .Include(r => r.Ingredients)
                .FirstOrDefaultAsync(r => r.RecipeId == id);
            if (recipe == null)
            {
                return NotFound();
            }
            return View(recipe);  // Show the Edit form
        }

        // Edit action (POST): Handle form submission to update a recipe
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RecipeId,Name,Description,Ingredients,ImageUrl")] Recipe recipe)
        {
            if (id != recipe.RecipeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Get the existing recipe with ingredients
                    var existingRecipe = await _context.Recipes
                        .Include(r => r.Ingredients)
                        .FirstOrDefaultAsync(r => r.RecipeId == id);

                    if (existingRecipe == null)
                    {
                        return NotFound();
                    }

                    // Update recipe properties
                    existingRecipe.Name = recipe.Name;
                    existingRecipe.Description = recipe.Description;
                    existingRecipe.ImageUrl = recipe.ImageUrl;

                    // Remove existing ingredients
                    _context.Ingredients.RemoveRange(existingRecipe.Ingredients);

                    // Add new ingredients
                    if (recipe.Ingredients != null)
                    {
                        foreach (var ingredient in recipe.Ingredients)
                        {
                            if (!string.IsNullOrWhiteSpace(ingredient.Name))
                            {
                                ingredient.RecipeId = existingRecipe.RecipeId;
                                ingredient.Name = ingredient.Name.Trim();
                                _context.Ingredients.Add(ingredient);
                            }
                        }
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecipeExists(recipe.RecipeId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(recipe);
        }

        // Delete action (GET): Show the delete confirmation for a recipe
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipes
                .FirstOrDefaultAsync(m => m.RecipeId == id);
            if (recipe == null)
            {
                return NotFound();
            }

            return View(recipe);  // Show the Delete confirmation page
        }

        // Delete action (POST): Handle the deletion of a recipe
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recipe = await _context.Recipes
                .Include(r => r.Ingredients)
                .FirstOrDefaultAsync(r => r.RecipeId == id);
            
            if (recipe != null)
            {
                // Remove ingredients first (cascade delete)
                _context.Ingredients.RemoveRange(recipe.Ingredients);
                _context.Recipes.Remove(recipe);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool RecipeExists(int id)
        {
            return _context.Recipes.Any(e => e.RecipeId == id);
        }
    }
}
