namespace Taller01;

public class Time
{
    // Private fields store the time values internally.
    private int _hour;
    private int _minute;
    private int _second;
    private int _millisecond;

    // Public property for the hour.
    public int Hour
    {
        get { return _hour; }
        set
        {
            if (!ValidHour(value))
            {
                throw new Exception($"The hour: {value}, is not valid.");
            }

            _hour = value;
        }
    }

    // Public property for the minute.
    public int Minute
    {
        get { return _minute; }
        set
        {
            if (!ValidMinute(value))
            {
                throw new Exception($"The minute: {value}, is not valid.");
            }

            _minute = value;
        }
    }

    // Public property for the second.
    public int Second
    {
        get { return _second; }
        set
        {
            if (!ValidSecond(value))
            {
                throw new Exception($"The second: {value}, is not valid.");
            }

            _second = value;
        }
    }

    // Public property for the millisecond.
    public int Millisecond
    {
        get { return _millisecond; }
        set
        {
            if (!ValidMillisecond(value))
            {
                throw new Exception($"The millisecond: {value}, is not valid.");
            }

            _millisecond = value;
        }
    }

    // Constructor with no parameters.
    public Time() : this(0, 0, 0, 0)
    {
    }

    // Constructor with only the hour.
    public Time(int hour) : this(hour, 0, 0, 0)
    {
    }

    // Constructor with hour and minute.
    public Time(int hour, int minute) : this(hour, minute, 0, 0)
    {
    }

    // Constructor with hour, minute, and second.
    public Time(int hour, int minute, int second)
        : this(hour, minute, second, 0)
    {
    }

    // Constructor with all time values.
    public Time(int hour, int minute, int second, int millisecond)
    {
        // Properties validate the values before storing them.
        Hour = hour;
        Minute = minute;
        Second = second;
        Millisecond = millisecond;
    }

    // Validates the hour range.
    private bool ValidHour(int hour)
    {
        return hour >= 0 && hour <= 23;
    }

    // Validates the minute range.
    private bool ValidMinute(int minute)
    {
        return minute >= 0 && minute <= 59;
    }

    // Validates the second range.
    private bool ValidSecond(int second)
    {
        return second >= 0 && second <= 59;
    }

    // Validates the millisecond range.
    private bool ValidMillisecond(int millisecond)
    {
        return millisecond >= 0 && millisecond <= 999;
    }

    // Returns the time in AM/PM format.
    public override string ToString()
    {
        string period = Hour >= 12 ? "PM" : "AM";

        // This keeps midnight as 00, as required by the expected output.
        int displayedHour = Hour > 12 ? Hour - 12 : Hour;

        return $"{displayedHour:00}:{Minute:00}:{Second:00}.{Millisecond:000} {period}";
    }

    // Returns milliseconds from 00:00:00.000 to this time.
    public int ToMilliseconds()
    {
        return (Hour * 3600000) +
               (Minute * 60000) +
               (Second * 1000) +
               Millisecond;
    }

    // Returns seconds from 00:00:00 to this time.
    public int ToSeconds()
    {
        return ToMilliseconds() / 1000;
    }

    // Returns minutes from 00:00 to this time.
    public int ToMinutes()
    {
        return ToMilliseconds() / 60000;
    }

    // Returns true if adding both times reaches the next day.
    public bool IsOtherDay(Time otherTime)
    {
        int carrySecond = 0;

        if (Millisecond + otherTime.Millisecond > 999)
        {
            carrySecond = 1;
        }

        int carryMinute = 0;

        if (Second + otherTime.Second + carrySecond > 59)
        {
            carryMinute = 1;
        }

        int carryHour = 0;

        if (Minute + otherTime.Minute + carryMinute > 59)
        {
            carryHour = 1;
        }

        int totalHours = Hour + otherTime.Hour + carryHour;

        return totalHours > 23;
    }

    // Returns a new Time object with the sum of both times.
    public Time Add(Time otherTime)
    {
        // Add milliseconds first.
        int millisecond = Millisecond + otherTime.Millisecond;
        int carrySecond = 0;

        if (millisecond > 999)
        {
            millisecond = millisecond - 1000;
            carrySecond = 1;
        }

        // Add seconds and the carried second.
        int second = Second + otherTime.Second + carrySecond;
        int carryMinute = 0;

        if (second > 59)
        {
            second = second - 60;
            carryMinute = 1;
        }

        // Add minutes and the carried minute.
        int minute = Minute + otherTime.Minute + carryMinute;
        int carryHour = 0;

        if (minute > 59)
        {
            minute = minute - 60;
            carryHour = 1;
        }

        // Add hours and the carried hour.
        int hour = Hour + otherTime.Hour + carryHour;

        // Move to the next day if necessary.
        if (hour > 23)
        {
            hour = hour - 24;
        }

        return new Time(hour, minute, second, millisecond);
    }
}
