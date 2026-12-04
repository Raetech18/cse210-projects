// Extra goal type: a bad habit. Each time it is recorded, points are LOST.
public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, int points)
        : base(name, description, points) { }

    public override int RecordEvent() => -Points;

    public override bool IsComplete() => false;

    public override string GetDetailsString()
        => $"[!] {ShortName} ({Description}) -- costs {Points} points each time";

    public override string GetStringRepresentation()
        => $"NegativeGoal|{ShortName}|{Description}|{Points}";
}