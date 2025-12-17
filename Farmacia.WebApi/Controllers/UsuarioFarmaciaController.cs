using Farmacia.Share.Model;
using Farmacia.Share.Service;
using Microsoft.AspNetCore.Mvc;

namespace Farmacia.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioFarmaciaController : ControllerBase
    {
        [HttpGet]
        [Route("getusuarios")]
        public async Task<ActionResult<List<cUsuarioFarmacia>>> GetUsuarios()
        {
            try
            {
                dbConnection db = new dbConnection();
                dsUsuarioFarmacia ds = new dsUsuarioFarmacia(db.sqlConnection);
                var lista = await ds.GetUsuarios();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("agregar")]
        public async Task<ActionResult<string>> Agregar(cUsuarioFarmacia usuario)
        {
            try
            {
                dbConnection db = new dbConnection();
                dsUsuarioFarmacia ds = new dsUsuarioFarmacia(db.sqlConnection);
                if (await ds.InsertarUsuario(usuario))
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
        public async Task<ActionResult<string>> Actualizar(cUsuarioFarmacia usuario)
        {
            try
            {
                dbConnection db = new dbConnection();
                dsUsuarioFarmacia ds = new dsUsuarioFarmacia(db.sqlConnection);
                if (await ds.ActualizarUsuario(usuario))
                    return Ok("Ok");
                return BadRequest();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("eliminar/{idUsuario}")]
        public async Task<ActionResult<string>> Eliminar(string idUsuario)
        {
            try
            {
                dbConnection db = new dbConnection();
                dsUsuarioFarmacia ds = new dsUsuarioFarmacia(db.sqlConnection);
                if (await ds.EliminarUsuario(idUsuario))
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