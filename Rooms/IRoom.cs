using TamagotchiProject.Actions;

namespace TamagotchiProject;

public interface IRoom
{
    String Name { get; }
    List<GameAction> GetActions(Tamagotchi tamagotchi);
}