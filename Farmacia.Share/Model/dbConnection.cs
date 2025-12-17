using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmacia.Share.Model
{

    public class dbConnection

    {

        public string sqlConnection { get; set; }

        public dbConnection()

        {

            sqlConnection = "Server=JosueTux;Database=Farmacia;Trusted_Connection=True;TrustServerCertificate=True;";

        }

    }

}

