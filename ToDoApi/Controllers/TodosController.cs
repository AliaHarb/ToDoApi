using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Routing;
using System.Reflection.PortableExecutable;
using ToDoApi.Data;
using ToDoApi.Interfaces;
using ToDoApi.Services;
namespace ToDoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private readonly ITodoService todoService;

        public TodosController(ITodoService todoService)
        {
            this.todoService = todoService;
        }
        // ▪ GET /api/todos → return all items(200 OK).

        [HttpGet]
        //[Route]
        public ActionResult<List<TodoItem>> GetAll()
        {
            var items = todoService.GetAll();
            return Ok(items);
        }

        //▪ GET /api/todos/{id} → return item by id; if not found, return 404.
        [HttpGet("{id}")]
        public ActionResult<List<TodoItem>> GetById(int id)
        {
            var existItem = todoService.GetById(id);

            if (existItem==null)
            {
                return NotFound($"Item with ID {id} not found.");
            }
            return Ok(existItem);
        }


        //▪ POST /api/todos → accept JSON with Title and IsComplete(Id will be
        //generated). Return the created item with 201 Created and
        //a Location header pointing to api/todos/{id}.
        [HttpPost]
        public async Task<ActionResult<TodoItem>> Create(TodoItem item)
        {
           
            var createdItem = await todoService.Add(item);
            return CreatedAtAction(nameof(GetById), new { id = createdItem.Id }, createdItem);
        }




    }
}
