using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmacia.Bll.Model
{
    public class cApiUrl
    {
        // Coloca aquí la URL base real de tu API
        private string WebApiUrl = "https://localhost:7019/";

        public string getWebApiUrl() => WebApiUrl;
    }
}