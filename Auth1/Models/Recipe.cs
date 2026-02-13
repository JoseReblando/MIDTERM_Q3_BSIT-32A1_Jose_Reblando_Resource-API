using System.ComponentModel.DataAnnotations;

namespace ResourceApi.Data
{
    public class Recipe
    {
        [Key]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        // Internal-only field (not exposed by DTOs)
        public string InternalComments { get; set; } = string.Empty;

        public string Instruction { get; set; } = string.Empty;

        public List<Ingredient> Ingredients { get; set; } = new();
    }
}