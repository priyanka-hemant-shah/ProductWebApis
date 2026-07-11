using Microsoft.AspNetCore.Mvc;

[Route("api/products")]
[ApiController]

public class ProductController : ControllerBase
{
    private static List<Product> products = new List<Product>();

    // GET: api/products
    [HttpGet]
    public ActionResult<List<Product>> GetAll() => products;

    // GET product by id
    [HttpGet("{id}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        return product != null ? Ok(product) : NotFound();
    }

    // POST product
    [HttpPost]
    public ActionResult<Product> Create(Product newProduct)
    {
        newProduct.Id = products.Count + 1;
        products.Add(newProduct);
        return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, newProduct);
    }

    // Update product
    [HttpPut("{id}")]
    public ActionResult Update(int id, Product updatedProduct)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product == null) return NotFound();

        product.Name = updatedProduct.Name;
        return Ok(product);
    }

    // Delete product
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product == null) return NotFound();
        
        products.Remove(product);
        return NoContent();
    }

}