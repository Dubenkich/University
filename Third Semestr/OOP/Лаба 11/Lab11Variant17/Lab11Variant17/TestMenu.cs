using System;
using PersonLibrary;

internal static class TestMenu
{
    private static string[] searchNames =
    {
        "LinkedList<Employee>.Contains",
        "LinkedList<string>.Contains",
        "SortedDictionary<Person, Employee>.ContainsKey",
        "SortedDictionary<string, Employee>.ContainsKey",
        "SortedDictionary<Person, Employee>.ContainsValue"
    };

    public static void Run()
    {
        TestCollections collections = new TestCollections(1000);
        int choice;

        do
        {
            Dialog.PrintMenu($"Задание 3. Элементов в каждой коллекции: {collections.Count}",
                "1. Измерить время поиска",
                "2. Добавить элемент",
                "3. Удалить последний элемент",
                "0. Назад");
            choice = Input.ReadInt("Выберите пункт: ", 0, 3);

            switch (choice)
            {
                case 1:
                    PrintTimes(collections);
                    break;
                case 2:
                    collections.Add(collections.CreateEmployee());
                    Console.WriteLine("Элемент добавлен.");
                    break;
                case 3:
                    RemoveLast(collections);
                    break;
            }
        }
        while (choice != 0);
    }

    private static void RemoveLast(TestCollections collections)
    {
        if (collections.Count == 0)
        {
            Console.WriteLine("Ошибка: коллекции пустые.");
            return;
        }

        collections.Remove(collections.GetLast());
        Console.WriteLine("Элемент удалён.");
    }

    // прогрев, эти замеры не считаем
    private static void RunFirstPass(TestCollections collections, Employee[] elements)
    {
        for (int kind = 0; kind < searchNames.Length; kind++)
        {
            foreach (Employee element in elements)
            {
                bool isFound;
                collections.Measure(kind, element, out isFound);
            }
        }
    }

    private static void PrintTimes(TestCollections collections)
    {
        if (collections.Count == 0)
        {
            Console.WriteLine("Ошибка: коллекции пустые.");
            return;
        }

        Employee[] elements =
        {
            collections.GetFirst(),
            collections.GetMiddle(),
            collections.GetLast(),
            collections.GetMissing()
        };

        RunFirstPass(collections, elements);

        Console.WriteLine($"Время {TestCollections.Repeats} поисков в тиках, лучшее из {TestCollections.Attempts} замеров");
        Console.WriteLine("да/нет - найден ли элемент");
        Console.WriteLine("Коллекция".PadRight(50) + "Первый".PadRight(13) + "Средний".PadRight(13)
            + "Последний".PadRight(13) + "Нет в коллекции");

        for (int kind = 0; kind < searchNames.Length; kind++)
        {
            string row = searchNames[kind].PadRight(50);
            foreach (Employee element in elements)
            {
                bool isFound;
                long ticks = collections.Measure(kind, element, out isFound);
                row += (ticks + (isFound ? " да" : " нет")).PadRight(13);
            }
            Console.WriteLine(row);
        }
    }
}
