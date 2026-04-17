var builder = WebApplication.CreateBuilder(args);

// 添加控制器服务
builder.Services.AddControllers();

// 配置OpenAPI (Swagger)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

// 配置HTTP请求管道
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// 启用控制器路由
app.MapControllers();

Console.WriteLine("===========================================");
Console.WriteLine("  MyApiProject API 已启动!");
Console.WriteLine("  本地地址: http://localhost:8888");
Console.WriteLine("  Swagger: http://localhost:8888/openapi/v1.json");
Console.WriteLine("===========================================");
Console.WriteLine();
Console.WriteLine("可用接口:");
Console.WriteLine("  GET    /api/info           - 服务器信息");
Console.WriteLine("  GET    /api/info/health    - 健康检查");
Console.WriteLine("  GET    /api/info/welcome   - 欢迎信息");
Console.WriteLine("  GET    /api/users          - 获取所有用户");
Console.WriteLine("  GET    /api/users/{id}     - 获取指定用户");
Console.WriteLine("  GET    /api/users/search/{name}  - 搜索用户");
Console.WriteLine("  POST   /api/users          - 创建用户");
Console.WriteLine("  PUT    /api/users/{id}     - 更新用户");
Console.WriteLine("  DELETE /api/users/{id}     - 删除用户");
Console.WriteLine("  GET    /api/products       - 获取所有产品");
Console.WriteLine("  GET    /api/products/{id}  - 获取指定产品");
Console.WriteLine("  POST   /api/products       - 创建产品");
Console.WriteLine("  POST   /api/products/batch - 批量创建产品");
Console.WriteLine("  PUT    /api/products/{id}  - 更新产品");
Console.WriteLine("  DELETE /api/products/{id}  - 删除产品");
Console.WriteLine("  POST   /api/login          - 用户登录");
Console.WriteLine("  GET    /api/login/token    - 获取Token");
Console.WriteLine("===========================================");

app.Run();
