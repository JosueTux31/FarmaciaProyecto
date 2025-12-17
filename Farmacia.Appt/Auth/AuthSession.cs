using Farmacia.Share.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmacia.Appt.Auth
{
    public class AuthSession
    {
        public cUsuarioFarmacia? CurrentUser { get; private set; }

        public void SetUser(cUsuarioFarmacia user) => CurrentUser = user;
        public void Clear() => CurrentUser = null;
    }
}