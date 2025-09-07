using System;
using System.Collections.Generic;

namespace RecipeApp.Models;

public partial class MeasurentType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
}
