using AutoMapper;
using RecipeApp.Dto;
using RecipeApp.Models;
namespace RecipeApp.Mapper
{
    public class GeneralMapper : Profile
    {
        public GeneralMapper()
        {
            CreateMap<Ingredient, IngredientDto>().ReverseMap();
            CreateMap<Recipe, RecipeDto>().ReverseMap();
            CreateMap<Product, ProductDto>().ReverseMap();
        }
    }
}
