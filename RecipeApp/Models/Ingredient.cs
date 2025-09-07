using System;
using System.Collections.Generic;

namespace RecipeApp.Models;

public partial class Ingredient
{
    public int Id { get; set; }

    public int RecipeId { get; set; }

    public int ProductId { get; set; }

    public int MeasurentTypeId { get; set; }

    public float ProductQuantity { get; set; }

    public virtual MeasurentType MeasurentType { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual Recipe Recipe { get; set; } = null!;
}
