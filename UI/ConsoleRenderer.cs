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
        ClearScreen();
        DrawLegend();
        DrawTamagotchiIndicator();
        DrawTamagotchi();
        DrawStats();
    }

    private void ClearScreen()
    {
        Console.Clear();
        Console.Write("\u001b[3J");
    }

    private void DrawLegend()
    {
        string[] lines =
        {
            "          *STEROWANIE*",
            "cyfra akcji        wybór opcji z listy",
            "dowolny klawisz    powrót do menu",
            
        };
        
        int width = lines.Max(line => line.Length);
        int left = Console.WindowWidth - width - 1;

        if (left < 25 || Console.WindowHeight <= lines.Length)
        {
            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
            Console.WriteLine();
            return;
        }

        for (int i = 0; i < lines.Length; i++)
        {
            Console.SetCursorPosition(left, i);
            Console.Write(lines[i]);
        }
        Console.SetCursorPosition(0,0);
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