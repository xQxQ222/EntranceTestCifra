using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreadShop.Models
{
    /// <summary>
    /// Продукт
    /// </summary>
    public sealed class Product
    {
        public string Name { get; set; } // Название продукта
        public float Price { get; set; } // Цена за штуку

        public Product(string name, float price)
        {
            Name = name;
            Price = price;
        }
    }
}
