
using FlavorHub.Data;
using FlavorHub.Models;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlavorHub.Controllers
{
    public class CuisinesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CuisinesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cuisine cuisine)
        {
            if (!ModelState.IsValid)
            {
                return View(cuisine);
            }

        if (_context.Cuisines.Any(c => c.Name == cuisine.Name))
            {
                ModelState.AddModelError("Name", "That cuisine already exists!");
                return View(cuisine);
            }

            _context.Cuisines.Add(cuisine);
            await _context.SaveChangesAsync();


            TempData["Message"] = "Cuisine added!";
            return RedirectToAction("Index", "Recipes");
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var cuisine = await _context.Cuisines.FindAsync(id);
            if (cuisine == null) return NotFound();

            return View(cuisine);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Cuisine cuisine)
        {
            if (id != cuisine.CuisineId) return NotFound();

            if (!ModelState.IsValid) return View(cuisine);

            _context.Update(cuisine);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Cuisine updated!";
            return RedirectToAction("Index", "Recipes");
        }
    }
}



