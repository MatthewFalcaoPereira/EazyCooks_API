using Microsoft.EntityFrameworkCore;
using RecipeShare.API.Interfaces;
using RecipeShare.API.Models;

namespace RecipeShare.API.Data;

public class RecipeRepository : IRecipeRepository
{
    private readonly RecipeDbContext _context;

    public RecipeRepository(RecipeDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Recipe>> GetAllAsync(string? dietaryTag = null)
    {
        var query = _context.Recipes.AsQueryable();

        if (!string.IsNullOrEmpty(dietaryTag))
        {
            query = query.Where(r => r.DietaryTags.Contains(dietaryTag));
        }

        return await query.ToListAsync();
    }

    public async Task<Recipe?> GetByIdAsync(int id)
    {
        return await _context.Recipes.FindAsync(id);
    }

    public async Task<Recipe> AddAsync(Recipe recipe)
    {
        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();
        return recipe;
    }

    public async Task<bool> UpdateAsync(Recipe recipe)
    {
        _context.Entry(recipe).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Recipes.Any(e => e.Id == recipe.Id))
            {
                return false;
            }
            else
            {
                throw;
            }
        }
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var recipe = await _context.Recipes.FindAsync(id);
        if (recipe == null)
        {
            return false;
        }

        _context.Recipes.Remove(recipe);
        await _context.SaveChangesAsync();
        return true;
    }
}