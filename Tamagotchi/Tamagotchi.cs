using TamagotchiProject.Exceptions;

namespace TamagotchiProject;

public class Tamagotchi
{
    public Stats Stats { get; }
    public readonly TamagotchiType Type;
    
    
    private string _name;

    public string Name => _name;

    private TamagotchiArt _tamagotchiArt;

    public Tamagotchi(string name, TamagotchiType type)
    {
       Stats = new Stats();
       _name = name;
       Type = type;

       switch (Type)
       {
           case TamagotchiType.KITTY:
               _tamagotchiArt = new Kitty();
               break;
           default:
               break;
       }
    }

    public string Eat(Food food)
    {
        Stats.Hunger += food.Nutrition;
        Stats.Happiness += food.HappinessBonus;
        return $"{Name} je {food.Name} (+{food.Nutrition} najedzenia, +{food.HappinessBonus} radości)";
    }

    public string Wash()
    {
        Stats.Hygiene += 40;
        return $"{Name} jest czysty i pachnący (+40 higieny)";
    }

    public string Sleep()
    {
        Stats.Energy += 40;
        Stats.Health += 10;
        return $"{Name} smacznie śpi (+40 energii, +10 zdrowia)";
    }

    public void Tick()
    {
        Stats.Energy -= 2;
        Stats.Hunger -= 5;
        Stats.Happiness -= 3;
        Stats.Hygiene -= 4;

        if (Stats.Hunger <= 0 || Stats.Hygiene <= 0)
        {
            Stats.Health -= 20;
        }

        if (Stats.Health <= 0)
        {
            throw new DeadException(Name);
        }
    }

    public string TamagotchiArt()
    {
        switch (Stats.GetMood())
        {
            case TamagotchiMood.NEUTRAL:
                return _tamagotchiArt.NeutralArt;
            case TamagotchiMood.HAPPY:
                return _tamagotchiArt.HappyArt;
            case TamagotchiMood.SLEEPY:
                return _tamagotchiArt.SleepyArt;
            case TamagotchiMood.SAD:
                return _tamagotchiArt.SadArt;
            case TamagotchiMood.SICK:
                return _tamagotchiArt.SickArt;
            default:
                throw new UnknownMoodException(Stats.GetMood());
        }
    }
    
    
}