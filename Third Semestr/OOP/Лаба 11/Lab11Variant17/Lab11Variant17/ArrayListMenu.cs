using System;
using System.Collections;
using PersonLibrary;

internal static class ArrayListMenu
{
    public static void Run()
    {
        ArrayList people = new ArrayList();
        for (int i = 0; i < 8; i++)
            people.Add(Dialog.CreateRandomPerson(i % 4));

        int choice;
        do
        {
            Dialog.PrintMenu("Задание 1. ArrayList",
                "1. Вывести коллекцию",
                "2. Добавить элемент",
                "3. Удалить элемент по номеру",
                "4. Запрос: имена служащих со стажем не менее заданного",
                "5. Запрос: имена рабочих заданного цеха",
                "6. Запрос: количество инженеров в отделе",
                "7. Клонировать коллекцию",
                "8. Сортировать по фамилии",
                "9. Найти элемент по фамилии",
                "0. Назад");
            choice = Input.ReadInt("Выберите пункт: ", 0, 9);

            switch (choice)
            {
                case 1:
                    Print(people);
                    break;
                case 2:
                    people.Add(Dialog.ReadNewPerson());
                    Print(people);
                    break;
                case 3:
                    Remove(people);
                    break;
                case 4:
                    Dialog.AskExperience(people);
                    break;
                case 5:
                    Dialog.AskWorkshop(people);
                    break;
                case 6:
                    Dialog.AskDepartment(people);
                    break;
                case 7:
                    ShowClone(people);
                    break;
                case 8:
                    people.Sort();
                    Print(people);
                    break;
                case 9:
                    Search(people);
                    break;
            }
        }
        while (choice != 0);
    }

    private static void Print(ArrayList people)
    {
        if (people.Count == 0)
        {
            Console.WriteLine("Коллекция пустая.");
            return;
        }

        int index = 0;
        foreach (Person person in people)
        {
            Console.Write($"[{index}] ");
            person.Show();
            index++;
        }
    }

    private static void Remove(ArrayList people)
    {
        if (people.Count == 0)
        {
            Console.WriteLine("Ошибка: коллекция пустая.");
            return;
        }

        int index = Input.ReadInt($"Номер (0-{people.Count - 1}): ", 0, people.Count - 1);
        people.RemoveAt(index);
        Print(people);
    }

    private static void ShowClone(ArrayList people)
    {
        ArrayList copy = (ArrayList)people.Clone();
        Console.WriteLine("Элементов в клоне: " + copy.Count);
        if (copy.Count == 0)
            return;

        Console.WriteLine("Первый элемент общий: " + ReferenceEquals(copy[0], people[0]));
        copy.RemoveAt(0);
        Console.WriteLine($"После удаления из клона: в клоне {copy.Count}, в исходной {people.Count}");
    }

    private static void Search(ArrayList people)
    {
        Person target = new Person();
        target.Name = Input.ReadText("Фамилия: ");
        people.Sort();
        int index = people.BinarySearch(target);

        if (index < 0)
        {
            Console.WriteLine("Элемент не найден.");
            return;
        }

        Console.Write($"Найден элемент [{index}]: ");
        ((Person)people[index]).Show();
    }
}
