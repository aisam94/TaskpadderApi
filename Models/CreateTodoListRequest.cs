using System.ComponentModel.DataAnnotations;

namespace TaskpadderApi.Models;

public class CreateTodoListRequest
{
    [Required]
    [StringLength(100)]
    public required string Title { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }
}