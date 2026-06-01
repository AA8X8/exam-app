using Microsoft.AspNetCore.Mvc;
using ExamApp.Models;

namespace ExamApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private static List<Category> _categories = new()
    {
        new Category { Id = 1, Name = "Electronics" },
        new Category { Id = 2, Name = "Books" }
    };

    [HttpGet]
    public IActionResult GetAll() => Ok(_categories);

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var category = _categories.FirstOrDefault(c => c.Id == id);
        return category == null ? NotFound() : Ok(category);
    }

    [HttpPost]
    public IActionResult Create(Category category)
    {
        category.Id = _categories.Max(c => c.Id) + 1;
        _categories.Add(category);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Category category)
    {
        var existing = _categories.FirstOrDefault(c => c.Id == id);
        if (existing == null) return NotFound();
        existing.Name = category.Name;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var category = _categories.FirstOrDefault(c => c.Id == id);
        if (category == null) return NotFound();
        _categories.Remove(category);
        return NoContent();
    }
}
