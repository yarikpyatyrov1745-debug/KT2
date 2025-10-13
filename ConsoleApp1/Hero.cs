public abstract class Hero
{
    private string _name;
    private int _level;

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public int Level
    {
        get { return _level; }
        set { _level = value; }
    }

    protected Hero(string name, int level = 1)
    {
        _name = name;
        _level = level;
    }

    public void LevelUp()
    {
        if (GameSettings.IsLevelValid(Level + 1))
        {
            Level++;
            Console.WriteLine($"{Name} повысил уровень. Теперь его уровень: {Level}");
        }
        else
        {
            Console.WriteLine($"{Name} не может повысить уровень — достигнут максимум ({GameSettings.MaxLevel}).");
        }
    }

    public abstract void UseAbility();
}