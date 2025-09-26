using System;
using System.ComponentModel.DataAnnotations;
public class Appointment
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid PetId { get; set; }
    [Required]
    public DateTime ScheduleAt { get; set; }

    [Required, StringLength(10)]
    public string Reason { get; set; } = string.Empty;

    [Required, StringLength(10)]
    public string Status { get; set; } = string.Empty;

    [StringLength(20)]
    public string Notes { get; set; } = string.Empty;
}
public record CreateAppointmentDto
{
    [Required]
    public Guid Id { get; init; }
    [Required]
    public Guid PetId { get; init; }
    [Required]
    public DateTime ScheduleAt { get; init; }

    [Required, StringLength(10)]
    public string Reason { get; init; } = string.Empty;

    [Required, StringLength(10)]
    public string Status { get; init; } = string.Empty;

    [StringLength(20)]
    public string Notes { get; init; } = "scheduled";
}
public record UpdateAppointmentDto
{
    [Required]
    public Guid Id { get; init; }
    [Required]
    public Guid PetId { get; init; }
    [Required]
    public DateTime ScheduleAt { get; init; }

    [Required, StringLength(10)]
    public string Reason { get; init; } = string.Empty;

    [Required, StringLength(10)]
    public string Status { get; init; } = string.Empty;

    [StringLength(20)]
    public string Notes { get; init; } = string.Empty;
}
/*
Appointment( 
    Guid Id, 
    Guid PetId, 
    DateTime ScheduledAt  // fecha y hora agendada  
    string Reason, // vacunación, control, cirugía, etc. 
    string Status, // scheduled | completed | canceled | no_show 
    string? Notes )
*/