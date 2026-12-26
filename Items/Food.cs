namespace TamagotchiProject;

public class Food : Item
{
    public int Nutrition { get; }
    public int HappinessBonus { get; }

    public Food(string name, int nutrition) : this(name, nutrition, 5, 0)
    {
        
    }

    public Food(string name, int nutrition, int price, int happinessBonus) : base(name, price)
    {
        Nutrition = nutrition;
        HappinessBonus = happinessBonus;
    }

    public override string Use(Tamagotchi tamagotchi)
    {
        return tamagotchi.Eat(this);
    }
}