using System.Collections.Generic;
using System.Diagnostics;
using PersonLibrary;

public class TestCollections
{
    public const int Repeats = 1000;
    public const int Attempts = 10;

    private LinkedList<Employee> employees = new LinkedList<Employee>();
    private LinkedList<string> lines = new LinkedList<string>();
    private SortedDictionary<Person, Employee> personKeys = new SortedDictionary<Person, Employee>();
    private SortedDictionary<string, Employee> textKeys = new SortedDictionary<string, Employee>();
    private int nextNumber = 1;

    public int Count => employees.Count;

    public TestCollections(int size)
    {
        for (int i = 0; i < size; i++)
            Add(CreateEmployee());
    }

    public Employee CreateEmployee()
    {
        Employee employee = new Employee();
        employee.RandomInit();
        employee.Name = "Служащий" + nextNumber.ToString("D4");
        nextNumber++;
        return employee;
    }

    public void Add(Employee employee)
    {
        employees.AddLast(employee);
        lines.AddLast(employee.ToString());
        personKeys.Add(employee.BasePerson, employee);
        textKeys.Add(employee.ToString(), employee);
    }

    public bool Remove(Employee employee)
    {
        if (!employees.Remove(employee))
            return false;
        lines.Remove(employee.ToString());
        personKeys.Remove(employee.BasePerson);
        textKeys.Remove(employee.ToString());
        return true;
    }

    public Employee GetFirst()
    {
        return new Employee(employees.First.Value);
    }

    public Employee GetMiddle()
    {
        LinkedListNode<Employee> node = employees.First;
        for (int i = 0; i < employees.Count / 2; i++)
            node = node.Next;
        return new Employee(node.Value);
    }

    public Employee GetLast()
    {
        return new Employee(employees.Last.Value);
    }

    public Employee GetMissing()
    {
        Employee employee = new Employee();
        employee.RandomInit();
        employee.Name = "Служащий9999";
        return employee;
    }

    public long Measure(int kind, Employee element, out bool isFound)
    {
        Person key = element.BasePerson;
        string text = element.ToString();
        long bestTicks = long.MaxValue;
        isFound = false;

        for (int attempt = 0; attempt < Attempts; attempt++)
        {
            Stopwatch watch = Stopwatch.StartNew();
            for (int i = 0; i < Repeats; i++)
                isFound = Search(kind, element, key, text);
            watch.Stop();

            if (watch.ElapsedTicks < bestTicks)
                bestTicks = watch.ElapsedTicks;
        }

        return bestTicks;
    }

    private bool Search(int kind, Employee element, Person key, string text)
    {
        switch (kind)
        {
            case 0:
                return employees.Contains(element);
            case 1:
                return lines.Contains(text);
            case 2:
                return personKeys.ContainsKey(key);
            case 3:
                return textKeys.ContainsKey(text);
            default:
                return personKeys.ContainsValue(element);
        }
    }
}
