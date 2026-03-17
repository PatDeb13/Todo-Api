using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogPatience.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogPatience.data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<Todo> Todos { get; set; }
        public DbSet<TodoItem> Todoitems { get; set; }
    }
}