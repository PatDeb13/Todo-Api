using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlogPatience.Models
{
    public class TodoResponseDto <T>
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<TodoItemResponseDto> TodoItems { get; set; } = new List<TodoItemResponseDto>();
        
    }

    public class TodoDetails
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<TodoItemResponseDto> TodoItems { get; set; } = new List<TodoItemResponseDto>();
        
    }
    public class TodoItemResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } 
        public DateTime DueDate { get; set; }
    }
    public class updateTodoItemDto
    {
          public string Name { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } 
        public DateTime DueDate { get; set; } 
    }
    public class TodoRequest
    {
        public string Title{get; set;}="No Title";
        public List<TodoItemRequest> TodoItems { get; set; }
    }
     public class TodoItemRequest
    {
        public string Name {get; set;}
        public bool IsCompleted { get; set; } = false;
        public int TodoId {get; set;}

    }
    public class UpdateTitleDto
    {
        public string Title {get; set;}
    }
    public class UpdateStatus
    {
        public bool isActive {get; set;}
    }
}

