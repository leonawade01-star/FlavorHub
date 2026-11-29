using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace FlavorHub.Models
{
    public class Review
    {
        public int ReviewId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be from 1 to 5")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Write a comment")]
        [StringLength(500, ErrorMessage = "The comment is at most 500 characters")]
        public string Comment { get; set; } = "";

        [Display(Name = "Date created")]
        public DateTime DateCreated { get; set; } = DateTime.Now;

        public int RecipeId { get; set; }
        public virtual Recipe? Recipe { get; set; }

        public string? UserId { get; set; }
        public virtual IdentityUser? User { get; set; }
    }
}