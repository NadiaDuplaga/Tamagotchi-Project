namespace TamagotchiProject.Actions;

public class GameAction
{
    private readonly Func<Tamagotchi, string> _effect;
    private readonly Func<Tamagotchi, bool> _condition;
    
    public string Label { get; }
    
    public GameAction(string label, Func<Tamagotchi, string> effect) : this(label,  effect, tamagotchi => true)
    {
        
    }

    public GameAction(string label, Func<Tamagotchi, string> effect, Func<Tamagotchi, bool> condition)
    {
        Label = label;
        _effect = effect;
        _condition = condition;
    }
    
    public bool IsAvailable(Tamagotchi tamagotchi) => _condition(tamagotchi);
    
    public string Execute(Tamagotchi tamagotchi) =>  _effect(tamagotchi);
}