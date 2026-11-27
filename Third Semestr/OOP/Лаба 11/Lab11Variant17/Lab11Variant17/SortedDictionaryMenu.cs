using System;
using System.Collections.Generic;
using PersonLibrary;

internal static class SortedDictionaryMenu
{
    public static void Run()
    {
        SortedDictionary<int, Person> people = new SortedDictionary<int, Person>();
        for (int i = 0; i < 8; i++)
            AddRandom(people, i % 4);

        int choice;
        do
        {
            Dialog.PrintMenu("Задание 2. SortedDictionary (ключ - номер паспорта)",
                "1. Вывести коллекцию",
                "2. Добавить элемент",
                "3. Удалить элемент по ключу",
                "4. Запрос: имена служащих со стажем не менее заданного",
                "5. Запрос: имена рабочих заданного цеха",
                "6. Запрос: количество инженеров в отделе",
                "7. Клонировать коллекцию",
                "8. Найти элемент по ключу",
                "0. Назад");
            choice = Input.ReadInt("Выберите пункт: ", 0, 8);

            switch (choice)
            {
                case 1:
                    Print(people);
                    break;
                case 2:
                    Add(people);
                    break;
                case 3:
                    Remove(people);
                    break;
                case 4:
                    Dialog.AskExperience(people.Values);
                    break;
                case 5:
                    Dialog.AskWorkshop(people.Values);
                    break;
                case 6:
                    Dialog.AskDepartment(people.Values);
                    break;
                case 7:
                    ShowClone(people);
                    break;
                case 8:
                    Search(people);
                    break;
            }
        }
        while (choice != 0);
    }

    private static void AddRandom(SortedDictionary<int, Person> people, int type)
    {
        Person person = Dialog.CreateRandomPerson(type);
        while (people.ContainsKey(person.Passport.Number))
            person.RandomInit();
        people.Add(person.Passport.Number, person);
    }

    private static void Add(SortedDictionary<int, Person> people)
    {
        Person person = Dialog.ReadNewPerson();
        if (people.ContainsKey(person.Passport.Number))
        {
            Console.WriteLine("Ошибка: такой ключ уже есть.");
            return;
        }

        people.Add(person.Passport.Number, person);
        Print(people);
    }

    private static void Remove(SortedDictionary<int, Person> people)
    {
        int key = ReadKey();
        if (people.Remove(key))
            Print(people);
        else
            Console.WriteLine("Элемент не найден.");
    }

    private static void Search(SortedDictionary<int, Person> people)
    {
        Person person;
        if (people.TryGetValue(ReadKey(), out person))
            person.Show();
        else
            Console.WriteLine("Элемент не найден.");
    }

    private static void ShowClone(SortedDictionary<int, Person> people)
    {
        SortedDictionary<int, Person> copy = new SortedDictionary<int, Person>();
        foreach (KeyValuePair<int, Person> pair in people)
            copy.Add(pair.Key, (Person)pair.Value.Clone());

        Console.WriteLine("Элементов в клоне: " + copy.Count);
        foreach (int key in people.Keys)
        {
            copy[key].Name = "Изменён";
            Console.WriteLine("Первый элемент клона: " + copy[key].Name);
            Console.WriteLine("Первый элемент исходной: " + people[key].Name);
            break;
        }
    }

    private static void Print(SortedDictionary<int, Person> people)
    {
        if (people.Count == 0)
        {
            Console.WriteLine("Коллекция пустая.");
            return;
        }

        foreach (KeyValuePair<int, Person> pair in people)
        {
            Console.Write($"[{pair.Key}] ");
            pair.Value.Show();
        }
    }

    private static int ReadKey()
    {
        return Input.ReadInt("Номер паспорта (100000-999999): ", 100000, 999999);
    }
}
