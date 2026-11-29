using FlavorHub.Data;
using FlavorHub.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlavorHub.Tests
{
    public class RecipeTest
    {
        private ApplicationDbContext GetDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("TestDb_" + Guid.NewGuid())
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public void Test_1_Cuisine_Can_Be_Added()
        {
            var db = GetDb();
            db.Cuisines.Add(new Cuisine { Name = "Jamaican" });
            db.SaveChanges();

            Assert.Equal(1, db.Cuisines.Count());
            Assert.Equal("Jamaican", db.Cuisines.First().Name);
        }

        [Fact]
        public void Test_2_Recipe_Title_Is_Required()
        {
            var recipe = new Recipe { Title = "", Ingredients = "Rice", Instructions = "Cook it" };

            var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var context = new System.ComponentModel.DataAnnotations.ValidationContext(recipe);
            var isValid = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(recipe, context, results, true);

            Assert.False(isValid);
        }
    }
}



