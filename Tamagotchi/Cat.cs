namespace TamagotchiProject;

public class Cat : Tamagotchi, IClimber, IPurrer
{
    public Cat(string name) : base(name, TamagotchiType.KITTY)
    {
        
    }
}