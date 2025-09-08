using Microsoft.AspNetCore.Mvc;
using RecipeApp.Dto;
using RecipeApp.Models;
using RecipeApp.Service;

namespace RecipeApp.Controllers
{
    [ApiController]
    [Route("/api/ingredients")]
    public class IngredientsController : Controller
    {
        private readonly IIngredientsService ingredientsService;

        public IngredientsController(IIngredientsService ingredientsService)
        {
            this.ingredientsService = ingredientsService;
        }

        [HttpPost]
        public Ingredient AddNewIngredient([FromBody] IngredientDto ingredientDto)
        {
            return ingredientsService.AddIngredient(ingredientDto);
        }

        [HttpPatch]
        public Ingredient UpdateIngredient([FromBody] Ingredient ingredient)
        {
            return ingredientsService.UpdateIngredient(ingredient);
        }

        [HttpGet("{recipeId:int}")]
        public List<Ingredient> GetIngredientByRecipeId([FromQuery] int recipeId)
        {
            return ingredientsService.GetRecipeIngredients(recipeId);   
        }
    }
}
