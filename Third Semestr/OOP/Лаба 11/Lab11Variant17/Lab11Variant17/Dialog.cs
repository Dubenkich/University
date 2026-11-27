using System;
using System.Collections;
using PersonLibrary;

internal static class Dialog
{
    public static void PrintMenu(string title, params string[] items)
    {
        Console.WriteLine();
        Console.WriteLine(title);
        foreach (string item in items)
            Console.WriteLine(item);
    }

    public static Person CreateRandomPerson(int type)
    {
        Person person = CreatePerson(type);
        person.RandomInit();
        return person;
    }

    public static Person ReadNewPerson()
    {
        int type = Input.ReadInt("Тип (1 - персона, 2 - служащий, 3 - рабочий, 4 - инженер): ", 1, 4) - 1;
        int way = Input.ReadInt("Заполнить (1 - случайно, 2 - с клавиатуры): ", 1, 2);
        if (way == 1)
            return CreateRandomPerson(type);

        Person person = CreatePerson(type);
        person.Init();
        return person;
    }

    public static void AskExperience(IEnumerable people)
    {
        int experience = Input.ReadInt("Стаж: ", 0, 52);
        PrintNames(Queries.GetNamesByExperience(people, experience));
    }

    public static void AskWorkshop(IEnumerable people)
    {
        int workshop = Input.ReadInt("Цех (1-5): ", 1, 5);
        PrintNames(Queries.GetWorkersByWorkshop(people, workshop));
    }

    public static void AskDepartment(IEnumerable people)
    {
        int number = Input.ReadInt("Отдел (1 - Проектный, 2 - Технический, 3 - Качества): ", 1, 3);
        string department = Engineer.Departments[number - 1];
        Console.WriteLine("Количество инженеров: " + Queries.CountEngineers(people, department));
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

    private static void PrintNames(string names)
    {
        if (names == "")
            Console.WriteLine("Никого нет.");
        else
            Console.WriteLine(names);
    }
}
