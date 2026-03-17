using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogPatience.data;
using BlogPatience.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogPatience.Service
{
    public interface ITODOService
    {
    Task<TodoResponseDto<Todo>> CreateTodoAsync(TodoRequest todo);
    Task<string>UpdateTodoTitle(int id,UpdateTitleDto dto);
    Task<TodoItemResponseDto>UpdateItem(int id,updateTodoItemDto dto);
    Task <Todo> GetTodoById(int id);
    Task <string> DeleteById(int id);
    Task <string> Restore(int id);

    Task<List< Todo>>GetTodoAsync();
    Task<List< Todo>>GetDeletedTodoAsync();

    }

    public class TODOService :ITODOService
    {
        private readonly AppDbContext _context;
        public TODOService(AppDbContext context)
        {
            _context = context;
            
        }
        public async Task<TodoResponseDto< Todo>> CreateTodoAsync(TodoRequest todo)
        {

            var todoval = new Todo
            {
                Title = todo.Title,
                TodoItems = todo.TodoItems.Select(

                    i => new TodoItem { 
                       Name=i.Name,
                       IsCompleted=i.IsCompleted,
                       TodoId=i.TodoId

                    }).ToList()
            };

            await _context.Todos.AddAsync(todoval);
            _context.SaveChanges();

            var response= new TodoResponseDto
            {
                Title = todoval.Title,
                CreatedAt = todoval.CreatedAt,
                TodoItems = todoval.TodoItems.Select(i => new TodoItemResponseDto
                {
                    Name = i.Name,
                    IsCompleted = i.IsCompleted,
                }).ToList()
            };
            return response;
        }

        public async  Task <string> DeleteById(int id)
        {
            
            var todo=await _context.Todos.FindAsync(id);
            if (todo == null)
            {
                return "Todo does not exist";
            }
            todo.isActive=false;
            await _context.SaveChangesAsync();
            return $"Todo with id {id} has been deleted successfully ";
            
        }

        public async Task<List< Todo>> GetTodoAsync()
        {
            var todos=await _context.Todos.Include(c=>c.TodoItems).Where(c=>c.isActive).ToListAsync();
            return todos;
        }

public async Task<List< Todo>> GetDeletedTodoAsync()
        {
            var todos=await _context.Todos.Include(c=>c.TodoItems).Where(c=>c.isActive==false).ToListAsync();
            return todos;
        }
        public async Task<Todo> GetTodoById(int id)
        {
            var todoval = await _context.Todos.Include(c=>c.TodoItems).FirstOrDefaultAsync(x => x.Id ==id);
            return todoval;
        }

        public async Task<string> UpdateTodoTitle(int id, UpdateTitleDto dto)
        {
            var todo=await _context.Todos.FindAsync(id);
            if(todo==null) return "Todo doesn't exist";
            todo.Title=dto.Title;
            await _context.SaveChangesAsync();
            return todo.Title;
            
        }

        public async Task<string> Restore(int id)
        {
            var todo=await _context.Todos.FindAsync(id);
            if (todo == null)
            {
                return "Todo does not exist";
            }
            todo.isActive=true;
            await _context.SaveChangesAsync();
            return $"Todo with id {id} has been restored successfully ";
            
        }

        public async Task<TodoItemResponseDto> UpdateItem(int id, updateTodoItemDto dto)
        {
            var todo=await _context.Todoitems.FindAsync(id);
            if(todo==null) return null;
            todo.Name=dto.Name;
            todo.IsCompleted=dto.IsCompleted;
            todo.DueDate=dto.DueDate;
            await _context.SaveChangesAsync();
            var response=new TodoItemResponseDto
            {
                Name=dto.Name,
                IsCompleted=dto.IsCompleted,
                DueDate=dto.DueDate
            };
            return response;
        }
    }
}