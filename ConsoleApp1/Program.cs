class Programcle
{
    static void Main()
    {
        var manager = new HeroManager<Hero>();

        var wizzard = new Wizard("Даниил", 99);
        var warrior = new Warrior("Ахилес", 3);
        var paladin = new Paladin("Сапожник", 100);

        manager.AddHero(wizzard);
        manager.AddHero(warrior);
        manager.AddHero(paladin);

        manager.DisplayHeroes();

        wizzard.UseAbility();
        warrior.UseAbility();
        paladin.UseAbility();


        manager.LevelUpHero("Даниил");
        manager.LevelUpHero("Ахилес");

        paladin.Level = 100;
        manager.LevelUpHero("Сапожник");


        Console.ReadKey();
    }
}