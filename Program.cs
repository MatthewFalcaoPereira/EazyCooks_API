using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using RecipeShare.API.Data;
using RecipeShare.API.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core
builder.Services.AddDbContext<RecipeDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), sql =>
    {
        sql.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null);
    }));

builder.Services.AddScoped<IRecipeRepository, RecipeRepository>();

var app = builder.Build();

// Ensure DB exists and is up to date (dev convenience)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RecipeDbContext>();
    db.Database.Migrate();
}

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(c =>
    {
        // Keep Swagger requests same-origin/scheme to avoid mixed-content
        c.PreSerializeFilters.Add((swagger, httpReq) =>
        {
            var url = $"{httpReq.Scheme}://{httpReq.Host.Value}";
            swagger.Servers = new List<OpenApiServer> { new OpenApiServer { Url = url } };
        });
    });
    app.UseSwaggerUI(); // /swagger
}

app.UseHttpsRedirection();

// Serve wwwroot/index.html
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();
app.Run();

// Enables WebApplicationFactory<Program> in tests
public partial class Program { }