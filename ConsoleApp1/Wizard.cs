public class Wizard : Hero, IMagicUser
{
    public Wizard(string name, int level = 1) : base(name, level) { }


     public override void UseAbility()
    {
        CastSpell();
    }

    public void CastSpell()
    {
        Console.WriteLine($"{Name} колдует очень мощное заклинание");
    }
}