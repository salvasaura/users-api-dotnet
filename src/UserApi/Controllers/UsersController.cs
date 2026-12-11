using Microsoft.AspNetCore.Mvc;
using UserApi.Dto;
using UserApi.Repository;

namespace UserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController(IUserRepository repository) : ControllerBase
    {

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<UserResponse>>> GetAll(CancellationToken ct = default)
        {
            return Ok(await repository.GetUsersAsync(ct));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<UserResponse>> GetById(int id, CancellationToken ct = default)
        {
            var user = await repository.GetByIdAsync(id, ct);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<UserResponse>> Create([FromBody] CreateUserRequest req, CancellationToken ct = default)
        {
            var userCreated = await repository.CreateAsync(req, ct);
            return CreatedAtAction(nameof(GetById), new { userCreated.Id }, userCreated);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest req, CancellationToken ct = default)
        {
            return await repository.UpdateAsync(id, req, ct) ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            return await repository.DeleteAsync(id, ct) ? NoContent() : NotFound();
        }

    }
}
