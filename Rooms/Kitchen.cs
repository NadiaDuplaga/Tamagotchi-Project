using TamagotchiProject.Actions;

namespace TamagotchiProject;

public class Kitchen : IRoom
{
    private readonly Inventory<Food> _fridge;
    public string Name => "Kuchnia";

    public Kitchen(Inventory<Food> fridge)
    {
        _fridge = fridge;
    }

    public List<GameAction> GetActions(Tamagotchi tamagotchi)
    {
        return new List<GameAction>
        {
            new GameAction($"Nakarm (w lodówce: {_fridge.Items.Count})", Feed, t => !_fridge.IsEmpty)
        };
    }

    private string Feed(Tamagotchi tamagotchi)
    {
        Food food = InputManager.Choose("Co podać? ", _fridge.Items, item => item.Name);
        _fridge.Remoeve(food);
        return food.Use(tamagotchi);
    }
}