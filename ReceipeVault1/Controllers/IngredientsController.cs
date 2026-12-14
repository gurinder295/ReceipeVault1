
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ReceipeVault1.Data;
using Microsoft.AspNetCore.Authorization;
using ReceipeVault1.Models;

namespace ReceipeVault1.Controllers
{
    [Authorize]
    public class IngredientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IngredientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private void LoadRecipes(object? selected = null)
        {
            ViewData["RecipeId"] = new SelectList(
                _context.Recipes.OrderBy(r => r.Name),
                "RecipeId",
                "Name",
                selected
            );
        }

        // GET: Ingredients
        public async Task<IActionResult> Index()
        {
            var ingredients = await _context.Ingredients
                .Include(i => i.Recipe)
                .AsNoTracking()
                .ToListAsync();

            return View(ingredients);
        }

        // GET: Ingredients/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var ingredient = await _context.Ingredients
                .Include(i => i.Recipe)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.IngredientId == id);

            if (ingredient == null) return NotFound();

            return View(ingredient);
        }

        // GET: Ingredients/Create
        public IActionResult Create()
        {
            LoadRecipes();
            return View();
        }

        // POST: Ingredients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,Quantity,Unit,RecipeId")]
            Ingredient ingredient)
        {
            if (!await _context.Recipes.AnyAsync(
                r => r.RecipeId == ingredient.RecipeId))
            {
                ModelState.AddModelError(
                    "RecipeId", "Please select a valid recipe.");
            }

            if (ModelState.IsValid)
            {
                _context.Ingredients.Add(ingredient);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            LoadRecipes(ingredient.RecipeId);
            return View(ingredient);
        }

        // GET: Ingredients/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ingredient = await _context.Ingredients.FindAsync(id);

            if (ingredient == null) return NotFound();

            LoadRecipes(ingredient.RecipeId);
            return View(ingredient);
        }

        // POST: Ingredients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("IngredientId,Name,Quantity,Unit,RecipeId")]
            Ingredient ingredient)
        {
            if (id != ingredient.IngredientId) return NotFound();

            if (!await _context.Recipes.AnyAsync(
                r => r.RecipeId == ingredient.RecipeId))
            {
                ModelState.AddModelError(
                    "RecipeId", "Please select a valid recipe.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ingredient);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Ingredients.AnyAsync(
                        i => i.IngredientId == id))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            LoadRecipes(ingredient.RecipeId);
            return View(ingredient);
        }

        // GET: Ingredients/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ingredient = await _context.Ingredients
                .Include(i => i.Recipe)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.IngredientId == id);

            if (ingredient == null) return NotFound();

            return View(ingredient);
        }

        // POST: Ingredients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ingredient = await _context.Ingredients.FindAsync(id);

            if (ingredient != null)
            {
                _context.Ingredients.Remove(ingredient);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
