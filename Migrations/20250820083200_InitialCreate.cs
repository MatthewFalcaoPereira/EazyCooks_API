using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RecipeShare.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ingredients = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Steps = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CookingTimeInMinutes = table.Column<int>(type: "int", nullable: false),
                    DietaryTags = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "Id", "CookingTimeInMinutes", "DietaryTags", "Ingredients", "Steps", "Title" },
                values: new object[,]
                {
                    { 1, 20, "Contains-Dairy,Contains-Gluten", "Spaghetti,Eggs,Pancetta,Parmesan Cheese,Black Pepper", "1. Cook pasta. 2. Fry pancetta. 3. Mix eggs and cheese. 4. Combine everything.", "Classic Spaghetti Carbonara" },
                    { 2, 45, "Vegan,Gluten-Free", "Lentils,Carrots,Celery,Onion,Vegetable Broth,Spices", "1. Sauté vegetables. 2. Add lentils and broth. 3. Simmer until tender.", "Vegan Lentil Soup" },
                    { 3, 15, "Gluten-Free", "Chicken Breast,Olive Oil,Salt,Pepper,Lemon", "1. Season chicken. 2. Grill for 6-8 minutes per side. 3. Squeeze lemon over top.", "Simple Grilled Chicken" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Recipes");
        }
    }
}
