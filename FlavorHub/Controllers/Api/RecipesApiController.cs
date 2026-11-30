using FlavorHub.Data;
using FlavorHub.Dtos;
using FlavorHub.DTOs;
using FlavorHub.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FlavorHub.Controllers.Api
{
    // The same recipes as the pages, sent as JSON. DTOs only, never the entity classes.
    // ControllerBase, not Controller: an API has no views.
    [ApiController]
    [Route("api/recipes")]
    public class RecipesApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<RecipesApiController> _logger;

        public RecipesApiController(ApplicationDbContext db, ILogger<RecipesApiController> logger)
        {
            _db = db;
            _logger = logger;
        }

        // Turns one Recipe (a database row) into one RecipeDto (what the API sends)
        private RecipeDto ToDto(Recipe recipe)
        {
            RecipeDto dto = new RecipeDto();
            dto.RecipeId = recipe.RecipeId;
            dto.Title = recipe.Title;
            dto.Ingredients = recipe.Ingredients;
            dto.Instructions = recipe.Instructions;
            dto.CuisineId = recipe.CuisineId ?? 0;
            return dto;
        }

        // GET /api/recipes: every recipe, A to Z. 200 and a JSON list.
        [AllowAnonymous]
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Recipe> recipes = _db.Recipes.OrderBy(recipe => recipe.Title).ToList();

            List<RecipeDto> result = new List<RecipeDto>();
            foreach (Recipe recipe in recipes)
            {
                result.Add(ToDto(recipe));
            }
            return Ok(result);
        }

        // GET /api/recipes/3: one recipe. 200, or 404 if there is no such Id.
        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public IActionResult GetOne(int id)
        {
            Recipe? recipe = _db.Recipes.Find(id);
            if (recipe == null)
            {
                return NotFound();
            }
            return Ok(ToDto(recipe));
        }

        // POST /api/recipes: add a recipe. A token is enough (any logged-in user).
        // 201 + Location, 400 if a rule fails or the cuisine doesn't exist, 409 if the title is taken.
        // No token or a bad one = 401.
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        public IActionResult Create(CreateRecipeDto input)
        {
            if (!_db.Cuisines.Any(cuisine => cuisine.CuisineId == input.CuisineId))
            {
                return BadRequest(new { message = "There is no cuisine with that CuisineId" });
            }

            string title = input.Title.Trim();
            if (_db.Recipes.Any(recipe => recipe.Title.ToLower() == title.ToLower()))
            {
                return Conflict(new { message = "A recipe with this title already exists" });
            }

            Recipe recipe = new Recipe();
            recipe.Title = title;
            recipe.Ingredients = input.Ingredients;
            recipe.Instructions = input.Instructions;
            recipe.CuisineId = input.CuisineId;
            // "sub" is the user's Id: the login put it in the token
            recipe.UserId = User.FindFirstValue("sub");
            recipe.DateCreated = DateTime.Now;

            _db.Recipes.Add(recipe);
            try
            {
                _db.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Could not add recipe {Title}", title);
                return Conflict(new { message = "Duplicate recipe detected" });
            }

            return CreatedAtAction(nameof(GetOne), new { id = recipe.RecipeId }, ToDto(recipe));
        }

        // PUT /api/recipes/2: replace recipe 2's details.
        // 204, 404 if there is no recipe 2, 400 if a rule fails, 409 if the title is another recipe's.
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, UpdateRecipeDto input)
        {
            Recipe? recipe = _db.Recipes.Find(id);
            if (recipe == null)
            {
                return NotFound();
            }
            if (!_db.Cuisines.Any(cuisine => cuisine.CuisineId == input.CuisineId))
            {
                return BadRequest(new { message = "There is no cuisine with that CuisineId" });
            }

            string title = input.Title.Trim();
            if (_db.Recipes.Any(other => other.RecipeId != id && other.Title.ToLower() == title.ToLower()))
            {
                return Conflict(new { message = "Another recipe already has this title" });
            }

            recipe.Title = title;
            recipe.Ingredients = input.Ingredients;
            recipe.Instructions = input.Instructions;
            recipe.CuisineId = input.CuisineId;

            try
            {
                _db.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Could not update recipe {Id}", id);
                return Conflict(new { message = "Duplicate recipe detected" });
            }
            return NoContent();
        }

        // DELETE /api/recipes/5: a token AND the token says Admin or Moderator.
        // A Member gets 403. 204, or 404 if it is already gone.
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Moderator")]
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            Recipe? recipe = _db.Recipes.Find(id);
            if (recipe == null)
            {
                return NotFound();
            }
            _db.Recipes.Remove(recipe);
            _db.SaveChanges();
            return NoContent();
        }
    }
}