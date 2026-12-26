using System.Reflection.Emit;

namespace TamagotchiProject;

public class Game
{
    private bool _isRunning = false;
    private Tamagotchi _tamagotchi;

    public Tamagotchi Tamagotchi => _tamagotchi;

    private ConsoleRenderer _consoleRenderer;
    private readonly Inventory<Food> _fridge = new Inventory<Food>(9);
    
    public Game()
    {
        string name = InputManager.ReadString("Podaj imię dla swojego Tamagotchi: ");
        _tamagotchi = new Cat(name);
        _consoleRenderer = new ConsoleRenderer(this);
        
        _fridge.Add(new Food("Wojanek", 15));
        _fridge.Add(new Food("Karma", 30));
        _fridge.Add(new Food("Ryba", 30));
    }
    
    public void Run()
    {
        _isRunning = true;
        Update();
    }
    
    private void Update()
    {
        while (_isRunning)
        {
            _consoleRenderer.Draw();
            HandleActions();
        }
    }

    private void HandleActions()
    {
        var actions = new List<(string Label, Func<string> Run)>();

        if (_tamagotchi is IClimber climber)
        {
            actions.Add(("Wspinaj się na drapak", climber.Climb));
        }

        if (_tamagotchi is IPurrer purrer)
        {
            actions.Add(("Pogłaszcz",  purrer.Purr));
        }

        if (!_fridge.IsEmpty)
        {
            actions.Add(("Nakarm", FeedTamagotchi));
        }
        
        actions.Add(("Wyjście", () =>
        {
            _isRunning = false;
            return null;
        }));
        
        Console.WriteLine();
        var chosen = InputManager.Choose("Wybierz akcję: ", actions, action => action.Label);
        Console.WriteLine(chosen.Run());
        InputManager.Pause();
        
    }

    private string FeedTamagotchi()
    {
        Food food = InputManager.Choose("Co podać? ", _fridge.Items, item => item.Name);
        _fridge.Remoeve(food);
        return food.Use(_tamagotchi);
    }
}