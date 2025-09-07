using Microsoft.AspNetCore.Mvc;
using RecipeApp.Dto;
using RecipeApp.Models;
using RecipeApp.Service;

namespace RecipeApp.Controllers
{
    [ApiController]
    [Route("/api/products")]
    public class ProductController : Controller
    {
        private readonly IProductService productService;

        public ProductController(IProductService productService)
        {
            this.productService = productService;
        }

        [HttpGet]
        public List<Product> GetAllProducts()
        {
            return productService.GetAllProducts();
        }

        [HttpPost]
        public Product AddNewProduct([FromBody] ProductDto product)
        {
            return productService.AddProduct(product);
        }

        [HttpPatch]
        public Product UpdateProduct([FromBody] Product product)
        {
            return productService.UpdateProduct(product);
        }

        [HttpGet("{productId:int}")]
        public Product GetProductById([FromQuery] int productId)
        {
            return productService.GetProduct(productId);
        }
    }
}
