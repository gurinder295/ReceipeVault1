
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeVault.Models;
using ReceipeVault1.Data;

public class RecipesController : Controller
{
    private readonly ApplicationDbContext _context;

    public RecipesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: RECIPES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Recipes.ToListAsync());
    }

    // GET: RECIPES/Details/5
    public async Task<IActionResult> Details(int? recipeid)
    {
        if (recipeid == null)
        {
            return NotFound();
        }

        var recipe = await _context.Recipes
            .FirstOrDefaultAsync(m => m.RecipeId == recipeid);
        if (recipe == null)
        {
            return NotFound();
        }

        return View(recipe);
    }

    // GET: RECIPES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: RECIPES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("RecipeId,Name,Description,CookingTime,Instructions,Ingredients")] Recipe recipe)
    {
        if (ModelState.IsValid)
        {
            _context.Add(recipe);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(recipe);
    }

    // GET: RECIPES/Edit/5
    public async Task<IActionResult> Edit(int? recipeid)
    {
        if (recipeid == null)
        {
            return NotFound();
        }

        var recipe = await _context.Recipes.FindAsync(recipeid);
        if (recipe == null)
        {
            return NotFound();
        }
        return View(recipe);
    }

    // POST: RECIPES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? recipeid, [Bind("RecipeId,Name,Description,CookingTime,Instructions,Ingredients")] Recipe recipe)
    {
        if (recipeid != recipe.RecipeId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(recipe);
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

    // GET: RECIPES/Delete/5
    public async Task<IActionResult> Delete(int? recipeid)
    {
        if (recipeid == null)
        {
            return NotFound();
        }

        var recipe = await _context.Recipes
            .FirstOrDefaultAsync(m => m.RecipeId == recipeid);
        if (recipe == null)
        {
            return NotFound();
        }

        return View(recipe);
    }

    // POST: RECIPES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? recipeid)
    {
        var recipe = await _context.Recipes.FindAsync(recipeid);
        if (recipe != null)
        {
            _context.Recipes.Remove(recipe);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool RecipeExists(int? recipeid)
    {
        return _context.Recipes.Any(e => e.RecipeId == recipeid);
    }
}
