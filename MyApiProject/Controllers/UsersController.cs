using Microsoft.AspNetCore.Mvc;
using MyApiProject.Models;

namespace MyApiProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static readonly FileStorage<User> _storage = new(
        "users.json",
        u => u.Id,
        (u, id) => u.Id = id
    );

    // 初始化示例数据
    static UsersController()
    {
        if (_storage.GetAll().Count == 0)
        {
            _storage.Add(new User { Name = "张三", Email = "zhangsan@example.com", Age = 25 });
            _storage.Add(new User { Name = "李四", Email = "lisi@example.com", Age = 30 });
            _storage.Add(new User { Name = "王五", Email = "wangwu@example.com", Age = 28 });
        }
    }

    /// <summary>
    /// 获取所有用户
    /// </summary>
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetUsers()
    {
        return Ok(_storage.GetAll());
    }

    /// <summary>
    /// 根据ID获取用户
    /// </summary>
    [HttpGet("{id}")]
    public ActionResult<User> GetUser(int id)
    {
        var user = _storage.GetById(id);
        if (user == null)
            return NotFound(new { message = $"用户ID {id} 不存在" });
        return Ok(user);
    }

    /// <summary>
    /// 根据名称搜索用户
    /// </summary>
    [HttpGet("search/{name}")]
    public ActionResult<IEnumerable<User>> SearchUsers(string name)
    {
        var users = _storage.Where(u => u.Name.Contains(name));
        return Ok(users);
    }

    /// <summary>
    /// 创建新用户
    /// </summary>
    [HttpPost]
    public ActionResult<User> CreateUser([FromBody] User user)
    {
        if (string.IsNullOrEmpty(user.Name))
            return BadRequest(new { message = "用户名不能为空" });

        user.CreatedAt = DateTime.Now;
        _storage.Add(user);

        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    /// <summary>
    /// 更新用户
    /// </summary>
    [HttpPut("{id}")]
    public ActionResult<User> UpdateUser(int id, [FromBody] User updatedUser)
    {
        if (!_storage.Update(id, user =>
        {
            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            user.Age = updatedUser.Age;
        }))
            return NotFound(new { message = $"用户ID {id} 不存在" });

        return Ok(_storage.GetById(id));
    }

    /// <summary>
    /// 删除用户
    /// </summary>
    [HttpDelete("{id}")]
    public ActionResult DeleteUser(int id)
    {
        var user = _storage.GetById(id);
        if (user == null)
            return NotFound(new { message = $"用户ID {id} 不存在" });

        _storage.Delete(id);
        return Ok(new { message = $"用户 {user.Name} 已删除" });
    }
}
