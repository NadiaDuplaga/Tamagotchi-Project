using TamagotchiProject.Actions;

namespace TamagotchiProject;

public class Kitchen : IRoom
{
    private readonly Inventory<Food> _fridge;

    private readonly List<Food> _shop = new List<Food>
    {
        new Food("Jabłko", 15),
        new Food("karma", 30, 10, 0),
        new Food("Ryba", 35, 15, 15)
    };
    public string Name => "Kuchnia";

    public Kitchen(Inventory<Food> fridge)
    {
        _fridge = fridge;
    }

    public List<GameAction> GetActions(Tamagotchi tamagotchi)
    {
        return new List<GameAction>
        {
            new GameAction($"Nakarm (w lodówce: {_fridge.Items.Count})", Feed, t => !_fridge.IsEmpty),
            new GameAction("Kup jedzenie", Buy, t => !_fridge.IsFull),
        };
    }

    private string Feed(Tamagotchi tamagotchi)
    {
        Food food = InputManager.Choose("Co podać? ", _fridge.Items, item => item.Name);
        _fridge.Remoeve(food);
        return food.Use(tamagotchi);
    }

    private string Buy(Tamagotchi tamagotchi)
    {
        Food food = InputManager.Choose("Co kupić?", _shop, Item => Item.ToString());
        tamagotchi.Stats.Spend(food.Price);
        _fridge.Add(food);
        return $"Kupiono: {food.Name}";
    }
}