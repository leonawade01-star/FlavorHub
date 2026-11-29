using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace FlavorHub.Models
{
    public class Recipe
    {
        public int RecipeId { get; set; }

        [Required(ErrorMessage = "Give the recipe a title")]
        [StringLength(100, ErrorMessage = "The title is at most 100 characters")]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "List the ingredients")]
        public string Ingredients { get; set; } = "";

        [Required(ErrorMessage = "Write the instructions")]
        public string Instructions { get; set; } = "";

        [Display(Name = "Date created")]
        public DateTime DateCreated { get; set; } = DateTime.Now;

        [Display(Name = "Prep time (minutes)")]
        [Range(1, 600, ErrorMessage = "Prep time must be from 1 to 600 minutes")]
        public int? PrepTimeMinutes { get; set; }

        [Display(Name = "Cuisine")]
        [Required(ErrorMessage = "Pick a cuisine")]
        public int? CuisineId { get; set; }
        public virtual Cuisine? Cuisine { get; set; }

        public string? UserId { get; set; }
        public virtual IdentityUser? User { get; set; }

        public virtual List<Review> Reviews { get; set; } = new List<Review>();
    }
}