using System.Reflection.Emit;
using TamagotchiProject.Actions;
using TamagotchiProject.Exceptions;

namespace TamagotchiProject;

public class Game
{
    private bool _isRunning = false;
    private Tamagotchi _tamagotchi;

    public Tamagotchi Tamagotchi => _tamagotchi;
    public IRoom CurrentRoom => _currentRoom;
    private ConsoleRenderer _consoleRenderer;
    private readonly Inventory<Food> _fridge = new Inventory<Food>(9);
    private readonly List<IRoom> _rooms;
    private IRoom _currentRoom;
    
    public Game()
    {
        string name = InputManager.ReadString("Podaj imię dla swojego Tamagotchi: ");
        _tamagotchi = new Cat(name);
        _consoleRenderer = new ConsoleRenderer(this);
        
        _fridge.Add(new Food("Wojanek", 15));
        _fridge.Add(new Food("Karma", 30));
        _fridge.Add(new Food("Ryba", 30));

        _rooms = new List<IRoom>
        {
            new Bathroom(),
            new Kitchen(_fridge),
            new Gameroom(),
            new Beadroom()
        };
        _currentRoom = _rooms[0];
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

            try
            {
                HandleActions();
            }
            catch (DeadException e)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(e.Message);
                _isRunning = false;
            }
            catch (GameException e)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.ResetColor();
            }
            InputManager.Pause();
        }
    }

    private void HandleActions()
    {
        List<GameAction> roomActions = _currentRoom.GetActions(_tamagotchi).Where(action => action.IsAvailable(_tamagotchi)).ToList();
        var menu = new List<GameAction>(roomActions);
        menu.Add(new GameAction("Przejdź do innego pokoju", t => ChangeRoom()));
        menu.Add(new GameAction("Wyjście", t =>
        {
            _isRunning = false;
            return null;
        }));

        Console.WriteLine();
        GameAction chosen = InputManager.Choose("Wybierz akcję: ", menu, action => action.Label);
        Console.WriteLine(chosen.Execute(_tamagotchi));

        if (roomActions.Contains(chosen))
        {
            _tamagotchi.Tick();
        }
    }

    private string ChangeRoom()
    {
        _currentRoom = InputManager.Choose("Gdzie chcesz iść? ", _rooms, room => room.Name);
        return $"Przechodzisz do {_currentRoom.Name}";
    }
}