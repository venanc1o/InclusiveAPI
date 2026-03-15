using InclusiveCode.API.Data;
using InclusiveCode.API.DTOs;
using InclusiveCode.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InclusiveCode.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<User> _passwordHasher;

    public AuthController(AppDbContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<User>();
    }

    [HttpPost("register")]
    public async Task<ActionResult> Register(RegisterRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Nome))
            return BadRequest(new { message = "Nome é obrigatório." });

        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(new { message = "Email é obrigatório." });

        if (string.IsNullOrWhiteSpace(request.Senha) || request.Senha.Length < 6)
            return BadRequest(new { message = "A senha deve ter pelo menos 6 caracteres." });

        var email = request.Email.Trim().ToLower();

        var userExists = await _context.Users.AnyAsync(u => u.Email == email);
        if (userExists)
            return BadRequest(new { message = "Já existe um usuário com esse email." });

        var user = new User
        {
            Nome = request.Nome.Trim(),
            Email = email
        };

        user.SenhaHash = _passwordHasher.HashPassword(user, request.Senha);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Conta criada com sucesso.",
            user = new
            {
                user.Id,
                user.Nome,
                user.Email
            }
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult> Login(LoginRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Senha))
            return BadRequest(new { message = "Email e senha são obrigatórios." });

        var email = request.Email.Trim().ToLower();

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is null)
            return Unauthorized(new { message = "Email ou senha inválidos." });

        var result = _passwordHasher.VerifyHashedPassword(user, user.SenhaHash, request.Senha);

        if (result == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Email ou senha inválidos." });

        return Ok(new
        {
            message = "Login realizado com sucesso.",
            user = new
            {
                user.Id,
                user.Nome,
                user.Email
            }
        });
    }
    [HttpPost("github-sync")]
    public async Task<ActionResult> GithubSync(GithubSyncRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(new { message = "Email é obrigatório." });

        var email = request.Email.Trim().ToLower();

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is null)
        {
            user = new User
            {
                Nome = string.IsNullOrWhiteSpace(request.Nome) ? "Usuário GitHub" : request.Nome.Trim(),
                Email = email,
                GithubId = request.GithubId,
                AvatarUrl = request.AvatarUrl,
                Provider = "github",
                SenhaHash = string.Empty
            };

            _context.Users.Add(user);
        }
        else
        {
            user.Nome = string.IsNullOrWhiteSpace(request.Nome) ? user.Nome : request.Nome.Trim();
            user.GithubId = request.GithubId ?? user.GithubId;
            user.AvatarUrl = request.AvatarUrl ?? user.AvatarUrl;
            user.Provider = "github";
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Usuário GitHub sincronizado com sucesso.",
            user = new
            {
                user.Id,
                user.Nome,
                user.Email,
                user.GithubId,
                user.AvatarUrl,
                user.Provider
            }
        });
    }
}