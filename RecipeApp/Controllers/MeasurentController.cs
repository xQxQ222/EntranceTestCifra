using Microsoft.AspNetCore.Mvc;
using RecipeApp.Models;
using RecipeApp.Service;

namespace RecipeApp.Controllers
{
    [ApiController]
    [Route("/api/measurent")]
    public class MeasurentController : Controller
    {
        private readonly IMeasurentService measurentService;

        public MeasurentController(IMeasurentService measurentService)
        {
            this.measurentService = measurentService;
        }

        [HttpGet]
        public List<MeasurentType> GetMeasurentTypes()
        {
            return measurentService.GetMeasurentTypes();
        }
    }
}
