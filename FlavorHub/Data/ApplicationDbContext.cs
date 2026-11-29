using FlavorHub.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FlavorHub.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Cuisine> Cuisines { get; set; }

        public DbSet<Recipe> Recipes { get; set; }

        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cuisine>().HasData(
                new Cuisine { CuisineId = 1, Name = "Jamaican", Description = "Island flavours: jerk, stews and rice and peas" },
                new Cuisine { CuisineId = 2, Name = "Italian", Description = "Pasta, pizza and slow-cooked sauces" },
                new Cuisine { CuisineId = 3, Name = "Indian", Description = "Curries, breads and rich spices" }
            );

            modelBuilder.Entity<Recipe>().HasData(
                new Recipe { RecipeId = 1, Title = "Jerk Chicken", Ingredients = "Chicken, scotch bonnet, thyme, allspice, scallion", Instructions = "Marinate overnight, then grill until cooked through.", DateCreated = new DateTime(2026, 11, 1), CuisineId = 1 },
                new Recipe { RecipeId = 2, Title = "Rice and Peas", Ingredients = "Rice, kidney beans, coconut milk, thyme, scallion", Instructions = "Simmer the beans in coconut milk, add rice and cook.", DateCreated = new DateTime(2026, 11, 2), CuisineId = 1 },
                new Recipe { RecipeId = 3, Title = "Spaghetti Carbonara", Ingredients = "Spaghetti, eggs, pecorino, bacon, black pepper", Instructions = "Cook the pasta, then toss with the egg and cheese off the heat.", DateCreated = new DateTime(2026, 11, 3), CuisineId = 2 },
                new Recipe { RecipeId = 4, Title = "Chicken Curry", Ingredients = "Chicken, curry powder, onion, garlic, ginger, potato", Instructions = "Brown the chicken, add the spices, then simmer until tender.", DateCreated = new DateTime(2026, 11, 4), CuisineId = 3 }
            );

            modelBuilder.Entity<Review>().HasData(
                new Review { ReviewId = 1, Rating = 5, Comment = "Perfect spice level, will make it again", DateCreated = new DateTime(2026, 11, 5), RecipeId = 1 },
                new Review { ReviewId = 2, Rating = 4, Comment = "Good, I added more thyme", DateCreated = new DateTime(2026, 11, 5), RecipeId = 2 },
                new Review { ReviewId = 3, Rating = 5, Comment = "Creamy and quick", DateCreated = new DateTime(2026, 11, 6), RecipeId = 3 }
            );

            modelBuilder.Entity<Cuisine>()
                .HasIndex(cuisine => cuisine.Name)
                .IsUnique();
        }
    }
}