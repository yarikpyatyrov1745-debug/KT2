
public class HeroManager<T> where T : Hero
{
    private List<T> heroes = new List<T>();

    public void AddHero(T hero)
    {
        heroes.Add(hero);
    }

    public void LevelUpHero(string name)
    {
        foreach (var hero in heroes)
        {
            if (hero.Name == name)
            {
                hero.LevelUp();
                return;
            }
        }
        Console.WriteLine($"Герой с именем {name} не найден.");
    }

    public void DisplayHeroes()
    {
        Console.WriteLine("Список героев:");
        foreach (var hero in heroes)
        {
            Console.WriteLine($"Имя: {hero.Name}, Уровень: {hero.Level}");
        }
    }
}