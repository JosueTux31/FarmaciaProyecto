using Farmacia.Share.Model;
using Farmacia.Share.Service;
using Microsoft.AspNetCore.Mvc;

namespace Farmacia.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteMedicamentoController : ControllerBase
    {
        [HttpGet]
        [Route("get")]
        public async Task<ActionResult<List<cClienteMedicamento>>> GetClienteMedicamentos()
        {
            try
            {
                dbConnection db = new dbConnection();
                dsClienteMedicamento ds = new dsClienteMedicamento(db.sqlConnection);
                var lista = await ds.GetClienteMedicamentos();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("agregar")]
        public async Task<ActionResult<string>> Agregar(cClienteMedicamento cm)
        {
            try
            {
                dbConnection db = new dbConnection();
                dsClienteMedicamento ds = new dsClienteMedicamento(db.sqlConnection);
                if (await ds.InsertarClienteMedicamento(cm))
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
        public async Task<ActionResult<string>> Actualizar(cClienteMedicamento cm)
        {
            try
            {
                dbConnection db = new dbConnection();
                dsClienteMedicamento ds = new dsClienteMedicamento(db.sqlConnection);
                if (await ds.ActualizarClienteMedicamento(cm))
                    return Ok("Ok");
                return BadRequest();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("eliminar/{identificacion}/{idMedicamento}")]
        public async Task<ActionResult<string>> Eliminar(string identificacion, int idMedicamento)
        {
            try
            {
                dbConnection db = new dbConnection();
                dsClienteMedicamento ds = new dsClienteMedicamento(db.sqlConnection);
                if (await ds.EliminarClienteMedicamento(identificacion, idMedicamento))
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