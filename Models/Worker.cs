using System.ComponentModel.DataAnnotations;

namespace ManagementSystemApp.Models;

public class Worker
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Phone { get; set; } = string.Empty;
    [Required]
    public decimal Salary { get; set; }
    [Required]
    public string Position { get; set; } = string.Empty;
    
    public string? City { get; set; }                // Город
    public string? Department { get; set; }          // Отдел
    public string? Supervisor { get; set; }          // Кто в подчинении (или у кого он в подчинении)
    public int? ExperienceYears { get; set; }        // Стаж (лет)
    public int? CompanyYears { get; set; }           // Сколько лет в компании
    public string? ExperienceLevel { get; set; }     // Уровень опыта (Junior, Middle, Senior)
    public string? Strengths { get; set; }           // Сильные стороны
    public string? Education { get; set; }           // Образование
    public string? ExpertiseLevel { get; set; }      // Ученик, Мастер, Эксперт

    // Allocations to projects
    public List<string> Allocation { get; set; } = new(); // prevents null
}