namespace TamagotchiProject;

public abstract class Item
{
    public string Name { get; }
    public int Price { get; }
    
    protected Item(string name, int price)
    {
        Name = name;
        Price = price;
    }

    public abstract string Use(Tamagotchi tamagotchi);
    
    public override string ToString() => $"{Name}: ({Price} Złotych)";
}