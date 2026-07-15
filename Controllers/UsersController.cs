using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Data.Master.Admin_Module;
using server.Models.Users;
using server.Services;
using System.Security.Claims;

namespace server.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;

    public UsersController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetUsers()
    {
        var users = await _dbContext.Users
            .AsNoTracking()
            .OrderBy(user => user.UserId)
            .Select(user => ToResponse(user))
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserResponse>> GetUser(int id)
    {
        var user = await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == id);
        if (user is null)
        {
            return NotFound();
        }

        return Ok(ToResponse(user));
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<UserResponse>> CreateUser(CreateUserRequest request)
    {
        if (await _dbContext.Users.AnyAsync(u => u.UserName == request.UserName))
        {
            return Conflict(new { message = "Username already exists." });
        }

        var userName = User.Identity?.Name ?? request.UserName;
        var user = new Users
        {
            UserName = request.UserName,
            UserPassword = PasswordService.Hash(request.Password),
            PhoneNumber = request.PhoneNumber,
            IsActive = request.IsActive,
            CreatedBy = userName,
            CreatedDate = DateTime.UtcNow
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUser), new { id = user.UserId }, ToResponse(user));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<UserResponse>> UpdateUser(int id, UpdateUserRequest request)
    {
        var user = await _dbContext.Users.FindAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (await _dbContext.Users.AnyAsync(u => u.UserId != id && u.UserName == request.UserName))
        {
            return Conflict(new { message = "Username already exists." });
        }

        user.UserName = request.UserName;
        user.PhoneNumber = request.PhoneNumber;
        user.IsActive = request.IsActive;
        user.ModifiedBy = User.FindFirstValue(ClaimTypes.Name) ?? User.Identity?.Name;
        user.ModifiedDate = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();

        return Ok(ToResponse(user));
    }

    [HttpPut("{id:int}/password")]
    public async Task<IActionResult> ChangePassword(int id, ChangePasswordRequest request)
    {
        var user = await _dbContext.Users.FindAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        user.UserPassword = PasswordService.Hash(request.Password);
        user.ModifiedBy = User.FindFirstValue(ClaimTypes.Name) ?? User.Identity?.Name;
        user.ModifiedDate = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _dbContext.Users.FindAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        _dbContext.Users.Remove(user);
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }

    private static UserResponse ToResponse(Users user)
    {
        return new UserResponse
        {
            UserId = user.UserId,
            UserName = user.UserName,
            PhoneNumber = user.PhoneNumber,
            IsActive = user.IsActive,
            CreatedBy = user.CreatedBy,
            CreatedDate = user.CreatedDate,
            ModifiedBy = user.ModifiedBy,
            ModifiedDate = user.ModifiedDate
        };
    }
}
