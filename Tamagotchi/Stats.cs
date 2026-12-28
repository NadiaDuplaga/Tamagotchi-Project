using TamagotchiProject.Exceptions;

namespace TamagotchiProject;

public class Stats
{

    private Stat _health;
    private Stat _happiness;
    private Stat _hunger;
    private Stat _energy;
    private Stat _hygiene;
    private int _money;
    
    public Stats()
    {
        _health = new Stat(GameConstants.InitialHealth);
        _happiness = new Stat(GameConstants.InitialHappiness);
        _hunger = new Stat(GameConstants.InitialHunger);
        _energy = new Stat(GameConstants.InitialEnergy);
        _hygiene = new Stat(GameConstants.InitialHygiene);
        _money = GameConstants.InitialMoney;
    }
    public int Money => _money;
    
    public Stat Health
    {
        get => _health;
        set => _health = value;
    }

    public Stat Happiness
    {
        get => _happiness;
        set => _happiness = value;
    }

    public Stat Hunger
    {
        get => _hunger;
        set => _hunger = value;
    }

    public Stat Energy
    {
        get => _energy;
        set => _energy = value;
    }

    public Stat Hygiene
    {
        get => _hygiene;
        set => _hygiene = value;
    }

    public void Earn(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Nie można zrobić ujemnej kwoty");
        }
        
        _money += amount;
    }

    public void Spend(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Nie można wydać ujemnej kwoty");
        }

        if (amount > _money)
        {
            throw new NotEnoughMoneyException(amount, _money);
        }
        
        _money -= amount;
    }
    
    public TamagotchiMood GetMood()
    {
        if (Health < 40)
        {
            return TamagotchiMood.SICK;
        }

        if (Energy < 20)
        {
            return TamagotchiMood.SLEEPY;
        }

        if (Hunger < 20 || Hygiene < 20 || Happiness < 20)
        {
            return TamagotchiMood.SAD;
        }

        if (Happiness > 70)
        {
            return TamagotchiMood.HAPPY;
        }

        return TamagotchiMood.NEUTRAL;
    }
}