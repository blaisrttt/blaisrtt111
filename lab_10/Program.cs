using System;

Console.Write("Введите фамилию: ");
string ln = Console.ReadLine()!;
Console.Write("Введите оклад: ");
double sal = double.Parse(Console.ReadLine()!);
Console.Write("Введите год рождения: ");
int by = int.Parse(Console.ReadLine()!);

Worker w = new Worker(ln, sal, by);
w.Print();

Console.Write("Введите должность: ");
string pos = Console.ReadLine()!;

FirmEmployee fe = new FirmEmployee(ln, sal, by, pos);
fe.Print();

fe.RaiseProgrammerSalary();
Console.WriteLine("После обработки данных (повышение оклада программисту на 20%):");
Console.WriteLine(fe.GetInfo());

class Worker
{
    private string lastName;
    public string LastName
    {
        get { return lastName; }
        set { lastName = value; }
    }
    private double salary;
    public double Salary
    {
        get { return salary; }
        set { salary = value; }
    }
    private int birthYear;
    public int BirthYear
    {
        get { return birthYear; }
        set { birthYear = value; }
    }

    public Worker(string _ln, double _sal, int _by)
    {
        LastName = _ln;
        Salary = _sal;
        BirthYear = _by;
    }

    private int GetAge()
    {
        return DateTime.Now.Year - birthYear;
    }

    private int DaysTo50()
    {
        DateTime d50 = new DateTime(birthYear, 1, 1).AddYears(50);
        return (d50 - DateTime.Now).Days;
    }

    public virtual string GetInfo()
    {
        return "Фамилия: " + lastName +
               "\nОклад: " + salary +
               "\nГод рождения: " + birthYear +
               "\nВозраст: " + GetAge() +
               "\nДней до 50 лет: " + DaysTo50();
    }

    public void Print()
    {
        Console.WriteLine(GetInfo());
        Console.WriteLine("---");
    }
}

class FirmEmployee : Worker
{
    private string position;
    public string Position
    {
        get { return position; }
        set { position = value; }
    }

    public FirmEmployee(string _ln, double _sal, int _by, string _pos) : base(_ln, _sal, _by)
    {
        Position = _pos;
    }

    public void RaiseProgrammerSalary()
    {
        if (position.Trim().ToLower() == "программист")
            Salary = Salary * 1.2;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + "\nДолжность: " + position;
    }
}

//средний 16варик