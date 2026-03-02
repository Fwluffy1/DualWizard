Wizard wizardA = new Wizard("Korlep", 5);
Wizard wizardB = new Wizard("Amimir ", 10);

Console.WriteLine("Permainan dimulai...\n");
Console.WriteLine("Statistik Awal");
wizardA.ShowStats();
wizardB.ShowStats();

wizardA.Attack(wizardB);
wizardB.Attack(wizardA);
wizardA.Attack(wizardB);

Console.WriteLine("Permainan selesai...");
Console.WriteLine("Statistik Akhir");
wizardA.ShowStats();
wizardB.ShowStats();

public class Wizard

{
    //deklarasi field
    public string Name;
    public int Energy;
    public int Damage;

    //constructor
    public Wizard(string name, int damage)
    {
        Name = name;
        Energy = 100;
        Damage = damage;
    }

    //deklarasi method
    public void ShowStats()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Energy: {Energy}\n");
    }

    public void Attack(Wizard enemyObj)
    {
        enemyObj. Energy -= Damage;
        Console.WriteLine($"{Name} menyerang {enemyObj.Name}");
        Console.WriteLine($"Sisa energi {enemyObj.Name}: {enemyObj.Energy}\n");
    }


}