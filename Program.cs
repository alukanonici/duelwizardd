Wizard WizardA = new Wizard("Aku", 25);
Wizard WizardB = new Wizard("Pocong", 20);

Console.WriteLine("Permainan dimulai...\n");
Console.WriteLine("\nStatisik Awal");
WizardA.ShowStats();
WizardB.ShowStats();

string pilihan;

while (true)
{
    Console.Clear();

    WizardA.ShowStats();
    WizardB.ShowStats();
    Console.WriteLine($"\n1. {WizardA.Name} menyerang {WizardB.Name} ");
    Console.WriteLine($"2. {WizardB.Name} menyerang {WizardA.Name}");
    Console.WriteLine($"3. {WizardA.Name} melakukan heal");
    Console.WriteLine($"4. {WizardB.Name} melakukan heal");
    

    Console.WriteLine("\nPilihanmu (1/2/3/4): ");
    pilihan = Console.ReadLine();

    if (pilihan == "1") WizardA.Attack(WizardB);
    else if (pilihan == "2") WizardB.Attack(WizardA);
    else if (pilihan == "3") WizardA.Heal();
    else if (pilihan == "4") WizardB.Heal();
    else Console.WriteLine("Pilihan tidak valid!");

    if (WizardA.Energy <= 0 || WizardB.Energy <= 0)
    {
        Console.WriteLine("\nPermainan Selesai!");
        if (WizardA.Energy > WizardB.Energy)
        {
            Console.WriteLine($"\n{WizardA.Name} Pemenangnya!");
        }
        else
        {
            Console.WriteLine($"\n{WizardB.Name} Pemenangnya!");
        }
        break;
    }


    Console.ReadLine();
}

//WizardA.Attack(WizardB);
//WizardB.Attack(WizardA);
//WizardA.Attack(WizardB);
//WizardB.Heal();

Console.WriteLine("---(detail info)---");
Console.WriteLine("---Statistik Akhir---");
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
        Console.WriteLine($"---Name: {Name}---");
        Console.WriteLine($"---Energy: {Energy}---\n");
    }

    public void Attack(Wizard EnemyObj)
    {
        EnemyObj.Energy -= Damage;
        Console.WriteLine($"{Name} menyerang {EnemyObj.Name}");
        Console.WriteLine($"Sisa energi {EnemyObj.Name}: {EnemyObj.Energy}");

    }

    public void Heal()
    {
        if (Energy >= 100)
        {
            Console.WriteLine("Gagal melakukan heal. Energi full!");
        }
        else
        {
            if (Energy > 95)
            {
                Energy = 100;
            }
            else
            {
                Energy += 5;
            }
            Console.WriteLine($"{Name} berhasil melakukan heal. Energi meningkat menjadi {Energy}");   
        }
    }

}
