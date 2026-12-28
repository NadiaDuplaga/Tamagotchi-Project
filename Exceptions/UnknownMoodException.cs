namespace TamagotchiProject.Exceptions;

public class UnknownMoodException : GameException
{
    public UnknownMoodException(TamagotchiMood mood) : base($"Brak obrazka dla nastroju {mood}")
    {
        
    }
}