public class Warrior : Hero, IPhysicalFighter
{
    public Warrior(string name, int level = 1) : base(name, level) { }


     public override void UseAbility()
    {
        Attack();
    }

    public void Attack()
    {
        Console.WriteLine($"{Name} ударяет противника напротив");
    }
}