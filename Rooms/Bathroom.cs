using TamagotchiProject.Actions;

namespace TamagotchiProject;

public class Bathroom : IRoom
{
    public String Name => "Łazienka";

    public List<GameAction> GetActions(Tamagotchi tamagotchi)
    {
        return new List<GameAction>
        {
            new GameAction("Umyj", t => t.Wash())
        };
    }
}