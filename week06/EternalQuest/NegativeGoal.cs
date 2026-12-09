// A bad habit to stop. The user loses points each time it is recorded.
public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        return -GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- Bad habit: lose {GetPoints()} points";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{GetBaseRepresentation()}";
    }
}
