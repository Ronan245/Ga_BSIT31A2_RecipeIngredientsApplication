// Recipe ingredient management JavaScript
document.addEventListener('DOMContentLoaded', function () {
    let ingredientCount = 1;

    // Add ingredient functionality
    const addIngredientBtn = document.getElementById('add-ingredient');
    const ingredientsContainer = document.getElementById('ingredients-container');

    if (addIngredientBtn && ingredientsContainer) {
        addIngredientBtn.addEventListener('click', function () {
            const newIngredientDiv = document.createElement('div');
            newIngredientDiv.className = 'ingredient-item mb-3 p-4 rounded-3';
            newIngredientDiv.style.background = '#f8f9fa';
            newIngredientDiv.style.border = '2px dashed #dee2e6';
            newIngredientDiv.innerHTML = `
                <div class="row g-3 align-items-end">
                    <div class="col-md-5">
                        <label class="form-label small fw-semibold text-muted">INGREDIENT</label>
                        <input type="text" class="form-control form-control-lg" name="Ingredients[${ingredientCount}].Name" placeholder="e.g., All-purpose flour" required />
                    </div>
                    <div class="col-md-3">
                        <label class="form-label small fw-semibold text-muted">AMOUNT</label>
                        <input type="number" class="form-control form-control-lg" name="Ingredients[${ingredientCount}].Quantity" placeholder="2" step="0.01" min="0.01" required />
                    </div>
                    <div class="col-md-3">
                        <label class="form-label small fw-semibold text-muted">UNIT</label>
                        <select class="form-select form-select-lg" name="Ingredients[${ingredientCount}].Unit" required>
                            <option value="">Choose...</option>
                            <option value="cup">Cup(s)</option>
                            <option value="tbsp">Tablespoon</option>
                            <option value="tsp">Teaspoon</option>
                            <option value="oz">Ounce</option>
                            <option value="lb">Pound</option>
                            <option value="g">Gram</option>
                            <option value="kg">Kilogram</option>
                            <option value="ml">Milliliter</option>
                            <option value="l">Liter</option>
                            <option value="piece">Piece(s)</option>
                            <option value="pinch">Pinch</option>
                            <option value="dash">Dash</option>
                        </select>
                    </div>
                    <div class="col-md-1">
                        <button type="button" class="btn btn-outline-danger remove-ingredient">
                            <i class="fas fa-times"></i>
                        </button>
                    </div>
                </div>
            `;

            ingredientsContainer.appendChild(newIngredientDiv);
            ingredientCount++;

            // Add remove functionality to the new button
            const removeBtn = newIngredientDiv.querySelector('.remove-ingredient');
            removeBtn.addEventListener('click', function () {
                newIngredientDiv.remove();
            });
        });
    }

    // Remove ingredient functionality for existing ingredients
    document.addEventListener('click', function (e) {
        if (e.target.classList.contains('remove-ingredient') || e.target.closest('.remove-ingredient')) {
            const ingredientItem = e.target.closest('.ingredient-item');
            if (ingredientItem) {
                ingredientItem.remove();
            }
        }
    });

    // Search functionality
    const searchInput = document.getElementById('recipe-search');
    const recipeTable = document.getElementById('recipes-table');
    
    if (searchInput && recipeTable) {
        searchInput.addEventListener('input', function () {
            const searchTerm = this.value.toLowerCase();
            const rows = recipeTable.querySelectorAll('tbody tr');

            rows.forEach(function (row) {
                const recipeName = row.querySelector('td:first-child').textContent.toLowerCase();
                const recipeDescription = row.querySelector('td:nth-child(2)').textContent.toLowerCase();
                const ingredients = row.querySelector('td:nth-child(3)').textContent.toLowerCase();

                if (recipeName.includes(searchTerm) || 
                    recipeDescription.includes(searchTerm) || 
                    ingredients.includes(searchTerm)) {
                    row.style.display = '';
                } else {
                    row.style.display = 'none';
                }
            });
        });
    }

    // Form validation enhancement
    const forms = document.querySelectorAll('form');
    forms.forEach(function (form) {
        form.addEventListener('submit', function (e) {
            let hasIngredients = false;
            const ingredientNames = form.querySelectorAll('input[name*="Ingredients"][name*="Name"]');
            
            ingredientNames.forEach(function (input) {
                if (input.value.trim() !== '') {
                    hasIngredients = true;
                }
            });

            if (!hasIngredients && form.querySelector('#ingredients-container')) {
                e.preventDefault();
                alert('Please add at least one ingredient to the recipe.');
                return false;
            }
        });
    });

    // Auto-resize textareas
    const textareas = document.querySelectorAll('textarea');
    textareas.forEach(function (textarea) {
        textarea.addEventListener('input', function () {
            this.style.height = 'auto';
            this.style.height = this.scrollHeight + 'px';
        });
    });

    // Initialize existing ingredients count for edit form
    const existingIngredients = document.querySelectorAll('.ingredient-item');
    if (existingIngredients.length > 0) {
        ingredientCount = existingIngredients.length;
        
        // Add remove buttons to existing ingredients
        existingIngredients.forEach(function (item) {
            if (!item.querySelector('.remove-ingredient')) {
                const removeBtn = document.createElement('button');
                removeBtn.type = 'button';
                removeBtn.className = 'btn btn-danger btn-sm remove-ingredient';
                removeBtn.innerHTML = '<i class="fas fa-trash"></i> Remove';
                
                const actionsDiv = item.querySelector('.col-md-2') || item.querySelector('.actions-column');
                if (actionsDiv) {
                    actionsDiv.appendChild(removeBtn);
                }
            }
        });
    }
});