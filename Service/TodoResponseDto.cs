using BlogPatience.Models;

namespace BlogPatience.Service
{
    internal class TodoResponseDto : TodoResponseDto<Todo>
    {
        public string Title { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<TodoItemResponseDto> TodoItems { get; set; }
    }
}