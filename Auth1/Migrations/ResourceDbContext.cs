using Microsoft.EntityFrameworkCore;

namespace ResourceApi.Data
{
    public class ResourceDbContext : DbContext
    {
        public ResourceDbContext(DbContextOptions<ResourceDbContext> options)
            : base(options)
        {
        }

        public DbSet<Recipe> Recipes { get; set; } = default!;
        public DbSet<Ingredient> Ingredients { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed one recipe
            modelBuilder.Entity<Recipe>().HasData(new Recipe
            {
                Id = 1,
                Title = "Chicken Adobo",
                InternalComments = "Grandma's secret",
                Instruction = "Combine and simmer."
            });

            // Seed ingredients linked to RecipeId = 1
            modelBuilder.Entity<Ingredient>().HasData(
                new Ingredient
                {
                    Id = 1,
                    Description = "Chicken",
                    Quantity = "1",
                    UnitOfMeasure = "kg",
                    RecipeId = 1
                },
                new Ingredient
                {
                    Id = 2,
                    Description = "Soy Sauce",
                    Quantity = "0.5",
                    UnitOfMeasure = "cup",
                    RecipeId = 1
                }
            );
        }
    }
}