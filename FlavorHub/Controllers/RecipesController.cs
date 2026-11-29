using FlavorHub.Data;
using FlavorHub.Models;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FlavorHub.Filters;
namespace FlavorHub.Controllers
{
    [ServiceFilter(typeof(LogActionFilter))]
    public class RecipesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RecipesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string search)
        {
            var recipes = _context.Recipes.AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                recipes = recipes.Where(r => r.Title.Contains(search));
            }
            return View(await recipes.ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var recipe = await _context.Recipes.FirstOrDefaultAsync(r => r.RecipeId == id);
            if (recipe == null)
            {
                return NotFound();
            }
            return View(recipe);
        }
        public IActionResult Create()
        {
            ViewBag.CuisineId = new SelectList(_context.Cuisines, "CuisineId", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Recipe recipe)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CuisineId = new SelectList(_context.Cuisines, "CuisineId", "Name", recipe.CuisineId);
                return View(recipe);
            }

            _context.Recipes.Add(recipe);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Recipe added!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe == null) return NotFound();
            ViewBag.CuisineId = new SelectList(_context.Cuisines, "CuisineId", "Name", recipe.CuisineId);
            return View(recipe);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Recipe recipe)
        {
            if (id != recipe.RecipeId) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewBag.CuisineId = new SelectList(_context.Cuisines, "CuisineId", "Name", recipe.CuisineId);
                return View(recipe);
            }
            _context.Update(recipe);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Recipe updated!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var recipe = await _context.Recipes.Include(r => r.Cuisine).FirstOrDefaultAsync(r => r.RecipeId == id);
            if (recipe == null) return NotFound();
            return View(recipe);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe != null) _context.Recipes.Remove(recipe);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Recipe deleted!";
            return RedirectToAction("Index");
        }
    }
}
