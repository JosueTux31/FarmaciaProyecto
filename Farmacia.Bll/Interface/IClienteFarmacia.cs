using Farmacia.Share.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmacia.Bll.Interface
{
    public interface IClienteFarmacia
    {
        Task<List<cClienteFarmacia>> GetClientes();
        Task<bool> InsertarCliente(cClienteFarmacia cli);
        Task<bool> ActualizarCliente(cClienteFarmacia cli);
        Task<bool> EliminarCliente(string identificacion);
    }
}