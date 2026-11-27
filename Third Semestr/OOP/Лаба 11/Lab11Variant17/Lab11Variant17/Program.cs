using System;
using PersonLibrary;

internal class Program
{
    private static void Main()
    {
        int choice;

        Console.WriteLine("Лаба 11. Вариант 17");

        do
        {
            Dialog.PrintMenu("Главное меню",
                "1. Задание 1. ArrayList",
                "2. Задание 2. SortedDictionary",
                "3. Задание 3. Время поиска в коллекциях",
                "0. Выход");
            choice = Input.ReadInt("Выберите пункт: ", 0, 3);

            switch (choice)
            {
                case 1:
                    ArrayListMenu.Run();
                    break;
                case 2:
                    SortedDictionaryMenu.Run();
                    break;
                case 3:
                    TestMenu.Run();
                    break;
            }
        }
        while (choice != 0);
    }
}
