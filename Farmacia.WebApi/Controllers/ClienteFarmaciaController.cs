using Farmacia.Share.Model;
using Farmacia.Share.Service;
using Microsoft.AspNetCore.Mvc;

namespace Farmacia.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteFarmaciaController : ControllerBase
    {
        [HttpGet]
        [Route("getclientes")]
        public async Task<ActionResult<List<cClienteFarmacia>>> GetClientes()
        {
            try
            {
                dbConnection db = new dbConnection();
                dsClienteFarmacia ds = new dsClienteFarmacia(db.sqlConnection);
                var lista = await ds.GetClientes();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("agregar")]
        public async Task<ActionResult<string>> Agregar(cClienteFarmacia cli)
        {
            try
            {
                dbConnection db = new dbConnection();
                dsClienteFarmacia ds = new dsClienteFarmacia(db.sqlConnection);
                if (await ds.InsertarCliente(cli))
                    return Ok("Ok");
                return BadRequest();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("actualizar")]
        public async Task<ActionResult<string>> Actualizar(cClienteFarmacia cli)
        {
            try
            {
                dbConnection db = new dbConnection();
                dsClienteFarmacia ds = new dsClienteFarmacia(db.sqlConnection);
                if (await ds.ActualizarCliente(cli))
                    return Ok("Ok");
                return BadRequest();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("eliminar/{identificacion}")]
        public async Task<ActionResult<string>> Eliminar(string identificacion)
        {
            try
            {
                dbConnection db = new dbConnection();
                dsClienteFarmacia ds = new dsClienteFarmacia(db.sqlConnection);
                if (await ds.EliminarCliente(identificacion))
                    return Ok("Ok");
                return BadRequest();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}