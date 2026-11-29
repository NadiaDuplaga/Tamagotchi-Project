namespace TamagotchiProject;

public interface IClimber
{
    String Name { get; }
    Stats Stats { get; }

    string Climb()
    {
        Stats.Happiness += 10;
        Stats.Energy -= 15;
        return $"{Name} wspina się na drapak (+10 radości, -15 energii)";
        // $ - sprawia że program rozpoznaje zmienną
    }
}