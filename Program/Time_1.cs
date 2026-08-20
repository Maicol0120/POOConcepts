namespace Taller01;
public class Time

{
    // Fields that store each part of the time.
    private int _hour;
    private int _minute;
    private int _second;
    private int _millisecond;

    // Constructor with no parameters.
    // All values are set to zero.
    public Time() : this(0, 0, 0, 0)
    {
    }

    // Constructor that receives only the hour.
    public Time(int hour) : this(hour, 0, 0, 0)
    {
    }

    // Constructor that receives hour and minute.
    public Time(int hour, int minute) : this(hour, minute, 0, 0)
    {
    }

    // Constructor that receives hour, minute, and second.
    public Time(int hour, int minute, int second)
        : this(hour, minute, second, 0)
    {
    }

    // Constructor that receives all time values.
    public Time(int hour, int minute, int second, int millisecond)
    {
        // Validate the hour range.
        if (hour < 0 || hour > 23)
        {
            throw new Exception($"The hour: {hour}, is not valid.");
        }

        // Validate the minute range.
        if (minute < 0 || minute > 59)
        {
            throw new Exception($"The minute: {minute}, is not valid.");
        }

        // Validate the second range.
        if (second < 0 || second > 59)
        {
            throw new Exception($"The second: {second}, is not valid.");
        }

        // Validate the millisecond range.
        if (millisecond < 0 || millisecond > 999)
        {
            throw new Exception($"The millisecond: {millisecond}, is not valid.");
        }

        // Store the valid values in the object fields.
        _hour = hour;
        _minute = minute;
        _second = second;
        _millisecond = millisecond;
    }

    public override string ToString()
    {
        // Select AM or PM.
        string period = _hour >= 12 ? "PM" : "AM";

        // Convert military time to 12-hour time.
        // Midnight stays as 00 because that is required by the expected output.
        int displayedHour = _hour > 12 ? _hour - 12 : _hour;

        // Format hour, minute, second, millisecond, and period.
        return $"{displayedHour:00}:{_minute:00}:{_second:00}.{_millisecond:000} {period}";
    }

    public int ToMilliseconds()
    {
        // Convert the complete time to milliseconds.
        return (_hour * 3600000) +
               (_minute * 60000) +
               (_second * 1000) +
               _millisecond;
    }

    public int ToSeconds()
    {
        // Convert total milliseconds to seconds.
        return ToMilliseconds() / 1000;
    }

    public int ToMinutes()
    {
        // Convert total milliseconds to minutes.
        return ToMilliseconds() / 60000;
    }

    public bool IsOtherDay(Time otherTime)
    {
        // Check if milliseconds generate one extra second.
        int carrySecond = 0;

        if (_millisecond + otherTime._millisecond > 999)
        {
            carrySecond = 1;
        }

        // Check if seconds generate one extra minute.
        int carryMinute = 0;

        if (_second + otherTime._second + carrySecond > 59)
        {
            carryMinute = 1;
        }

        // Check if minutes generate one extra hour.
        int carryHour = 0;

        if (_minute + otherTime._minute + carryMinute > 59)
        {
            carryHour = 1;
        }

        // Add hours, including the possible extra hour.
        int totalHours = _hour + otherTime._hour + carryHour;

        // If total hours are greater than 23, it is the next day.
        return totalHours > 23;
    }

    public Time Add(Time otherTime)
    {
        // Add milliseconds first.
        int millisecond = _millisecond + otherTime._millisecond;
        int carrySecond = 0;

        // If milliseconds exceed 999, carry one second.
        if (millisecond > 999)
        {
            millisecond = millisecond - 1000;
            carrySecond = 1;
        }

        // Add seconds and the carried second.
        int second = _second + otherTime._second + carrySecond;
        int carryMinute = 0;

        // If seconds exceed 59, carry one minute.
        if (second > 59)
        {
            second = second - 60;
            carryMinute = 1;
        }

        // Add minutes and the carried minute.
        int minute = _minute + otherTime._minute + carryMinute;
        int carryHour = 0;

        // If minutes exceed 59, carry one hour.
        if (minute > 59)
        {
            minute = minute - 60;
            carryHour = 1;
        }

        // Add hours and the carried hour.
        int hour = _hour + otherTime._hour + carryHour;

        // If hours exceed 23, move to the next day.
        if (hour > 23)
        {
            hour  = hour - 24;
        }

        // Return a new Time object with the result.
        return new Time(hour, minute, second, millisecond);
    }
}
