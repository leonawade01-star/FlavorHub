using System.ComponentModel.DataAnnotations;

namespace FlavorHub.Models
{
    public class Cuisine
    {
        public int CuisineId { get; set; }

        [Required(ErrorMessage = "Give the cuisine a name")]
        [StringLength(50, ErrorMessage = "The name is at most 50 characters")]
        public string Name { get; set; } = "";

        [StringLength(300, ErrorMessage = "The description is at most 300 characters")]
        public string Description { get; set; } = "";

        public virtual List<Recipe> Recipes { get; set; } = new List<Recipe>();
    }
}