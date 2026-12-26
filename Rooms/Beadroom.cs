using TamagotchiProject.Actions;

namespace TamagotchiProject;

public class Beadroom : IRoom
{
    public string Name => "Sypialnia";

    public List<GameAction> GetActions(Tamagotchi tamagotchi)
    {
        return new List<GameAction>
        {
            new GameAction("Połóż spać", t => t.Sleep(), t => t.Stats.Energy < 80)
        };
    }
}