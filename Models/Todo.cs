using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BlogPatience.Models
{
    public class Todo
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<TodoItem> TodoItems { get; set; } = new List<TodoItem>();
        public bool isActive{get;set;}=true;

    }
    public class TodoItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } 
        public DateTime? DueDate { get; set; }
        public int TodoId { get; set; }
        [JsonIgnore]
        public Todo Todo { get; set; } = null!;
    }

}