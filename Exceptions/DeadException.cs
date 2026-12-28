namespace TamagotchiProject.Exceptions;

public class DeadException : GameException
{
    public DeadException(string name) : base($"{name} nie żyje.... Koniec gry")
    {
        
    }
}