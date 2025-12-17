using Farmacia.Share.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmacia.Bll.Interface
{
    public interface IUsuarioFarmacia
    {
        Task<List<cUsuarioFarmacia>> GetUsuarios();
        Task<bool> InsertarUsuario(cUsuarioFarmacia usuario);
        Task<bool> ActualizarUsuario(cUsuarioFarmacia usuario);
        Task<bool> EliminarUsuario(string idUsuario);
    }
}