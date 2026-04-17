using Microsoft.AspNetCore.Mvc;
using MyApiProject.Models;

namespace MyApiProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly FileStorage<Product> _storage = new(
        "products.json",
        p => p.Id,
        (p, id) => p.Id = id
    );

    // 初始化示例数据（文件不存在时）
    static ProductsController()
    {
        if (_storage.GetAll().Count == 0)
        {
            _storage.Add(new Product { Name = "iPhone 15", Price = 6999, Category = "手机", InStock = true });
            _storage.Add(new Product { Name = "MacBook Pro", Price = 12999, Category = "电脑", InStock = true });
            _storage.Add(new Product { Name = "AirPods", Price = 1299, Category = "配件", InStock = false });
        }
    }

    /// <summary>
    /// 获取所有产品
    /// </summary>
    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetProducts()
    {
        return Ok(_storage.GetAll());
    }

    /// <summary>
    /// 根据ID获取产品
    /// </summary>
    [HttpGet("{id}")]
    public ActionResult<Product> GetProduct(int id)
    {
        var product = _storage.GetById(id);
        if (product == null)
            return NotFound(new { message = $"产品ID {id} 不存在" });
        return Ok(product);
    }

    /// <summary>
    /// 根据分类筛选产品
    /// </summary>
    [HttpGet("category/{category}")]
    public ActionResult<IEnumerable<Product>> GetProductsByCategory(string category)
    {
        var products = _storage.Where(p => p.Category == category);
        return Ok(products);
    }

    /// <summary>
    /// 查询有库存的产品
    /// </summary>
    [HttpGet("inStock/{inStock}")]
    public ActionResult<IEnumerable<Product>> GetProductsInStock(bool inStock)
    {
        var products = _storage.Where(p => p.InStock == inStock);
        return Ok(products);
    }

    /// <summary>
    /// 创建产品
    /// </summary>
    [HttpPost]
    public ActionResult<Product> CreateProduct([FromBody] Product product)
    {
        if (string.IsNullOrEmpty(product.Name))
            return BadRequest(new { message = "产品名称不能为空" });

        _storage.Add(product);
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    /// <summary>
    /// 批量创建产品
    /// </summary>
    [HttpPost("batch")]
    public ActionResult<IEnumerable<Product>> CreateProducts([FromBody] List<Product> products)
    {
        foreach (var product in products)
        {
            _storage.Add(product);
        }
        return Ok(products);
    }

    /// <summary>
    /// 更新产品
    /// </summary>
    [HttpPut("{id}")]
    public ActionResult<Product> UpdateProduct(int id, [FromBody] Product updatedProduct)
    {
        if (!_storage.Update(id, product =>
        {
            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.Category = updatedProduct.Category;
            product.InStock = updatedProduct.InStock;
        }))
            return NotFound(new { message = $"产品ID {id} 不存在" });

        return Ok(_storage.GetById(id));
    }

    /// <summary>
    /// 删除产品
    /// </summary>
    [HttpDelete("{id}")]
    public ActionResult DeleteProduct(int id)
    {
        var product = _storage.GetById(id);
        if (product == null)
            return NotFound(new { message = $"产品ID {id} 不存在" });

        _storage.Delete(id);
        return Ok(new { message = $"产品 {product.Name} 已删除" });
    }
}
