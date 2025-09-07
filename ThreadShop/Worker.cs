using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThreadShop.Models;

namespace ThreadShop
{
    public class Worker
    {
        private readonly Random rnd;
        private readonly BlockingCollection<Customer> customers;
        public float dailyRevenue { get; private set; }

        private static List<Product> catalog = new List<Product>
        {
            new Product("Банан", 25.5f),
            new Product("Яблоко", 30),
            new Product("Манго", 120),
            new Product("Апельсин", 45),
            new Product("Молоко", 84.39f),
            new Product("Хлеб", 49.5f),
            new Product("Сыр", 329.49f),
            new Product("Колбаса", 429f)
        };
        public Worker(int customersQuantity)
        {
            rnd = new Random();
            this.customers = new BlockingCollection<Customer>(customersQuantity);

            for (int i = 1; i <= customersQuantity; i++)
            {
                customers.Add(new Customer(i, GenerateShoppingCart()));
            }
            customers.CompleteAdding();
        }

        public void CashierWork(int cashierId)
        {
            foreach (var customer in customers.GetConsumingEnumerable())
            {
                Console.WriteLine($"Кассир {cashierId} начал обслуживать покупателя {customer.Id}\n");

                float total = 0;


                foreach (var kv in customer.ShopCart)
                {
                    var product = kv.Key;
                    int quantity = kv.Value;
                    int scannedCount = 0;
                    for (int q = 1; q <= quantity; q++)
                    {
                        Thread.Sleep(500); // Имитация сканирования
                        total += product.Price;
                        scannedCount++;
                        Console.WriteLine($"Кассир {cashierId} работает: {product.Name}, цена {product.Price} руб. (товар {scannedCount}/{quantity}). Промежуточная сумма: {total} руб.\n");
                    }
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Кассир {cashierId} отпикал весь {product.Name} для покупателя №{customer.Id}\n");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Кассир {cashierId} завершил обслуживание покупателя {customer.Id}, итоговая сумма: {total} руб.\n");
                Console.ForegroundColor = ConsoleColor.White;
                dailyRevenue += total;
            }
        }

        private Dictionary<Product, int> GenerateShoppingCart()
        {
            var cart = new Dictionary<Product, int>();
            int count = rnd.Next(1, 5); // Количество продуктов в корзине покупателя

            for (int i = 0; i < count; i++)
            {
                var product = catalog[rnd.Next(catalog.Count)];
                int quantity = rnd.Next(1, 11); // Сколько единиц продукта будет в корзине
                if (cart.ContainsKey(product))
                    cart[product] += quantity;
                else
                    cart[product] = quantity;
            }

            return cart;
        }
    }
}
