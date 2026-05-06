namespace Rishvi.Modules.Core.DTOs;

/// <summary>
/// Represents a Data Transfer Object (DTO) for date information.
/// </summary>
public class DateTimeDto
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DateTimeDto"/> class.
    /// </summary>
    public DateTimeDto()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DateTimeDto"/> class with specified year, month, and day.
    /// </summary>
    /// <param name="year">The year component of the date.</param>
    /// <param name="month">The month component of the date.</param>
    /// <param name="day">The day component of the date.</param>
    public DateTimeDto(int year, int month, int day)
    {
        Year = year;
        Month = month;
        Day = day;
    }

    public int Year { get; set; }
    public int Month { get; set; }
    public int Day { get; set; }
}
