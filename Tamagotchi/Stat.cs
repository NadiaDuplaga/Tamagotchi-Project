namespace TamagotchiProject;

public class Stat
{
    public const int MinValue = 0;
    public const int MaxValue = 100;
    
    private readonly int _value;
    
    public int Value => _value;

    public Stat(int value)
    {
        if (value < MinValue || value > MaxValue)
            {
            throw new ArgumentOutOfRangeException(nameof(value));
            }
        _value = value;
    }

    public static Stat operator +(Stat stat, int amount)
    {
        return new Stat(Math.Clamp(stat.Value + amount, MinValue, MaxValue));
    }

    public static Stat operator -(Stat stat, int amount)
    {
        return new Stat(Math.Clamp(stat.Value - amount, MinValue, MaxValue));
    }
    
    public static bool operator <(Stat stat, int number) => stat.Value < number;
    public static bool operator >(Stat stat, int number) => stat.Value > number;
    public static bool operator <=(Stat stat, int number) => stat.Value <= number;
    public static bool operator >=(Stat stat, int number) => stat.Value >= number;

    public override string ToString()
    {
        int filled = _value / 10;
        string bar = new string('■', filled) + new string('□', 10 - filled);
        return $"[{bar}] {_value}/{MaxValue}";
    }
    
}