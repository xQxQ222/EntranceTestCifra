using AutoMapper;
using RecipeApp.Dto;
using RecipeApp.Models;

namespace RecipeApp.Service
{
    public class RecipeService : IRecipeService
    {
        private readonly RecipeDbContext recipeDbContext;
        private readonly IMapper mapper;

        public RecipeService(RecipeDbContext recipeDbContext, IMapper mapper)
        {
            this.recipeDbContext = recipeDbContext;
            this.mapper = mapper;
        }

        public Recipe AddNewRecipe(RecipeDto recipe)
        {
            var added = recipeDbContext.Recipes.Add(mapper.Map<Recipe>(recipe));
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
