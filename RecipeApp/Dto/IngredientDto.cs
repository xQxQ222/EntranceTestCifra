namespace RecipeApp.Dto
{
    public class IngredientDto
    {
        public int RecipeId { get; set; }

        public int ProductId { get; set; }

        public int MeasurentTypeId { get; set; }

        public float ProductQuantity { get; set; }

        public IngredientDto(int recipeId, int productId, int measurentTypeId, float productQuantity)
        {
            RecipeId = recipeId;
            ProductId = productId;
            MeasurentTypeId = measurentTypeId;
            ProductQuantity = productQuantity;
        }
    }
}
