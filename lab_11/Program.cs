Console.Write("Введите название партии: ");
string name = Console.ReadLine()!;
Console.Write("Введите численность (тыс. членов): ");
double mem = double.Parse(Console.ReadLine()!);
Console.Write("Введите процент голосов на последних выборах: ");
double pct = double.Parse(Console.ReadLine()!);

Party party = new Party(name, mem, pct);
Console.WriteLine(party);

Console.Write("Введите название партии: ");
name = Console.ReadLine()!;
Console.Write("Введите численность (тыс. членов): ");
mem = double.Parse(Console.ReadLine()!);
Console.Write("Введите процент голосов на последних выборах: ");
pct = double.Parse(Console.ReadLine()!);
Console.Write("Введите численность партии в прошлом году (тыс. членов): ");
double lastMem = double.Parse(Console.ReadLine()!);

PartyHistory partyHistory = new PartyHistory(name, mem, pct, lastMem);
Console.WriteLine(partyHistory);

class Party
{
    public string? Name { get; set; }
    private double membership;
    public double Membership
    {
        get { return membership; }
        set
        {
            if (value >= 0) membership = value;
        }
    }
    private double percentVotes;
    public double PercentVotes
    {
        get { return percentVotes; }
        set
        {
            if (value >= 0 && value <= 100) percentVotes = value;
        }
    }

    public Party(string _name, double _membership, double _percentVotes)
    {
        Name = _name;
        Membership = _membership;
        PercentVotes = _percentVotes;
    }

    protected virtual double Q()
    {
        return 0.3 * Membership + 0.7 * PercentVotes;
    }

    public override string? ToString()
    {
        return $"Партия: {Name}, численность: {Membership} тыс. членов, " +
               $"процент голосов: {PercentVotes}%, Q = {Q():F2}";
    }
}

class PartyHistory : Party
{
    private double lastYearMembership;
    public double LastYearMembership
    {
        get { return lastYearMembership; }
        set
        {
            if (value >= 0) lastYearMembership = value;
        }
    }

    public PartyHistory(string _name, double _membership, double _percentVotes, double _lastYearMembership) :
        base(_name, _membership, _percentVotes)
    {
        LastYearMembership = _lastYearMembership;
    }

    protected override double Q()
    {
        if (Membership > LastYearMembership)
            return 1.2 * base.Q();
        else
            return 0.8 * base.Q();
    }

    public override string? ToString()
    {
        return $"Партия: {Name}, численность: {Membership} тыс. членов, " +
               $"процент голосов: {PercentVotes}%, численность в прошлом году: {LastYearMembership} тыс., " +
               $"Qp = {Q():F2}";
    }
}
//varik 16 baza
