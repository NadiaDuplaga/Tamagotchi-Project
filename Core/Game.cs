using System.Reflection.Emit;

namespace TamagotchiProject;

public class Game
{
    private bool _isRunning = false;
    private Tamagotchi _tamagotchi;

    public Tamagotchi Tamagotchi => _tamagotchi;

    private ConsoleRenderer _consoleRenderer;
    
    public Game()
    {
        string name = InputManager.ReadString("Podaj imię dla swojego Tamagotchi: ");
        _tamagotchi = new Cat(name);
        _consoleRenderer = new ConsoleRenderer(this);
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
        List<(string Label, Func<string> Run)> actions = new List<(string Label, Func<string> Run)>();

        if (_tamagotchi is IClimber climber)
        {
            actions.Add(("Wspinaj się na drapak", climber.Climb));
        }

        if (_tamagotchi is IPurrer purrer)
        {
            actions.Add(("Pogłaszcz",  purrer.Purr));
        }
        
        actions.Add(("Wyjście", () =>
        {
            _isRunning = false;
            return null;
        }));
        
        Console.WriteLine();
        for (int i = 0; i < actions.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {actions[i].Label}");
        }
        
        int choice = InputManager.ChooseOption("Wybierz akcję: ", actions.Count);
        Console.WriteLine();
        Console.WriteLine(actions[choice - 1].Run());
        InputManager.Pause();
    }
}