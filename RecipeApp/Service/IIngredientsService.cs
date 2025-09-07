using RecipeApp.Dto;
using RecipeApp.Models;

namespace RecipeApp.Service
{
    public interface IIngredientsService
    {
        Ingredient AddIngredient(IngredientDto ingredient);

        Ingredient UpdateIngredient(Ingredient ingredient);

        void DeleteIngredient(int ingredientId);

        List<Ingredient> GetRecipeIngredients(int recipeId);
    }
}
