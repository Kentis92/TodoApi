using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private static List<TodoItem> _items = new();
    private static int _nextId = 1;

    [HttpGet]
    public async Task<ActionResult<List<TodoItem>>> Get()
    {
        return Ok(_items);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItem>> GetById(int id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<TodoItem>> Create(TodoItem item)
    {
        if (string.IsNullOrWhiteSpace(item.Title))
        {
            return BadRequest("Title cannot be empty.");
        }

        item.Id = _nextId++;
        _items.Add(item);

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        _items.Remove(item);

        return NoContent();
    }
}