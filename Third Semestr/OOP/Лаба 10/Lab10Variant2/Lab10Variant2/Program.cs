using System;
using PersonLibrary;

internal class Program
{
    private static void Main()
    {
        Person[] people = CreatePeople(8);
        int choice;

        Console.WriteLine("Лаба 10. Вариант 2: служащий, персона, рабочий, инженер");

        do
        {
            PrintMenu("Главное меню",
                "1. Часть 1. Иерархия классов",
                "2. Часть 2. Запросы",
                "3. Часть 3. Интерфейсы",
                "4. Создать новый массив",
                "0. Выход");
            choice = Input.ReadInt("Выберите пункт: ", 0, 4);

            switch (choice)
            {
                case 1:
                    DoPart1(people);
                    break;
                case 2:
                    DoPart2(people);
                    break;
                case 3:
                    DoPart3(people);
                    break;
                case 4:
                    people = CreatePeople(8);
                    PrintVirtual(people);
                    break;
            }
        }
        while (choice != 0);
    }

    private static void DoPart1(Person[] people)
    {
        Console.WriteLine("\nКонструкторы");
        Worker emptyWorker = new Worker();
        Worker worker = new Worker("Иванов", 40, new Passport(123456, "Пермь"), 15, 2, 4);
        Worker copy = new Worker(worker);
        emptyWorker.Show();
        worker.Show();
        copy.Show();

        Console.WriteLine("\nEquals");
        Console.WriteLine("Объект и его копия: " + worker.Equals(copy));
        Console.WriteLine("Разные объекты: " + worker.Equals(emptyWorker));

        Console.WriteLine("\nОбычный метод ShowPlain через ссылку Person");
        foreach (Person person in people)
            person.ShowPlain();

        Console.WriteLine("\nВиртуальный метод Show через ссылку Person");
        PrintVirtual(people);
    }

    private static void DoPart2(Person[] people)
    {
        int choice;

        do
        {
            PrintMenu("Часть 2. Запросы",
                "1. Вывести массив",
                "2. Имена служащих со стажем не менее заданного",
                "3. Имена рабочих заданного цеха",
                "4. Количество инженеров в заданном отделе",
                "0. Назад");
            choice = Input.ReadInt("Выберите пункт: ", 0, 4);

            switch (choice)
            {
                case 1:
                    PrintVirtual(people);
                    break;
                case 2:
                    int experience = Input.ReadInt("Стаж: ", 0, 52);
                    PrintNames(Queries.GetNamesByExperience(people, experience));
                    break;
                case 3:
                    int workshop = Input.ReadInt("Цех (1-5): ", 1, 5);
                    PrintNames(Queries.GetWorkersByWorkshop(people, workshop));
                    break;
                case 4:
                    int number = Input.ReadInt("Отдел (1 - Проектный, 2 - Технический, 3 - Качества): ", 1, 3);
                    string department = Engineer.Departments[number - 1];
                    Console.WriteLine("Количество инженеров: " + Queries.CountEngineers(people, department));
                    break;
            }
        }
        while (choice != 0);
    }

    private static void DoPart3(Person[] people)
    {
        IInit[] items = { new Person(), new Employee(), new Worker(), new Engineer(), new Passport() };
        int choice;

        do
        {
            PrintMenu("Часть 3. Интерфейсы",
                "1. Сортировка по фамилии (IComparable)",
                "2. Сортировка по возрасту (IComparer)",
                "3. Бинарный поиск по возрасту",
                "4. Массив IInit: RandomInit",
                "5. Массив IInit: Init для элемента",
                "6. Клонирование и поверхностная копия",
                "0. Назад");
            choice = Input.ReadInt("Выберите пункт: ", 0, 6);

            switch (choice)
            {
                case 1:
                    Array.Sort(people);
                    PrintVirtual(people);
                    break;
                case 2:
                    Array.Sort(people, new SortByAge());
                    PrintVirtual(people);
                    break;
                case 3:
                    SearchByAge(people);
                    break;
                case 4:
                    RandomInitItems(items);
                    PrintItems(items);
                    break;
                case 5:
                    int index = Input.ReadInt($"Номер элемента (0-{items.Length - 1}): ", 0, items.Length - 1);
                    items[index].Init();
                    PrintItems(items);
                    break;
                case 6:
                    ShowCopies();
                    break;
            }
        }
        while (choice != 0);
    }

    private static Person[] CreatePeople(int count)
    {
        Person[] people = new Person[count];
        for (int i = 0; i < count; i++)
        {
            people[i] = CreatePerson(i % 4);
            people[i].RandomInit();
        }
        return people;
    }

    private static Person CreatePerson(int type)
    {
        switch (type)
        {
            case 0:
                return new Person();
            case 1:
                return new Employee();
            case 2:
                return new Worker();
            default:
                return new Engineer();
        }
    }

    private static void SearchByAge(Person[] people)
    {
        SortByAge comparer = new SortByAge();
        Array.Sort(people, comparer);
        PrintVirtual(people);

        Person target = new Person();
        target.Age = Input.ReadInt("Возраст (18-70): ", 18, 70);
        int index = Array.BinarySearch(people, target, comparer);

        if (index < 0)
        {
            Console.WriteLine("Элемент не найден.");
            return;
        }

        Console.Write($"Найден элемент [{index}]: ");
        people[index].Show();
    }

    private static void RandomInitItems(IInit[] items)
    {
        foreach (IInit item in items)
            item.RandomInit();
    }

    private static void ShowCopies()
    {
        Worker worker = new Worker("Иванов", 40, new Passport(123456, "Пермь"), 15, 2, 4);
        Worker shallow = (Worker)worker.ShallowCopy();
        Worker clone = (Worker)worker.Clone();

        worker.Passport.Number = 999999;

        Console.WriteLine("Номер паспорта изменён только у исходного объекта:");
        Console.WriteLine("Исходный: " + worker);
        Console.WriteLine("Поверхностная копия: " + shallow);
        Console.WriteLine("Клон: " + clone);
    }

    private static void PrintMenu(string title, params string[] items)
    {
        Console.WriteLine();
        Console.WriteLine(title);
        foreach (string item in items)
            Console.WriteLine(item);
    }

    private static void PrintVirtual(Person[] people)
    {
        foreach (Person person in people)
            person.Show();
    }

    private static void PrintItems(IInit[] items)
    {
        for (int i = 0; i < items.Length; i++)
            Console.WriteLine($"[{i}] {items[i].GetType().Name}: {items[i]}");
    }

    private static void PrintNames(string names)
    {
        if (names == "")
            Console.WriteLine("Никого нет.");
        else
            Console.WriteLine(names);
    }
}
