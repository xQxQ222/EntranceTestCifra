using RecipeApp.Models;

namespace RecipeApp.Service
{
    public interface IRecipeService
    {
        Recipe AddNewRecipe(Recipe recipe);
        Recipe UpdateRecipe(Recipe recipe);
        void DeleteRecipe(int recipeId);

        List<Recipe> GetAllRecipes();

        Recipe GetRecipeById(int recipeId);
    }
}
