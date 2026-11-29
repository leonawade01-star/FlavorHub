using FlavorHub.Data;
using FlavorHub.Models;
using Microsoft.EntityFrameworkCore;

namespace FlavorHub.Services
{
    public class RecipeQueries
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<RecipeQueries> _logger;

        public RecipeQueries(ApplicationDbContext db, ILogger<RecipeQueries> logger)
        {
            _db = db;
            _logger = logger;
        }

        public List<Recipe> SearchLinq(string? search, string? sort)
        {
            IQueryable<Recipe> query = _db.Recipes.Include(recipe => recipe.Cuisine);
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(recipe => recipe.Title.Contains(search));
            }
            if (sort == "newest")
            {
                query = query.OrderByDescending(recipe => recipe.DateCreated);
            }
            else
            {
                query = query.OrderBy(recipe => recipe.Title);
            }
            return query.ToList();
        }

        public List<Recipe> SearchSql(string search)
        {
            string pattern = "%" + search + "%";
            return _db.Recipes
                .FromSql($"SELECT * FROM Recipes WHERE Title LIKE {pattern} ORDER BY Title")
                .ToList();
        }

        public string? CuisineNameOf(int recipeId)
        {
            Recipe? recipe = _db.Recipes.Find(recipeId);
            if (recipe == null)
            {
                return null;
            }
            return recipe.Cuisine?.Name;
        }
        public bool TryAddCuisine(Cuisine cuisine, out string message)
        {
            _db.Cuisines.Add(cuisine);
            try
            {
                _db.SaveChanges();
                message = cuisine.Name + " was added";
                return true;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Could not add cuisine {Name}", cuisine.Name);
                _db.Entry(cuisine).State = EntityState.Detached;
                message = "Another cuisine already has that name";
                return false;
            }
        }
    }
}