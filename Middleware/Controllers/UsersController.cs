using Microsoft.AspNetCore.Mvc;
using Middleware.Models;

namespace Middleware.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    // Dictionary for O(1) lookups by ID (replace with a real data source as needed)
    private static readonly Dictionary<Guid, User> _users = [];

    /// <summary>
    /// Retrieves a paginated list of users.
    /// </summary>
    /// <param name="page">1-based page number (default: 1).</param>
    /// <param name="pageSize">Number of items per page (default: 10, max: 100).</param>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<User>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<IEnumerable<User>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            if (page < 1) page = 1;
            pageSize = Math.Clamp(pageSize, 1, 100);

            var paged = _users.Values
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            Response.Headers.Append("X-Total-Count", _users.Count.ToString());
            Response.Headers.Append("X-Page", page.ToString());
            Response.Headers.Append("X-Page-Size", pageSize.ToString());

            return Ok(paged);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { error = "An unexpected error occurred while retrieving users.", detail = ex.Message });
        }
    }

    /// <summary>Retrieves a specific user by ID.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<User> GetById(Guid id)
    {
        try
        {
            if (!_users.TryGetValue(id, out var user))
                return NotFound(new { error = $"User with ID '{id}' was not found." });

            return Ok(user);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { error = "An unexpected error occurred while retrieving the user.", detail = ex.Message });
        }
    }

    /// <summary>Creates a new user.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(User), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<User> Create([FromBody] User user)
    {
        // [ApiController] automatically returns 400 when ModelState is invalid
        try
        {
            user.Id = Guid.NewGuid();
            _users[user.Id] = user;
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { error = "An unexpected error occurred while creating the user.", detail = ex.Message });
        }
    }

    /// <summary>Updates an existing user by ID.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult Update(Guid id, [FromBody] User updated)
    {
        try
        {
            if (!_users.TryGetValue(id, out var user))
                return NotFound(new { error = $"User with ID '{id}' was not found." });

            user.Name = updated.Name;
            user.Age = updated.Age;
            user.Email = updated.Email;

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { error = "An unexpected error occurred while updating the user.", detail = ex.Message });
        }
    }

    /// <summary>Deletes a user by ID.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult Delete(Guid id)
    {
        try
        {
            if (!_users.Remove(id))
                return NotFound(new { error = $"User with ID '{id}' was not found." });

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { error = "An unexpected error occurred while deleting the user.", detail = ex.Message });
        }
    }
}
