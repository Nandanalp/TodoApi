using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        // Temporary in-memory list (acts like database)
        private static List<TodoItem> todos = new List<TodoItem>();

        // GET: api/Todo
        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> GetAll()
        {
            return todos;
        }

        // GET: api/Todo/1
        [HttpGet("{id}")]
        public ActionResult<TodoItem> GetById(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                return NotFound();
            }

            return todo;
        }

        // POST: api/Todo
        [HttpPost]
        public ActionResult<TodoItem> Create(TodoItem item)
        {
            item.Id = todos.Count + 1;
            todos.Add(item);

            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }

        // PUT: api/Todo/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, TodoItem updatedItem)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                return NotFound();
            }

            todo.Title = updatedItem.Title;
            todo.IsCompleted = updatedItem.IsCompleted;

            return NoContent();
        }

        // DELETE: api/Todo/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                return NotFound();
            }

            todos.Remove(todo);

            return NoContent();
        }
    }
}