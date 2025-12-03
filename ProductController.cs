using Microsoft.AspNetCore.Mvc;
using Webshop.Model;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static List<Category> categories = new();
    private static List<Product> products = new();

    [HttpGet]
    public IEnumerable<Product> GetAll() => products;

    [HttpGet("filter")]
    public IEnumerable<Product> Filter([FromQuery] decimal minPrice) =>
        products.Where(p => p.Ar > minPrice);

    [HttpGet("/api/categories/{id}/products")]
    public IEnumerable<Product> GetByCategory(int id) =>
        products.Where(p => p.KategoriaId == id);

    [HttpPost("/api/categories")]
    public ActionResult<Category> CreateCategory(Category category)
    {
        category.Id = categories.Count + 1;
        categories.Add(category);
        return category;
    }
}

