namespace TamagotchiProject;

public static class InputManager
{
    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }

    public static int ChooseOption(string prompt, int optionsCount)
    {
        Console.Write(prompt);
        try
        {
            int option = int.Parse(Console.ReadKey().KeyChar.ToString());
            if (option > 0 && option <= optionsCount)
            {
                return option;
            }
            
        }
        catch (FormatException)
        {
            
        }
        Console.WriteLine();
        Console.WriteLine("Spróbuj jeszcze raz.");
        return ChooseOption(prompt, optionsCount);
    }

    public static T Choose<T>(string prompt, IReadOnlyList<T> options, Func<T, string> label)
    {
        for (int i = 0; i < options.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {label(options[i])}");
        }
        
        int choice = ChooseOption(prompt, options.Count);
        Console.WriteLine();
        return options[choice - 1];
    }
    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Naciśnij dowolny klawisz");
        Console.ReadKey(true);
    }
}