using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManagementSystemApp.Models;

[Flags]
public enum WorkDays
{
    None = 0,
    Monday = 1,
    Tuesday = 2,
    Wednesday = 4,
    Thursday = 8,
    Friday = 16,
    Saturday = 32,
    Sunday = 64
}

public enum SalaryType
{
    Monthly = 0,
    Hourly = 1
}

public enum Currency
{
    CZK = 0,
    EUR = 1,
    USD = 2
}

public class Worker
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^\d{9,15}$", ErrorMessage = "Phone must contain only digits: 9-15 characters")]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    public SalaryType SalaryType { get; set; }

    // Monthly salary OR hourly rate depending on SalaryType
    [Required, Column(TypeName = "decimal(12,2)")]
    public decimal Salary { get; set; }
    
    [Required]
    public Currency Currency { get; set; } = Currency.CZK;
    

    [Required]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Position must contain only letters")]
    [StringLength(50)]
    public string Position { get; set; } = string.Empty;

    [StringLength(100)]
    public string? City { get; set; }
    
    [StringLength(100)]
    public string? Department { get; set; }
    
    [StringLength(100)]
    public Worker? Supervisor { get; set; }
    public int? SupervisorId { get; set; }
   
    public int? ExperienceYears { get; set; }
    public int? CompanyYears { get; set; }
    
    [StringLength(100)]
    public string? ExperienceLevel { get; set; }
    
    [StringLength(500)]
    public string? Strengths { get; set; }
    
    [StringLength(500)]
    public string? Education { get; set; }
    
    [StringLength(100)]
    public string? ExpertiseLevel { get; set; }

    public TimeSpan WorkStart { get; set; }
    public TimeSpan WorkEnd { get; set; }

    public WorkDays WorkingDays { get; set; }

    // --- UI helper (сколько дней в неделю работает)
    public int WorkingDaysPerWeek =>
        Enum.GetValues(typeof(WorkDays))
            .Cast<WorkDays>()
            .Count(d => d != WorkDays.None && WorkingDays.HasFlag(d));

    // --- Проверка рабочего дня
    private bool IsWorkingDay(DayOfWeek day)
    {
        return day switch
        {
            DayOfWeek.Monday => WorkingDays.HasFlag(WorkDays.Monday),
            DayOfWeek.Tuesday => WorkingDays.HasFlag(WorkDays.Tuesday),
            DayOfWeek.Wednesday => WorkingDays.HasFlag(WorkDays.Wednesday),
            DayOfWeek.Thursday => WorkingDays.HasFlag(WorkDays.Thursday),
            DayOfWeek.Friday => WorkingDays.HasFlag(WorkDays.Friday),
            DayOfWeek.Saturday => WorkingDays.HasFlag(WorkDays.Saturday),
            DayOfWeek.Sunday => WorkingDays.HasFlag(WorkDays.Sunday),
            _ => false
        };
    }

    // --- Количество рабочих дней в конкретном месяце
    public int GetWorkingDaysInMonth(int year, int month)
    {
        var daysInMonth = DateTime.DaysInMonth(year, month);
        int count = 0;

        for (int day = 1; day <= daysInMonth; day++)
        {
            var date = new DateTime(year, month, day);

            if (IsWorkingDay(date.DayOfWeek))
            {
                count++;
            }
        }

        return count;
    }

    // --- Текущий месяц (удобный хелпер)
    private int GetWorkingDaysInCurrentMonth()
    {
        var now = DateTime.Now;
        return GetWorkingDaysInMonth(now.Year, now.Month);
    }

    public int CountWorkingDaysInRange(DateTime from, DateTime to)
    {
        int count = 0;
        for (var d = from.Date; d <= to.Date; d = d.AddDays(1))
            if (IsWorkingDay(d.DayOfWeek)) count++;
        return count;
    }

    // --- Часы в день (с учётом ночных смен)
    private double GetHoursPerDay()
    {
        var hours = (WorkEnd - WorkStart).TotalHours;

        if (hours < 0)
        {
            hours += 24;
        }

        return hours;
    }

    // --- Всего часов в текущем месяце
    private double GetMonthlyHours()
    {
        var workingDays = GetWorkingDaysInCurrentMonth();
        var hoursPerDay = GetHoursPerDay();

        return workingDays * hoursPerDay;
    }

    // --- Месячная зарплата
    public decimal MonthlySalary
    {
        get
        {
            if (SalaryType == SalaryType.Hourly)
            {
                var hours = GetMonthlyHours();
                return (decimal)hours * Salary;
            }

            return Salary;
        }
    }

    // --- Почасовая ставка
    public decimal HourlySalary
    {
        get
        {
            if (SalaryType == SalaryType.Monthly)
            {
                var hours = GetMonthlyHours();

                if (hours == 0) return 0;

                return Salary / (decimal)hours;
            }

            return Salary;
        }
    }
    
    public string CurrencySymbol => Currency switch
    {
        Currency.CZK => "Kč",
        Currency.EUR => "€",
        Currency.USD => "$",
        _ => ""
    };

    public string SalaryDisplay
    {
        get
        {
            if (SalaryType == SalaryType.Hourly)
            {
                return $"{Salary:F2} {CurrencySymbol}/h";
            }

            return $"{Salary:F2} {CurrencySymbol}/month";
        }
    }
    
    // --- Красивый вывод дней
    public string WorkingDaysDisplay =>
        string.Join(", ",
            Enum.GetValues(typeof(WorkDays))
                .Cast<WorkDays>()
                .Where(d => d != WorkDays.None && WorkingDays.HasFlag(d))
                .Select(d => d.ToString()));

    // --- Связи
    public List<string> Allocation { get; set; } = new();
    public List<ProjectWorker> ProjectWorkers { get; set; } = new();
}