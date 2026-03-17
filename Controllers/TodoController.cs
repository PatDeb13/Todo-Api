using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogPatience.Models;
using BlogPatience.Service;
using Microsoft.AspNetCore.Mvc;

namespace BlogPatience.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly ITODOService _service;

        public TodoController(ITODOService service)
    {
            _service = service;
        }
      
        [HttpPost]

        public async Task <IActionResult> CreateNoteAsync(TodoRequest todo)
        {
            if (todo == null)
            {
                return BadRequest();
            }
            var response = await _service.CreateTodoAsync(todo);
            return Ok(response);
            
            
        }
        [HttpGet("{id}")]

        public async Task <IActionResult> GetTodoById(int id)
        {
            var response = await _service.GetTodoById(id);
            if (response ==null)
            {
                return NotFound(new{message="Todo not found"});
                
            }
            return Ok(response);

        }
        [HttpPatch("{id}/title")]
        public async Task<IActionResult> UpdateTitle(int id,UpdateTitleDto dto)
        {
            var response=await _service.UpdateTodoTitle(id,dto);
            return Ok(response);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var response = await _service.DeleteById(id);
            return Ok(response);
        }
         [HttpPut("{id}/item")]
        public async Task<IActionResult> UpdateItem(int id,[FromBody] updateTodoItemDto dto)
        {
            if (dto == null)
            {
                return BadRequest();
            }
            var response = await _service.UpdateItem(id,dto);
            return Ok(response);
        }
        [HttpPatch("{id}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            var response = await _service.Restore(id);
            return Ok(response);
        }

        [HttpGet]

        public async Task <IActionResult> GetTodos()
        {
            var response = await _service.GetTodoAsync();
            
            return Ok(response);

        }
        [HttpGet]

        public async Task <IActionResult> GetDeletedTodos()
        {
            var response = await _service.GetDeletedTodoAsync();
            
            return Ok(response);

        }
        
    }
}