using Microsoft.AspNetCore.Mvc;

namespace MyApiProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InfoController : ControllerBase
{
    /// <summary>
    /// 获取服务器信息
    /// </summary>
    [HttpGet]
    public ActionResult GetServerInfo()
    {
        return Ok(new
        {
            server = "ASP.NET Core",
            version = "8.0",
            runtime = Environment.Version.ToString(),
            machine_name = Environment.MachineName,
            current_time = DateTime.Now,
            timezone = TimeZoneInfo.Local.DisplayName
        });
    }

    /// <summary>
    /// 健康检查
    /// </summary>
    [HttpGet("health")]
    public ActionResult HealthCheck()
    {
        return Ok(new
        {
            status = "healthy",
            timestamp = DateTime.Now
        });
    }

    /// <summary>
    /// 欢迎信息
    /// </summary>
    [HttpGet("welcome")]
    public ActionResult Welcome()
    {
        return Ok(new
        {
            message = "欢迎使用 MyApiProject API",
            version = "1.0.0",
            endpoints = new
            {
                users = "/api/users",
                products = "/api/products",
                login = "/api/login",
                info = "/api/info"
            }
        });
    }
}
