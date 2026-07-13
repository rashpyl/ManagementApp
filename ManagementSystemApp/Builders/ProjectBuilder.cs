using System.ComponentModel.DataAnnotations;
using ManagementSystemApp.Models;

namespace ManagementSystemApp.Builders;

public class ProjectBuilder
{
    private static readonly HashSet<string> AllowedCurrencies =
        new(StringComparer.OrdinalIgnoreCase) { "CZK", "EUR", "USD" };

    private static readonly HashSet<string> AllowedStatuses =
        new(StringComparer.OrdinalIgnoreCase) { "Planned", "Active", "Completed" };

    private readonly Project _project;

    public ProjectBuilder() => _project = new Project();

    public ProjectBuilder(Project existing) => _project = existing;

    public ProjectBuilder WithId(int id)
    {
        _project.Id = id;
        return this;
    }

    public ProjectBuilder WithName(string name)
    {
        _project.Name = name;
        return this;
    }

    public ProjectBuilder WithBudget(decimal budget, string currency)
    {
        _project.Budget = budget;
        _project.Currency = currency;
        return this;
    }

    public ProjectBuilder WithStatus(string status)
    {
        _project.Status = status;
        return this;
    }

    public ProjectBuilder WithLeader(int? leaderId)
    {
        _project.LeaderId = leaderId;
        return this;
    }

    public ProjectBuilder WithSchedule(DateTime? startDate, DateTime? deadline)
    {
        _project.StartDate = startDate;
        _project.Deadline = deadline;
        return this;
    }

    public Project Build()
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(_project.Name))
            errors.Add("Name is required.");

        if (_project.Budget < 0)
            errors.Add("Budget must not be negative.");

        if (!AllowedCurrencies.Contains(_project.Currency))
            errors.Add($"Currency '{_project.Currency}' is not allowed. Use one of: {string.Join(", ", AllowedCurrencies)}.");

        if (!AllowedStatuses.Contains(_project.Status))
            errors.Add($"Status '{_project.Status}' is not allowed. Use one of: {string.Join(", ", AllowedStatuses)}.");

        if (_project.StartDate.HasValue && _project.Deadline.HasValue
            && _project.Deadline.Value < _project.StartDate.Value)
            errors.Add("Deadline must be on or after StartDate.");

        if (errors.Count > 0)
            throw new ValidationException("Project is invalid: " + string.Join(" ", errors));

        return _project;
    }
}
