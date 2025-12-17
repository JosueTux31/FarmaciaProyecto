using Farmacia.Share.Model;
using Farmacia.Share.Service;
using Microsoft.AspNetCore.Mvc;

namespace Farmacia.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicamentoController : ControllerBase
    {
        [HttpGet]
        [Route("getmedicamentos")]
        public async Task<ActionResult<List<cMedicamento>>> GetMedicamentos()
        {
            try
            {
                dbConnection db = new dbConnection();
                dsMedicamento ds = new dsMedicamento(db.sqlConnection);
                var lista = await ds.GetMedicamentos();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("agregar")]
        public async Task<ActionResult<string>> Agregar(cMedicamento med)
        {
            try
            {
                dbConnection db = new dbConnection();
                dsMedicamento ds = new dsMedicamento(db.sqlConnection);
                if (await ds.InsertarMedicamento(med))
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
        public async Task<ActionResult<string>> Actualizar(cMedicamento med)
        {
            try
            {
                dbConnection db = new dbConnection();
                dsMedicamento ds = new dsMedicamento(db.sqlConnection);
                if (await ds.ActualizarMedicamento(med))
                    return Ok("Ok");
                return BadRequest();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("eliminar/{idMedicamento}")]
        public async Task<ActionResult<string>> Eliminar(int idMedicamento)
        {
            try
            {
                dbConnection db = new dbConnection();
                dsMedicamento ds = new dsMedicamento(db.sqlConnection);
                if (await ds.EliminarMedicamento(idMedicamento))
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