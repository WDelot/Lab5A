using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lab5_Async_Task
{
    // Виконав: Дубров Денис, студент групи ІПЗ-41/1
    // Варіант: 7
    // Завдання: Для кожного з generic-методів ЛР №4 визначити та застосувати асинхронну функцію,
    // яка повертає Task<T> (аналог Future<T> у Dart). Передбачити обробку помилок.

    public class ExhibitionDay<T>
    {
        public int Visitors { get; set; }
        public T Comment { get; set; }

        public ExhibitionDay(int visitors, T comment)
        {
            Visitors = visitors;
            Comment = comment;
        }

        public void ShowData()
        {
            Console.WriteLine($"Відвідувачів: {Visitors,4} | Коментар ({typeof(T).Name}): {Comment}");
        }
    }

    public class Exhibition
    {
        public string Name { get; set; }
        public string ArtistLastName { get; set; }
        private readonly List<object> _days = new List<object>();

        public Exhibition(string name, string artistLastName)
        {
            Name = name;
            ArtistLastName = artistLastName;
        }

        public void AddItem<U>(U item) where U : class => _days.Add(item);

        public U GetItem<U>(int index) where U : class => (U)_days[index];

        public List<ExhibitionDay<T>> GetDaysByCommentType<T>() => _days.OfType<ExhibitionDay<T>>().ToList();

        public void LogInfo<T>(T info) => Console.WriteLine($"[LOG {DateTime.Now:HH:mm:ss}] {info}");
    }

    internal class Program
    {
        // Аналог Future(() => ...)
        static Task AddItemAsync<U>(Exhibition ex, U item) where U : class
        {
            return Task.Run(() =>
            {
                if (item == null)
                    throw new ArgumentNullException(nameof(item), "Не можна додати null-елемент.");
                ex.AddItem(item);
            });
        }

        static async Task<U> GetItemAsync<U>(Exhibition ex, int index) where U : class
        {
            await Task.Delay(500); // імітація асинхронної затримки
            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index), "Індекс не може бути від'ємним.");
            return ex.GetItem<U>(index);
        }

        static Task<List<ExhibitionDay<T>>> GetDaysByTypeAsync<T>(Exhibition ex)
        {
            return Task.Run(() => ex.GetDaysByCommentType<T>());
        }

        static Task LogInfoAsync<T>(Exhibition ex, T info)
        {
            return Task.Run(() => ex.LogInfo(info));
        }

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Лабораторна робота №5 (Варіант 7) — Дубров Денис, група ІПЗ-41/1");
            Console.WriteLine("Асинхронні методи (Task<T>, async/await — аналог Future<T> у Dart)\n");

            Exhibition exhibition = new Exhibition("Барви Карпат", "Коваленко");

            await AddItemAsync(exhibition, new ExhibitionDay<string>(120, "Урочисте відкриття"));
            await AddItemAsync(exhibition, new ExhibitionDay<string>(85, "Дощовий день"));
            await AddItemAsync(exhibition, new ExhibitionDay<int>(210, 5));

            try
            {
                var first = await GetItemAsync<ExhibitionDay<string>>(exhibition, 0);
                await LogInfoAsync(exhibition, $"Отримано асинхронно: {first.Visitors} відвідувачів — {first.Comment}");

                var listStr = await GetDaysByTypeAsync<string>(exhibition);
                await LogInfoAsync(exhibition, $"Записів типу string: {listStr.Count}");

                // Демонстрація перехоплення помилки (аналог Future.error)
                await GetItemAsync<ExhibitionDay<string>>(exhibition, -1);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ПОМИЛКА ПЕРЕХОПЛЕНА]: {ex.Message}");
            }

            Console.WriteLine("\nЗавершення роботи асинхронної функції Main.");
        }
    }
}
