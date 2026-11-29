using System;

using System.Text;

internal class Program
{
    private static void Main()
    {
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
