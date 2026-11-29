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
        catch (Exception e)
        {
            
        }
        return ChooseOption(prompt, optionsCount);
    }
    
    public static void Pause()
    {
        Console.ReadKey();
    }
}