using System.ComponentModel.DataAnnotations;

namespace TaskpadderApi.Models;

public class UpdateTodoRequest
{
    [StringLength(100)]
    public string? Title { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public bool? IsCompleted { get; set; }

    public DateTime DueDate { get; set; }
}