public class Paladin : Hero, IMagicUser, IPhysicalFighter
{
    public Paladin(string name, int level = 1) : base(name, level) { }


    public override void UseAbility()
    {
        CastSpell();
        Attack();
    }

    public void CastSpell()
    {
        Console.WriteLine($"{Name} колдует себе хоббита");
    }
    public void Attack()
    {
        Console.WriteLine($"{Name} ударяет ручкой противника напротив");
    }
}