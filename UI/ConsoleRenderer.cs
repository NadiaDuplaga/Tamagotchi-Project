namespace TamagotchiProject;

public class ConsoleRenderer
{
    private Game _game;
    public ConsoleRenderer(Game game)
    {
        _game = game;
    }

    public void Draw()
    {
        Console.Clear();
        DrawTamagotchiIndicator();
        DrawTamagotchi();
        DrawStats();
    }
    
    private void DrawTamagotchiIndicator()
    {
        Console.WriteLine("Tamagotchi " + _game.Tamagotchi.Name);
        Console.WriteLine("Pokój: " + _game.CurrentRoom.Name);
    }

    private void DrawTamagotchi()
    {
        Console.WriteLine(_game.Tamagotchi.TamagotchiArt());
    }

    private void DrawStats()
    {
        Stats stats = _game.Tamagotchi.Stats;
        Console.WriteLine();
        Console.WriteLine($"Zdrowie:        {stats.Health}");
        Console.WriteLine($"Najedzenie:     {stats.Hunger}");
        Console.WriteLine($"Radość:         {stats.Happiness}");
        Console.WriteLine($"Energia:        {stats.Energy}");
        Console.WriteLine($"Higiena:        {stats.Hygiene}");
        Console.WriteLine($"Pieniądze:      {stats.Money}");
    }
}