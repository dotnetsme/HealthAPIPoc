using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthPoc.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly TodoDbContext _context;
    public TodosController(TodoDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Todo>>> Get() => await _context.Todos.ToListAsync();

    [HttpPost]
    public async Task<ActionResult<Todo>> Post(Todo todo)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            _context.Todos.Add(todo);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = todo.Id }, todo);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Failed to create todo: {ex.Message}");
        }
    }
}