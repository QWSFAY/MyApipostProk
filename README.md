# ApiPost 测试指南 - C# Web API 完整教程

---

## 📁 项目文件详解

### 项目结构

```
MyApiProject/
├── MyApiProject.csproj              # 项目配置文件
├── Program.cs                        # 程序入口点
├── appsettings.json                  # 应用配置文件
├── Properties/
│   └── launchSettings.json           # 启动配置
├── Controllers/                      # 控制器层
│   ├── UsersController.cs            # 用户接口
│   ├── ProductsController.cs          # 产品接口
│   ├── LoginController.cs            # 登录接口
│   └── InfoController.cs             # 信息接口
└── Models/                           # 数据模型层
    ├── User.cs                       # 用户模型
    └── Product.cs                    # 产品模型
```

---

### 📄 每个文件的作用

#### 1️⃣ `MyApiProject.csproj` - 项目配置

**作用**: 定义项目元数据、依赖包、编译选项

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>      <!-- 目标框架 -->
    <Nullable>enable</Nullable>                      <!-- 启用可空类型 -->
    <ImplicitUsings>enable</ImplicitUsings>          <!-- 启用隐式using -->
  </PropertyGroup>
</Project>
```

**关键点**:
- `Sdk="Microsoft.NET.Sdk.Web"` 表示这是一个 Web API 项目
- 定义了需要引用的 .NET 版本
- 控制编译和发布选项

---

#### 2️⃣ `Program.cs` - 程序入口

**作用**: 配置服务、配置中间件、启动应用

```csharp
var builder = WebApplication.CreateBuilder(args);

// 添加控制器服务 - 启用 MVC 控制器
builder.Services.AddControllers();

// 配置 OpenAPI/Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

// 配置 HTTP 管道
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// 启用控制器路由
app.MapControllers();

// 启动应用
app.Run();
```

**执行流程**:
1. `CreateBuilder()` 创建 Web 应用构建器
2. `AddControllers()` 注册控制器服务
3. `Build()` 构建应用实例
4. `MapControllers()` 映射控制器路由
5. `Run()` 启动监听

---

#### 3️⃣ `appsettings.json` - 应用配置

**作用**: 存储应用配置（数据库连接、日志级别等）

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "Kestrel": {
    "Endpoints": {
      "Http": {
        "Url": "http://0.0.0.0:8888"
      }
    }
  }
}
```

**关键配置**:
- `Kestrel.Endpoints.Http.Url` - API 监听地址
- `Logging` - 日志级别配置
- `AllowedHosts` - 允许访问的主机

---

#### 4️⃣ `Properties/launchSettings.json` - 启动配置

**作用**: 定义开发时的启动行为

```json
{
  "profiles": {
    "http": {
      "commandName": "Project",
      "launchBrowser": false,
      "applicationUrl": "http://localhost:8888",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

---

#### 5️⃣ `Models/` - 数据模型层

**作用**: 定义数据结构，对应数据库表或JSON

**User.cs**:
```csharp
namespace MyApiProject.Models;

public class User
{
    public int Id { get; set; }           // 主键
    public string Name { get; set; }       // 用户名
    public string Email { get; set; }      // 邮箱
    public int Age { get; set; }           // 年龄
    public DateTime CreatedAt { get; set; } // 创建时间
}
```

**Product.cs**:
```csharp
namespace MyApiProject.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }       // 产品名称
    public decimal Price { get; set; }     // 价格
    public string Category { get; set; }   // 分类
    public bool InStock { get; set; }      // 是否有库存
}
```

---

#### 6️⃣ `Controllers/` - 控制器层

**作用**: 处理 HTTP 请求，返回响应

**命名规范**:
- 文件名以 `Controller` 结尾
- 类名去掉 `Controller` 后缀就是路由名
- `UsersController` → 路由 `/api/users`

**InfoController.cs** (基础示例):
```csharp
[ApiController]                              // 标记为 API 控制器
[Route("api/[controller]")]                   // 路由模板
public class InfoController : ControllerBase  // 继承 ControllerBase
{
    [HttpGet]                                 // GET 请求
    public ActionResult GetServerInfo()
    {
        return Ok(new { server = "ASP.NET Core" });
    }
}
```

---

## 🔨 开发流程详解

### 标准开发流程

```
┌─────────────────────────────────────────────────────────┐
│  第1步: 创建项目                                          │
│  dotnet new webapi -n MyApiProject --no-https           │
└─────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────┐
│  第2步: 定义数据模型 (Models/)                             │
│  - 创建实体类                                              │
│  - 定义属性                                                │
│  - 设置数据类型                                            │
└─────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────┐
│  第3步: 创建控制器 (Controllers/)                         │
│  - 命名控制器                                             │
│  - 定义路由                                               │
│  - 实现 CRUD 方法                                         │
└─────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────┐
│  第4步: 配置服务 (Program.cs)                             │
│  - 注册控制器                                             │
│  - 配置中间件                                             │
│  - 设置跨域、CORS 等                                      │
└─────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────┐
│  第5步: 运行测试                                          │
│  - dotnet run                                           │
│  - ApiPost 测试接口                                       │
└─────────────────────────────────────────────────────────┘
```

---

### 从零开发示例

假设你要创建一个"图书管理API"：

#### 第1步: 创建模型

新建 `Models/Book.cs`:

```csharp
namespace MyApiProject.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }    // 书名
    public string Author { get; set; }   // 作者
    public decimal Price { get; set; }   // 价格
    public string ISBN { get; set; }     // ISBN编号
}
```

#### 第2步: 创建控制器

新建 `Controllers/BooksController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using MyApiProject.Models;

namespace MyApiProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private static List<Book> _books = new List<Book>
    {
        new Book { Id = 1, Title = "C#高级编程", Author = "张三", Price = 99, ISBN = "978-7-111-1" }
    };

    // GET /api/books
    [HttpGet]
    public ActionResult<IEnumerable<Book>> GetBooks()
    {
        return Ok(_books);
    }

    // GET /api/books/1
    [HttpGet("{id}")]
    public ActionResult<Book> GetBook(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book == null)
            return NotFound();
        return Ok(book);
    }

    // POST /api/books
    [HttpPost]
    public ActionResult<Book> CreateBook([FromBody] Book book)
    {
        book.Id = _books.Max(b => b.Id) + 1;
        _books.Add(book);
        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
    }

    // PUT /api/books/1
    [HttpPut("{id}")]
    public ActionResult<Book> UpdateBook(int id, [FromBody] Book updated)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book == null)
            return NotFound();

        book.Title = updated.Title;
        book.Author = updated.Author;
        book.Price = updated.Price;
        book.ISBN = updated.ISBN;
        
        return Ok(book);
    }

    // DELETE /api/books/1
    [HttpDelete("{id}")]
    public ActionResult DeleteBook(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book == null)
            return NotFound();

        _books.Remove(book);
        return Ok(new { message = "删除成功" });
    }
}
```

#### 第3步: 注册控制器

`Program.cs` 默认已启用控制器，无需修改。

#### 第4步: 运行测试

```bash
dotnet run
# 访问 http://localhost:8888/api/books
```

---

## 🎯 ApiPost 测试接口

### 接口清单

#### Info 信息接口

| 方法 | URL | 说明 |
|:----:|-----|------|
| GET | `http://localhost:8888/api/info` | 服务器信息 |
| GET | `http://localhost:8888/api/info/health` | 健康检查 |
| GET | `http://localhost:8888/api/info/welcome` | 欢迎信息 |

---

#### Users 用户接口

| 方法 | URL | 说明 | Body |
|:----:|-----|------|------|
| GET | `/api/users` | 获取所有用户 | - |
| GET | `/api/users/1` | 获取指定用户 | - |
| GET | `/api/users/search/张` | 搜索用户 | - |
| POST | `/api/users` | 创建用户 | JSON |
| PUT | `/api/users/1` | 更新用户 | JSON |
| DELETE | `/api/users/1` | 删除用户 | - |

---

#### Products 产品接口

| 方法 | URL | 说明 | Body |
|:----:|-----|------|------|
| GET | `/api/products` | 获取所有产品 | - |
| GET | `/api/products/1` | 获取指定产品 | - |
| GET | `/api/products/category/手机` | 按分类筛选 | - |
| GET | `/api/products/inStock/true` | 查询有库存产品 | - |
| POST | `/api/products` | 创建产品 | JSON |
| POST | `/api/products/batch` | 批量创建 | JSON数组 |
| PUT | `/api/products/1` | 更新产品 | JSON |
| DELETE | `/api/products/1` | 删除产品 | - |

---

#### Login 登录接口

| 方法 | URL | 说明 | Body |
|:----:|-----|------|------|
| POST | `/api/login` | 用户登录 | JSON |
| GET | `/api/login/token` | 获取Token | Query参数 |

---

## 📝 ApiPost 实战操作

### 1. GET 请求 - 查询所有

```
ApiPost设置:
  方法: GET
  URL: http://localhost:8888/api/users
  Headers: (留空)
  
响应:
  HTTP 200 OK
  [
    {"id":1,"name":"张三","email":"zhangsan@example.com","age":25},
    {"id":2,"name":"李四","email":"lisi@example.com","age":30}
  ]
```

### 2. GET 请求 - 查询单个

```
方法: GET
URL: http://localhost:8888/api/users/1

响应:
  {"id":1,"name":"张三","email":"zhangsan@example.com","age":25}
```

### 3. GET 请求 - 搜索/筛选

```
# 路径参数
方法: GET
URL: http://localhost:8888/api/users/search/张

# Query参数
方法: GET
URL: http://localhost:8888/api/products/category/手机

# 布尔筛选
方法: GET
URL: http://localhost:8888/api/products/inStock/true
```

### 4. POST 请求 - 创建资源

```
方法: POST
URL: http://localhost:8888/api/users

Headers:
  Content-Type: application/json

Body (raw, JSON):
{
  "name": "赵六",
  "email": "zhaoliu@example.com",
  "age": 22
}

响应:
  HTTP 201 Created
  {"id":4,"name":"赵六","email":"zhaoliu@example.com","age":22,"createdAt":"2026-04-17..."}
```

### 5. POST 请求 - 批量创建

```
方法: POST
URL: http://localhost:8888/api/products/batch

Headers:
  Content-Type: application/json

Body:
[
  {"name":"iPad","price":5999,"category":"平板","inStock":true},
  {"name":"Watch","price":2999,"category":"手表","inStock":true}
]

响应:
  HTTP 200 OK
  [
    {"id":4,"name":"iPad","price":5999,"category":"平板","inStock":true},
    {"id":5,"name":"Watch","price":2999,"category":"手表","inStock":true}
  ]
```

### 6. PUT 请求 - 更新资源

```
方法: PUT
URL: http://localhost:8888/api/users/1

Headers:
  Content-Type: application/json

Body:
{
  "name": "张三(已修改)",
  "email": "zhangsan_new@example.com",
  "age": 26
}

响应:
  {"id":1,"name":"张三(已修改)","email":"zhangsan_new@example.com","age":26}
```

### 7. DELETE 请求 - 删除资源

```
方法: DELETE
URL: http://localhost:8888/api/users/1

响应:
  HTTP 200 OK
  {"message":"用户 张三(已修改) 已删除"}
```

### 8. POST 请求 - 登录

```
方法: POST
URL: http://localhost:8888/api/login

Headers:
  Content-Type: application/json

Body:
{
  "username": "admin",
  "password": "123456"
}

响应成功:
  {"success":true,"message":"登录成功","token":"Bearer_xxx","username":"admin"}

响应失败:
  HTTP 401 Unauthorized
  {"message":"用户名或密码错误"}
```

---

## 🔐 测试账号

| 用户名 | 密码 |
|--------|------|
| admin | 123456 |
| user1 | password1 |
| test | test123 |

---

## 📝 ApiPost 进阶功能

### 环境变量

```
1. ApiPost 创建环境: dev
2. 添加变量:
   BaseUrl = http://localhost:8888
   
3. 请求中使用:
   {{BaseUrl}}/api/users
```

### 断言测试

```javascript
// 验证状态码
pm.test("状态码200", function() {
    pm.response.to.have.status(200);
});

// 验证返回类型
pm.test("返回数组", function() {
    pm.expect(pm.response.json()).to.be.an('array');
});

// 验证字段值
pm.test("用户存在", function() {
    var data = pm.response.json();
    pm.expect(data[0].name).to.eql("张三");
});

// 验证数量
pm.test("至少3个用户", function() {
    var data = pm.response.json();
    pm.expect(data.length).to.be.at.least(3);
});
```

---

## ❌ 常见错误排查

| HTTP状态码 | 含义 | 常见原因 | 解决方法 |
|------------|------|----------|----------|
| 200 | 成功 | - | - |
| 201 | 已创建 | POST成功 | - |
| 400 | 请求错误 | JSON格式错误 | 检查Body格式 |
| 401 | 未授权 | 登录失败 | 检查账号密码 |
| 404 | 未找到 | URL错误 | 检查路由 |
| 415 | 不支持 | 缺少Content-Type | 添加Header |
| 500 | 服务器错误 | 代码异常 | 检查后端日志 |

---

## 🔧 常用命令

```bash
# 创建项目
dotnet new webapi -n 项目名 --no-https

# 运行项目
dotnet run

# 热重载开发
dotnet watch run

# 生成DLL
dotnet build

# 清理重建
dotnet clean && dotnet build

# 添加控制器
# 手动创建 Controllers/xxxController.cs
```

---

## 📚 学习路径

```
第1阶段: 基础
├─ 理解项目结构
├─ 创建第一个Controller
├─ 实现GET接口
└─ 用ApiPost测试

第2阶段: CRUD
├─ 实现POST接口 (创建)
├─ 实现PUT接口 (更新)
├─ 实现DELETE接口 (删除)
└─ 完整CRUD流程测试

第3阶段: 进阶
├─ 路由参数 (/{id})
├─ Query参数 (?name=xxx)
├─ 请求头 (Headers)
├─ 请求体 (Body/JSON)
└─ 批量操作

第4阶段: 项目实战
├─ 设计数据模型
├─ 实现业务逻辑
├─ 添加数据验证
├─ 错误处理
└─ ApiPost自动化测试
```
