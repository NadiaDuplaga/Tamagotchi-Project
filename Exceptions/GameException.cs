namespace TamagotchiProject.Exceptions;

public abstract class GameException : Exception
{
    protected GameException(string message) : base(message)
    {
        
    }
}