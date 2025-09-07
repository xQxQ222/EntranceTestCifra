using AutoMapper;
using RecipeApp.Dto;
using RecipeApp.Models;

namespace RecipeApp.Service
{
    public class ProductService : IProductService
    {
        private readonly RecipeDbContext recipeDbContext;
        private readonly IMapper mapper;

        public ProductService(RecipeDbContext recipeDbContext, IMapper mapper)
        {
            this.recipeDbContext = recipeDbContext;
            this.mapper = mapper;
        }

        public Product AddProduct(ProductDto product)
        {
            var res = recipeDbContext.Products.Add(mapper.Map<Product>(product));
            recipeDbContext.SaveChanges();
            return res.Entity;
        }

        public void DeleteProduct(int productId)
        {
            var product = recipeDbContext.Products.Find(productId);
            if (product != null)
            {
                recipeDbContext.Products.Remove(product);
                recipeDbContext.SaveChanges();
            }
        }

        public List<Product> GetAllProducts()
        {
            return recipeDbContext.Products.ToList();
        }

        public Product GetProduct(int productId)
        {
            return recipeDbContext.Products.FirstOrDefault(x => x.Id == productId);
        }

        public Product UpdateProduct(Product product)
        {
            var updated = recipeDbContext.Products.Update(product);
            recipeDbContext.SaveChanges();
            return updated.Entity;
        }
    }
}
