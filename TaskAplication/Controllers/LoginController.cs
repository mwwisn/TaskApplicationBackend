using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;
using System.ComponentModel.DataAnnotations;
using TaskAplication.Models;
using TaskAplication.Repository;
using TaskAplication.Services;

[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly JwtServices _jwtService;

    public LoginController(IUserRepository userRepository, JwtServices jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginModel login)
    {
        var user = _userRepository.GetByUsername(login.Username);

        if (user == null || user.Password != login.Password)
            return Unauthorized();

        var token = _jwtService.GenerateToken(user);
        return Ok(new { token });
    }
    [HttpPost("CreateUser")]
    public IActionResult Register([FromBody] RegisterModel model)
    {
        var exsistinguser = _userRepository.GetByUsername(model.Username);
        if(exsistinguser != null)
        {
            return BadRequest("User already exsists");
        }
        var newUser = new User
        {
            Username = model.Username,
            Password = model.Password

        };
        _userRepository.Add(newUser);
        return Ok("User created");
    }
}