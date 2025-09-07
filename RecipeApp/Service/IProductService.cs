using RecipeApp.Dto;
using RecipeApp.Models;

namespace RecipeApp.Service
{
    public interface IProductService
    {
        Product AddProduct(ProductDto product);
        Product UpdateProduct(Product product);
        Product GetProduct(int productId);
        void DeleteProduct(int productId);

        List<Product> GetAllProducts();
    }
}
