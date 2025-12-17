using Farmacia.Share.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmacia.Bll.Interface
{
    public interface IClienteMedicamento
    {
        Task<List<cClienteMedicamento>> GetClienteMedicamentos();
        Task<bool> InsertarClienteMedicamento(cClienteMedicamento cm);
        Task<bool> ActualizarClienteMedicamento(cClienteMedicamento cm);
        Task<bool> EliminarClienteMedicamento(string identificacion, int idMedicamento);
    }
}