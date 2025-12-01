using System;

public abstract class Activity
{
    private string _date;     // date of activity
    private int _length;      // length in minutes

    public Activity(string date, int length)
    {
        _date = date;
        _length = length;
    }

    public string GetDate() => _date;
    public int GetLength() => _length;

    // Abstract methods to be overridden
    public abstract double GetDistance(); // in miles or km
    public abstract double GetSpeed();    // mph or kph
    public abstract double GetPace();     // min per mile or min per km

    // Virtual method calling overridden methods
    public virtual string GetSummary()
    {
        return $"{_date} {this.GetType().Name} ({_length} min) - Distance: {GetDistance():0.0} miles, Speed: {GetSpeed():0.0} mph, Pace: {GetPace():0.00} min per mile";
    }
}
