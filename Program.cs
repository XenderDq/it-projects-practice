using System;

using System.Text;

internal class Program
{
    private static void Main()
    {
<<<<<<< HEAD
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
=======
        Console.OutputEncoding = Encoding.UTF8;
        Console.CursorVisible = false;

        var store = new StoreTerminal();
        store.Run();
    }
}

public record Product(int Id, string Name, decimal Price);

public class StoreTerminal
{
    private readonly List<Product> _catalog =
    [
        new(1, "Ноутбук ProBook", 65000m),
        new(2, "Беспроводная мышь", 2400m),
        new(3, "Механическая клавиатура", 7800m),
        new(4, "Монитор 27\" IPS", 24500m),
        new(5, "USB-C Хаб", 1900m)
    ];

    private readonly List<Product> _cart = [];
    private int _selectedIndex;

    public void Run()
    {
        while (true)
        {
            DrawInterface();
            var key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    _selectedIndex = (_selectedIndex - 1 + _catalog.Count) % _catalog.Count;
                    break;
                case ConsoleKey.DownArrow:
                    _selectedIndex = (_selectedIndex + 1) % _catalog.Count;
                    break;
                case ConsoleKey.Enter:
                    _cart.Add(_catalog[_selectedIndex]);
                    break;
                case ConsoleKey.Backspace when _cart.Count > 0:
                    _cart.RemoveAt(_cart.Count - 1);
                    break;
                case ConsoleKey.P when _cart.Count > 0:
                    Checkout();
                    return;
                case ConsoleKey.Escape:
                    return;
            }
        }
    }

    private void DrawInterface()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔════════════════════════════════════════════════════╗");
        Console.WriteLine("║          ИНТЕРАКТИВНЫЙ КАССОВЫЙ ТЕРМИНАЛ           ║");
        Console.WriteLine("╚════════════════════════════════════════════════════╝");
        Console.ResetColor();

        Console.WriteLine("\nКаталог (↑/↓ — выбор, Enter — в корзину, Backspace — отмена):\n");

        for (int i = 0; i < _catalog.Count; i++)
        {
            var item = _catalog[i];
            if (i == _selectedIndex)
            {
                Console.BackgroundColor = ConsoleColor.DarkCyan;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($" > {item.Name,-30} | {item.Price,10:N2} руб. ");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"   {item.Name,-30} | {item.Price,10:N2} руб. ");
            }
        }

        decimal subtotal = _cart.Sum(p => p.Price);
        decimal discount = subtotal > 10000m ? subtotal * 0.12m : 0m;

        Console.WriteLine("\n──────────────────────────────────────────────────────");
        Console.WriteLine($"В корзине товаров: {_cart.Count} шт.");
        Console.WriteLine($"Сумма:             {subtotal:N2} руб.");
        Console.WriteLine($"Скидка (12%):     -{discount:N2} руб.");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"К ОПЛАТЕ:          {subtotal - discount:N2} руб.");
        Console.ResetColor();
        Console.WriteLine("──────────────────────────────────────────────────────");
        Console.WriteLine("[P] Оплатить и закрыть чек   |   [Esc] Выход");
    }

    private void Checkout()
    {
        Console.Clear();
        decimal subtotal = _cart.Sum(p => p.Price);
        decimal discount = subtotal > 10000m ? subtotal * 0.12m : 0m;
        decimal total = subtotal - discount;

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=== ФИНАЛЬНЫЙ ЧЕК ===");
        Console.ResetColor();

        foreach (var group in _cart.GroupBy(p => p.Name))
        {
            Console.WriteLine($"{group.Key,-28} x{group.Count()} = {group.Sum(x => x.Price),10:N2} руб.");
        }

        Console.WriteLine("---------------------------------------------");
        Console.WriteLine($"Итого со скидкой: {total:N2} руб.");
        Console.WriteLine("Спасибо за покупку!");
        Console.CursorVisible = true;
    }
}
>>>>>>> command-demo
