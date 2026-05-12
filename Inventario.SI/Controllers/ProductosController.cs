using Inventario.BL;
using Inventario.MODEL;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.SI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly GestorInventario _gestor;

        public ProductosController(GestorInventario gestor)
        {
            _gestor = gestor;
        }

        // GET: api/productos
        [HttpGet]
        public ActionResult<IEnumerable<Producto>> Get()
        {
            return Ok(_gestor.ObtenerProductos());
        }

        // GET api/productos/5
        [HttpGet("{id}")]
        public ActionResult<Producto> Get(int id)
        {
            var producto = _gestor.ObtenerProductoPorId(id);

            if (producto == null)
            {
                return NotFound();
            }

            return Ok(producto);
        }

        // POST api/productos
        [HttpPost]
        public ActionResult Post([FromBody] Producto producto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _gestor.AgregarProducto(producto);

            return Ok(producto);
        }

        // PUT api/productos/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Producto producto)
        {
            if (id != producto.Id)
            {
                return BadRequest();
            }

            _gestor.ActualizarProducto(producto);

            return Ok(producto);
        }

        // DELETE api/productos/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _gestor.EliminarProducto(id);

            return Ok();
        }
    }
}
