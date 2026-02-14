using System.ComponentModel.DataAnnotations;
namespace TodoListApi.Models
{
    public class Todo
    {
        [Key]
        public Guid Id {get; set;}

        [Required]
        public string Title {get; set;} = string.Empty;
        public bool IsCompleted {get; set;}

        public DateTime CreatedAt {get; set;} = DateTime.Now;
    }
}


