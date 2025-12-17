using Farmacia.Share.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmacia.Bll.Interface
{
    public interface IMedicamento
    {
        Task<List<cMedicamento>> GetMedicamentos();
        Task<bool> InsertarMedicamento(cMedicamento med);
        Task<bool> ActualizarMedicamento(cMedicamento med);
        Task<bool> EliminarMedicamento(int idMedicamento);
    }
}