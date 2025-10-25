using Library.Core.DTOs;
using Library.Core.Entities;
using Library.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IGenericRepository<Book> _repo;
    private readonly ILogger<BooksController> _logger;

    public BooksController(IGenericRepository<Book> repo, ILogger<BooksController> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetAll()
        => Ok(await _repo.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Book>> GetById(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity is null ? NotFound() : Ok(entity);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<Book>> Create([FromBody] BookDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var entity = dto.ToEntity();
        await _repo.AddAsync(entity);
        if (await _repo.SaveChangesAsync())
        {
            _logger.LogInformation("Book created: {@Book}", entity);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }
        return BadRequest("Could not save");
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] BookDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) return NotFound();

        entity.Title = dto.Title;
        entity.Author = dto.Author;
        entity.Year = dto.Year;
        entity.Description = dto.Description;

        _repo.Update(entity);
        return await _repo.SaveChangesAsync() ? NoContent() : BadRequest("Could not update");
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) return NotFound();
        _repo.Delete(entity);
        return await _repo.SaveChangesAsync() ? NoContent() : BadRequest("Could not delete");
    }
}
