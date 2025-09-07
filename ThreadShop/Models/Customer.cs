using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreadShop.Models
{
    /// <summary>
    /// Покупатель
    /// </summary>
    public sealed class Customer
    {
        public int Id { get; private set; }
        public Dictionary<Product, int> ShopCart { get; private set; } // Корзина с продуктами. Ключ - продукт, значение - количество товара

        public Customer(int id, Dictionary<Product, int> shopCart)
        {
            Id = id;
            ShopCart = shopCart;
        }
    }
}
