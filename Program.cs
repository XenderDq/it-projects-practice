using System;

internal class Program
{
    private static void Main()
    {
        // Словарь рабочих промокодов и их скидок
        var promoCodes = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            { "SALE5", 0.05m },
            { "VIP20", 0.20m }
        };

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
                PrintColored("Ошибка: введите корректное неотрицательное число.", ConsoleColor.Red);
                continue;
            }



            // 1. Базовая скидка от суммы
            decimal baseDiscount = amount switch
            {
                > 5000m => 0.15m,
                > 1500m => 0.10m,
                _ => 0m
            };

            // 2. Проверка промокода
            Console.Write("Введите промокод (или нажмите Enter, чтобы пропустить): ");
            string? promoInput = Console.ReadLine()?.Trim();
            decimal promoDiscount = 0m;

            if (!string.IsNullOrEmpty(promoInput))
            {
                if (promoCodes.TryGetValue(promoInput, out decimal foundDiscount))
                {
                    promoDiscount = foundDiscount;
                    PrintColored($"Промокод принят! Дополнительная скидка: {promoDiscount:P0}", ConsoleColor.Green);
                }
                else
                {
                    PrintColored("Промокод не найден или недействителен.", ConsoleColor.Yellow);
                }
            }

            // Итоговый расчёт (ограничим максимальную скидку до 50%)
            decimal totalDiscountRate = Math.Min(baseDiscount + promoDiscount, 0.50m);
            decimal discountAmount = amount * totalDiscountRate;
            decimal total = amount - discountAmount;

            Console.WriteLine("-----------------------------------------");
            Console.WriteLine($"Сумма без скидки: {amount:F2} руб.");
            Console.WriteLine($"Общая скидка:     {totalDiscountRate:P0} (-{discountAmount:F2} руб.)");
            PrintColored($"Итого к оплате:   {total:F2} руб.", ConsoleColor.Cyan);
            Console.WriteLine("-----------------------------------------");

            // 3. Расчёт сдачи
            Console.Write("Внесённая сумма наличными (Enter — оплата картой без сдачи): ");
            string? cashInput = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(cashInput))
            {
                if (decimal.TryParse(cashInput, out decimal cash) && cash >= total)
                {
                    Console.WriteLine($"Сдача: {cash - total:F2} руб.");
                }
                else
                {
                    PrintColored("Недостаточно средств или неверный формат суммы!", ConsoleColor.Red);
                }
            }
        }
    }