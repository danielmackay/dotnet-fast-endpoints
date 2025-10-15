namespace FastWebApi.Common.Domain.Monkeys;

public class Monkey
{
    public int Age { get;  private set; }

    public string Name { get; private set; }

    public Temperament Temperament { get; private set; }

    public static Monkey Create(string name, int age, Temperament temperament)
    {
        return new Monkey
        {
            Name = name,
            Age = age,
            Temperament = temperament
        };
    }
}

public enum Temperament
{
    Playful,
    Calm,
    Aggressive,
    Shy,
    Curious
}
