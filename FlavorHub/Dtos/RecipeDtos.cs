namespace FlavorHub.DTOs
{
    public record LoginRequestDto(string Email, string Password);

    public record LoginResponseDto(string Token, DateTime ExpiresAtUtc, string Email, IEnumerable<string> Roles);

    public class RecipeDto
    {
        public int RecipeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;
        public int CuisineId { get; set; }
    }

    public class CreateRecipeDto
    {
        public string Title { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;
        public int CuisineId { get; set; }
    }

    public class UpdateRecipeDto
    {
        public string Title { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;
        public int CuisineId { get; set; }
    }
}
