using RecipeApp.Models;

namespace RecipeApp.Service
{
    public class RecipeService : IRecipeService
    {
        private readonly RecipeDbContext recipeDbContext;

        public RecipeService(RecipeDbContext recipeDbContext)
        {
            this.recipeDbContext = recipeDbContext;
        }

        public Recipe AddNewRecipe(Recipe recipe)
        {
            var added = recipeDbContext.Recipes.Add(recipe);
            recipeDbContext.SaveChanges();
            return added.Entity;
        }

        public void DeleteRecipe(int recipeId)
        {
            var recipe = recipeDbContext.Recipes.Find(recipeId);
            if (recipe != null)
            {
                recipeDbContext.Recipes.Remove(recipe);
                recipeDbContext.SaveChanges();
            }
        }

        public List<Recipe> GetAllRecipes()
        {
            return recipeDbContext.Recipes.ToList();
        }

        public Recipe GetRecipeById(int recipeId)
        {
            return recipeDbContext.Recipes.FirstOrDefault(x => x.Id == recipeId);
        }

        public Recipe UpdateRecipe(Recipe recipe)
        {
            var updated = recipeDbContext.Recipes.Update(recipe);
            recipeDbContext.SaveChanges();
            return updated.Entity;
        }
    }
}
