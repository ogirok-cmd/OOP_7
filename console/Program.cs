using System;
using Logic;

namespace console
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            CustomLinkedList list = new CustomLinkedList();

            int n = ReadInt("Вкажіть кількість елементів списку (1-50): ", 1, 50);

            for (int i = 0; i < n; i++)
            {
                int val = ReadInt($"Елемент {i + 1}: ");
                list.Add(val);
            }

            Console.WriteLine("\nВаш список:");
            Show(list);

            try
            {
                Console.WriteLine("\n--- Операція 1: Пошук кратного ---");
                int div = ReadInt("Введіть дільник: ");
                int? res = list.FindFirstMultiple(div);
                Console.WriteLine(res.HasValue ? $"Перше кратне {div}: {res}" : "Не знайдено.");

                Console.WriteLine("\n--- Операція 2: Кількість додатних ---");
                Console.WriteLine($"Результат: {list.CountPositive()}");

                Console.WriteLine("\n--- Операція 3: Фільтрація ---");
                int limit = ReadInt("Елементи більші за: ");
                Show(list.GetGreater(limit));

                Console.WriteLine("\n--- Операція 4: Видалення більших за середнє ---");
                double sum = 0;
                foreach (int x in list) sum += x;
                double avg = list.Count > 0 ? sum / list.Count : 0;

                Console.WriteLine($"Середнє значення списку: {avg:F2}");

                list.RemoveGreaterAverage();
                Console.WriteLine("Список після видалення:");
                Show(list);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Console.WriteLine("\nРоботу завершено. Натисніть Enter...");
            Console.ReadLine();
        }

        static int ReadInt(string msg, int min = int.MinValue, int max = int.MaxValue)
        {
            int val;
            while (true)
            {
                Console.Write(msg);
                if (int.TryParse(Console.ReadLine(), out val) && val >= min && val <= max)
                    return val;
                Console.WriteLine($"Помилка! Введіть ціле число{(min != int.MinValue ? $" від {min} до {max}" : "")}.");
            }
        }

        static void Show(CustomLinkedList l)
        {
            if (l.Count == 0) { Console.WriteLine("[Порожньо]"); return; }
            foreach (var x in l) Console.Write(x + " ");
            Console.WriteLine();
        }
    }
}
