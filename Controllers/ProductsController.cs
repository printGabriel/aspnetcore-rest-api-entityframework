using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project2026.Data;
using Project2026.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;

namespace Project2026.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        //Preciso do contexto para atuar em uma controller, então injeto ele via construtor:
        private readonly ApiDbContext _context;
        public ProductsController(ApiDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            if (_context.Product == null)
                return NotFound();

            return await _context.Product.ToListAsync();
        }

        [AllowAnonymous]
        //[EnableCors("Production")]
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<Product>> Get(int id)
        {
            if (_context.Product == null)
                return NotFound();

            Product? product = await _context.Product.FindAsync(id);

            if (product == null)
                return NotFound();

            return product;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Product>> Post(Product product)
        {
            if (_context.Product == null)
                return Problem("Erro ao criar um produto, contate o suporte!");

            if (!ModelState.IsValid)
                return ValidationProblem(new ValidationProblemDetails(ModelState)
                {
                    Title = "Foram encontrados um ou mais erros de validação."
                });

            _context.Product.Add(product);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Product>> Put(int id, Product product)
        {
            if (id != product.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            _context.Entry(product).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException) // Usado para tratar o caso de concorrência, ou seja, quando um recurso é modificado por mais de um usuário ao mesmo tempo.
            {
                if (!ProductExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<Product>> Delete(int id)
        {
            if (_context.Product == null)
                return NotFound();

            Product product = await _context.Product.FindAsync(id);

            if (product == null)
                return NotFound();

            _context.Product.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductExists(int id)
        {
            return (_context.Product?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
