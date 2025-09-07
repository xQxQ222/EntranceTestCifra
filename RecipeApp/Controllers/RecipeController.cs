using Microsoft.AspNetCore.Mvc;
using RecipeApp.Dto;
using RecipeApp.Models;
using RecipeApp.Service;
using System.Security.Cryptography.X509Certificates;

namespace RecipeApp.Controllers
{
    [ApiController]
    [Route("/api/recipes")]
    public class RecipeController : Controller
    {
        private readonly IRecipeService recipeService;
        public RecipeController(IRecipeService recipeService)
        {
            this.recipeService = recipeService;
        }

        [HttpPost]
        public Recipe AddNewRecipe(RecipeDto recipe)
        {
            return recipeService.AddNewRecipe(recipe);
        }

        [HttpPatch]
        public Recipe UpdateRecipe(Recipe recipe)
        {
            return recipeService.UpdateRecipe(recipe);
        }
    }
}
