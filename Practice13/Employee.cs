namespace Practice13;

public class Employee
{
    public string Name { get; set; }
    public string Position { get; set; }
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }

    public Employee(string name, string position, decimal salary, DateTime hireDate)
    {
        Name = name;
        Position = position;
        Salary = salary;
        HireDate = hireDate;
    }

    public virtual void Work()
    {
        Console.WriteLine($"{Name} работает на должности {Position}.");
    }
}

public class Manager : Employee
{
    public int TeamSize { get; set; }

    public Manager(string name, decimal salary, DateTime hireDate, int teamSize)
        : base(name, "Manager", salary, hireDate)
    {
        TeamSize = teamSize;
    }

    public void HoldMeeting()
    {
        Console.WriteLine($"{Name} проводит собрание. Размер команды: {TeamSize}.");
    }
}

public class Developer : Employee
{
    public string ProgrammingLanguage { get; set; }

    public Developer(string name, decimal salary, DateTime hireDate, string language)
        : base(name, "Developer", salary, hireDate)
    {
        ProgrammingLanguage = language;
    }

    public void WriteCode()
    {
        Console.WriteLine($"{Name} пишет код на {ProgrammingLanguage}.");
    }
}

public class Director : Employee
{
    public string Department { get; set; }

    public Director(string name, decimal salary, DateTime hireDate, string department)
        : base(name, "Director", salary, hireDate)
    {
        Department = department;
    }

    public void ApproveBudget()
    {
        Console.WriteLine($"{Name} утверждает бюджет отдела {Department}.");
    }
}
