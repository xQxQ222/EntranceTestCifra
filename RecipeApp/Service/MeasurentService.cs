using RecipeApp.Models;

namespace RecipeApp.Service
{
    public class MeasurentService : IMeasurentService
    {
        private readonly RecipeDbContext context;

        public MeasurentService(RecipeDbContext context)
        {
            this.context = context;
        }
        public List<MeasurentType> GetMeasurentTypes()
        {
            return context.MeasurentTypes.ToList();
        }
    }
}
