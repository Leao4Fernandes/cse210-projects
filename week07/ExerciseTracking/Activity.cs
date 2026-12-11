public abstract class Activity
{
    private DateTime _date;
    private int _minutes;

    public Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    public int GetMinutes()
    {
        return _minutes;
    }

    // Distance in miles.
    public abstract double GetDistance();

    // Speed in miles per hour.
    public abstract double GetSpeed();

    // Pace in minutes per mile.
    public abstract double GetPace();

    // The name shown in the summary, such as "Running".
    public abstract string GetActivityName();

    public string GetSummary()
    {
        return $"{_date:dd MMM yyyy} {GetActivityName()} ({_minutes} min): " +
               $"Distance {GetDistance():0.0} miles, " +
               $"Speed {GetSpeed():0.0} mph, " +
               $"Pace: {GetPace():0.00} min per mile";
    }
}
