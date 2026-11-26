using System;
using Laba5_cs.Builders;
using Laba5_cs.Models;

namespace Laba5_cs
{
    internal class Program
    {
        static void Main()
        {
            IGiftBuilder builder = new NewYearGiftBuilder();

            var gift = builder
                .SetBoxName("Сладкий сундучок 2026")
                .AddSweet(new ChocolateCandy("Алёнка", 15, 8.5, "Молочный"))
                .AddSweet(new CaramelCandy("Барбарис", 8, 6.2, "Фруктовая"))
                .AddSweet(new Marshmallow("Шармэль", 35, 22.0, true))
                .AddSweet(new ChocolateCandy("Вдохновение", 12, 5.1, "Темный"))
                .Build();

            Console.WriteLine($"=== Подарок: {gift.BoxName} ===");
            Console.WriteLine($"Общий вес: {gift.GetTotalWeight()} г\n");

            Console.WriteLine("--- Состав (после сортировки по содержанию сахара): ---");
            gift.SortBySugar();
            foreach (var sweet in gift)
            {
                Console.WriteLine(sweet);
            }

            double minSugar = 6.0, maxSugar = 10.0;
            Console.WriteLine($"\n--- Конфеты с содержанием сахара от {minSugar}г до {maxSugar}г: ---");
            foreach (var sweet in gift.FindBySugarRange(minSugar, maxSugar))
            {
                Console.WriteLine(sweet);
            }
        }
    }
}
