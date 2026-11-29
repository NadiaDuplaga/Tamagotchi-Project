namespace TamagotchiProject;

public interface IPurrer
{
    string Name { get; }
    Stats Stats { get; }

    string Purr()
    {
        Stats.Happiness += 5;
        return $"{Name} mruczy: mrr.. (+5 radości)";
    }
}