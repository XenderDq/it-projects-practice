using System;

internal class Program
{
    private static void Main()
    {
        while (true)
        {
            Console.Write("\nВведите сумму покупки (или 'exit' для выхода): ");
            string? input = Console.ReadLine();

            if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Работа программы завершена.");
                break;
            }

            if (!decimal.TryParse(input, out decimal amount) || amount < 0)
            {
                Console.WriteLine("Ошибка: введите корректное неотрицательное число.");
                continue;
            }

            // Многоступенчатая скидка в зависимости от суммы
            decimal discountRate = amount switch
            {
                > 5000m => 0.15m, // 15% при покупке свыше 5000 руб.
                > 1500m => 0.10m, // 10% при покупке свыше 1500 руб.
                _ => 0m           // Без скидки
            };

            decimal discountAmount = amount * discountRate;
            decimal total = amount - discountAmount;

            Console.WriteLine($"Ваша скидка: {discountRate:P0} ({discountAmount:F2} руб.)");
            Console.WriteLine($"Готово! Итоговая сумма: {total:F2} руб.");
        }
    }
}