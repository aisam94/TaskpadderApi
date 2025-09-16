using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskpadderApi.Models.Entities
{
    public class TodoItem
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("reference_id")]
        public int ReferenceId { get; set; }

        [Column("todo_list_id")]
        public int TodoListId { get; set; }

        [Column("title")]
        public required string Title { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("is_completed")]
        public bool IsCompleted { get; set; }

        [Column("is_archived")]
        public bool IsArchived { get; set; }

        [Column("is_pinned")]
        public bool IsPinned { get; set; }

        [Column("is_deleted")]
        public bool IsDeleted { get; set; }

        [Column("priority")]
        public string? Priority { get; set; }

        [Column("tags")]
        public string? Tags { get; set; }

        [Column("due_date")]
        public DateTime? DueDate { get; set; }

        [Column("created_at")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_at")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime? UpdatedAt { get; set; }

        [Column("deleted_at")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime? DeletedAt { get; set; }

        public TodoItem()
        {
            IsCompleted = false;
        }
    }
}