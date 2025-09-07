using RecipeApp.Models;

namespace RecipeApp.Service
{
    public class IngredientsService : IIngredientsService
    {
        private readonly RecipeDbContext recipeDbContext;

        public IngredientsService(RecipeDbContext recipeDbContext)
        {
            this.recipeDbContext = recipeDbContext;
        }
        public Ingredient AddIngredient(Ingredient ingredient)
        {
            var added = recipeDbContext.Ingredients.Add(ingredient);
            recipeDbContext.SaveChanges();
            return added.Entity;
        }

        public void DeleteIngredient(int ingredientId)
        {
            var ingredient = recipeDbContext.Ingredients.Find(ingredientId);

            if (ingredient != null)
            {
                recipeDbContext.Ingredients.Remove(ingredient);
                recipeDbContext.SaveChanges();
            }
        }

        public List<Ingredient> GetRecipeIngredients(int recipeId)
        {
            return recipeDbContext.Ingredients.Where(x=>x.RecipeId == recipeId).ToList();
        }

        public Ingredient UpdateIngredient(Ingredient ingredient)
        {
            var updated = recipeDbContext.Ingredients.Update(ingredient);
            recipeDbContext.SaveChanges();
            return updated.Entity;
        }
    }
}
