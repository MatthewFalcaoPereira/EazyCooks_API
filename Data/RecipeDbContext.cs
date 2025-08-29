using Microsoft.EntityFrameworkCore;
using RecipeShare.API.Models;

namespace RecipeShare.API.Data;

public class RecipeDbContext : DbContext
{
    public RecipeDbContext(DbContextOptions<RecipeDbContext> options) : base(options) { }

    public DbSet<Recipe> Recipes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Recipe>().HasData(
            new Recipe
            {
                Id = 1,
                Title = "Classic Spaghetti Carbonara",
                Ingredients = "Spaghetti,Eggs,Pancetta,Parmesan Cheese,Black Pepper",
                Steps = "1. Cook pasta. 2. Fry pancetta. 3. Mix eggs and cheese. 4. Combine everything.",
                CookingTimeInMinutes = 20,
                DietaryTags = "Contains-Dairy,Contains-Gluten"
            },
            new Recipe
            {
                Id = 2,
                Title = "Vegan Lentil Soup",
                Ingredients = "Lentils,Carrots,Celery,Onion,Vegetable Broth,Spices",
                Steps = "1. Sauté vegetables. 2. Add lentils and broth. 3. Simmer until tender.",
                CookingTimeInMinutes = 45,
                DietaryTags = "Vegan,Gluten-Free"
            },
            new Recipe
            {
                Id = 3,
                Title = "Simple Grilled Chicken",
                Ingredients = "Chicken Breast,Olive Oil,Salt,Pepper,Lemon",
                Steps = "1. Season chicken. 2. Grill for 6-8 minutes per side. 3. Squeeze lemon over top.",
                CookingTimeInMinutes = 15,
                DietaryTags = "Gluten-Free"
            }
        );
    }
}