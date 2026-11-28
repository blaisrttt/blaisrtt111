
class Worker
{
    private string lastName;
    private double salary;
    private int birthYear;
    public string LastName
    {
        get { return lastName; }
        set { lastName = value; }
    }
    public double Salary
    {
        get { return salary; }
        set { salary = value; }
    }
    public int BirthYear
    {
        get { return birthYear; }
        set { birthYear = value; }
    }
    public Worker(string _lastName, double _salary, int _birthYear)
    {
        this.LastName = _lastName;
        this.Salary = _salary;
        this.BirthYear = _birthYear;
    }
    public Worker()
    {
        lastName = "Юлдашходжаев";
        salary = 50000;
        birthYear = 1990;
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
    public void Print()
    {
        Console.WriteLine("Фамилия: " + LastName);
        Console.WriteLine("Оклад: " + Salary);
        Console.WriteLine("Год рождения: " + BirthYear);
        Console.WriteLine("Возраст: " + GetAge());
        Console.WriteLine("Дней до 50 лет: " + DaysTo50());
        Console.WriteLine("---");
    }
}
class Program
{
    static void Main()
    {
        Worker w = new Worker("Зиновьев", 75000, 1980);
        w.Print();
        Worker wDef = new Worker();
        wDef.Print();
        wDef.LastName = "Шальков";
        wDef.Salary = 60000;
        wDef.BirthYear = 1976;
        wDef.Print();
    }
}
//средний 16 варик