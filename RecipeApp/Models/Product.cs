using System;
using System.Collections.Generic;

namespace RecipeApp.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public double Calories { get; set; }

    public double Protein { get; set; }

    public double Fat { get; set; }

    public double Carbs { get; set; }

    public virtual ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
}
