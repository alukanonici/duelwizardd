Wizard WizardA = new Wizard("Pocong", 5);
Wizard WizardB = new Wizard("Aku", 10);

Console.WriteLine("Permainan dimulaik...\n");
Console.WriteLine("Statisik Awal");
WizardA.ShowStats();
WizardB.ShowStats();

WizardA.Attack(WizardB);
WizardB.Attack(WizardA);
WizardA.Attack(WizardB);

Console.WriteLine("Permainan Selesai..");
Console.WriteLine("Statistik Akhir");
WizardA.ShowStats();
WizardB.ShowStats();

public class Wizard
{
    public string Name;
    public int Energy;
    public int Damage;

    public Wizard(string name, int damage)
    {
        Name = name;
        Energy = 100;
        Damage = damage;
    }
    public void ShowStats()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Energy: {Energy}\n");
    }

    public void Attack(Wizard EnemyObj)
    {
        EnemyObj.Energy -= Damage;
        Console.WriteLine($"{Name} menyerang {EnemyObj.Name}");
        Console.WriteLine($"Sisa energi {EnemyObj.Name}: {EnemyObj.Energy}");

    }

}
