using TamagotchiProject.Actions;

namespace TamagotchiProject;

public class Gameroom : IRoom
{
    private const int Rewand = 15;
    public string Name => "Pokój zabaw";

    public List<GameAction> GetActions(Tamagotchi tamagotchi)
    {
        var actions = new List<GameAction>
        {
            new GameAction("Zagraj w zgadywanie liczby", PlayGuessNumber, t => t.Stats.Energy >= 10)
        };

        if (tamagotchi is IClimber climber)
        {
            actions.Add(new GameAction("Wspinaj się na drapak", t => climber.Climb(), t => t.Stats.Energy >= 15));
        }
        
        if (tamagotchi is IPurrer purrer)
        {
            actions.Add(new GameAction("Pogłaszcz", t => purrer.Purr()));
        }
        return actions;
    }

    private string PlayGuessNumber(Tamagotchi tamagotchi)
    {
        int secret = Random.Shared.Next(1, 4);
        int guess = InputManager.ChooseOption("Zgadnij liczbę od 1 do 3 ", 3);
        Console.WriteLine();
        tamagotchi.Stats.Energy -= 10;

        if (guess == secret)
        {
            tamagotchi.Stats.Earn(Rewand);
            tamagotchi.Stats.Happiness += 15;
            return $"Brawo! Wygrywasz {Rewand} złotych (+15 radości, -10 energii)";
        }

        tamagotchi.Stats.Happiness += 5;
        return $"Niestety sięnie udało, wynik był równy {secret} (+5 radości, -10 energii)";
    }
}