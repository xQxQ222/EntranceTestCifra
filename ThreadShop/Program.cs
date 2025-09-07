using System.Collections.Concurrent;
using ThreadShop.Models;

namespace ThreadShop;

public class Program
{
    public static void Main(string[] args)
    {
        Worker worker = new Worker(50);//20 покупателей в день

        Task[] cashiers = new Task[3];
        for (int i = 0; i < cashiers.Length; i++)
        {
            int id = i + 1;
            cashiers[i] = Task.Run(() => worker.CashierWork(id));
        }

        Task.WaitAll(cashiers);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"КОНЕЦ РАБОЧЕГО ДНЯ! Общая выручка магазина {DateTime.Today.Date}: {worker.dailyRevenue} руб.");
        Console.ForegroundColor= ConsoleColor.White;
    }


    
}
