public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public string GetName()
    {
        return _shortName;
    }

    public int GetPoints()
    {
        return _points;
    }

    // Records the event and returns the points earned (negative if points are lost).
    public abstract int RecordEvent();

    public abstract bool IsComplete();

    // Returns one line of text that can be saved to a file.
    public abstract string GetStringRepresentation();

    public virtual string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {_shortName} ({_description})";
    }

    // The part of the saved line that every kind of goal shares.
    protected string GetBaseRepresentation()
    {
        return $"{_shortName}|{_description}|{_points}";
    }
}
