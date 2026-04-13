using Identity.API.DTOs;
using Identity.API.Services;
using Identity.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Identity.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly ITokenService _tokenService;

    public AuthController(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        ITokenService tokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        // Check if user already exists
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            return BadRequest(new { message = "User with this email already exists" });
        }

        // Create new user
        var user = new User
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            TenantId = request.TenantId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            EmailConfirmed = true // Auto-confirm for now
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return BadRequest(new { message = "Failed to create user", errors = result.Errors });
        }

        // Generate JWT token
        var token = _tokenService.GenerateToken(user);
        var userRoles = await _userManager.GetRolesAsync(user);

        var response = new AuthResponse
        {
            Token = token,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            UserId = user.Id,
            TenantId = user.TenantId,
            ExpiresAt = DateTime.UtcNow.AddMinutes(60),
            Role = userRoles.FirstOrDefault() ?? string.Empty
        };

        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        // Find user by email
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return Unauthorized(new { message = "Invalid email or password" });
        }

        // Check if user is active
        if (!user.IsActive)
        {
            return Unauthorized(new { message = "User account is inactive" });
        }

        // Verify password
        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        if (!result.Succeeded)
        {
            return Unauthorized(new { message = "Invalid email or password" });
        }

        // Generate JWT token
        var token = _tokenService.GenerateToken(user);
        var userRoles = await _userManager.GetRolesAsync(user);

        var response = new AuthResponse
        {
            Token = token,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            UserId = user.Id,
            TenantId = user.TenantId,
            ExpiresAt = DateTime.UtcNow.AddMinutes(60),
            Role = userRoles.FirstOrDefault() ?? string.Empty
        };

        return Ok(response);
    }

   [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", service = "Identity API", timestamp = DateTime.UtcNow });
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult> GetCurrentUser()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var user = await _userManager.FindByIdAsync(userId);
        
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        var roles = await _userManager.GetRolesAsync(user);

        return Ok(new
        {
            userId = user.Id,
            email = user.Email,
            firstName = user.FirstName,
            lastName = user.LastName,
            fullName = user.FullName,
            tenantId = user.TenantId,
            isActive = user.IsActive,
            roles = roles,
            createdAt = user.CreatedAt
        });
    }
[HttpGet("admin/users")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> GetAllUsers()
    {
        var users = _userManager.Users
            .Select(u => new
            {
                userId = u.Id,
                email = u.Email,
                firstName = u.FirstName,
                lastName = u.LastName,
                fullName = u.FullName,
                isActive = u.IsActive,
                tenantId = u.TenantId,
                createdAt = u.CreatedAt
            })
            .ToList();

        return Ok(new
        {
            totalUsers = users.Count,
            users = users
        });
    }
}