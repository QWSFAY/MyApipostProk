using Microsoft.AspNetCore.Mvc;

namespace MyApiProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    private static readonly Dictionary<string, string> _users = new()
    {
        { "admin", "123456" },
        { "user1", "password1" },
        { "test", "test123" }
    };

    /// <summary>
    /// 用户登录
    /// </summary>
    [HttpPost]
    public ActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(new { message = "用户名和密码不能为空" });
        }

        if (_users.TryGetValue(request.Username, out var password) && password == request.Password)
        {
            return Ok(new
            {
                success = true,
                message = "登录成功",
                token = $"Bearer_{Guid.NewGuid()}",
                username = request.Username
            });
        }

        return Unauthorized(new { message = "用户名或密码错误" });
    }

    /// <summary>
    /// 获取Token (简化版)
    /// </summary>
    [HttpGet("token")]
    public ActionResult GetToken([FromQuery] string username, [FromQuery] string password)
    {
        if (_users.TryGetValue(username, out var correctPassword) && correctPassword == password)
        {
            return Ok(new
            {
                access_token = $"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.{Guid.NewGuid()}",
                token_type = "Bearer",
                expires_in = 3600
            });
        }

        return Unauthorized(new { message = "无效的凭据" });
    }
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
