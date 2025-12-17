using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Authorization;
using Farmacia.Bll.Interface;
using Farmacia.Share.Model;

namespace Farmacia.Appt.Auth
{
    public class SimpleAuthStateProvider : AuthenticationStateProvider
    {
        private readonly IUsuarioFarmacia _usuarioSvc;
        private readonly AuthSession _session;

        public SimpleAuthStateProvider(IUsuarioFarmacia usuarioSvc, AuthSession session)
        {
            _usuarioSvc = usuarioSvc;
            _session = session;
        }

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            if (_session.CurrentUser is null)
                return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));

            var u = _session.CurrentUser;
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, u.IdUsuario ?? string.Empty),
                new Claim(ClaimTypes.Name, u.Nombre ?? string.Empty),
                new Claim(ClaimTypes.Email, u.Email ?? string.Empty),
                new Claim(ClaimTypes.Role, u.Role ?? string.Empty)
            }, "Custom");

            return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity)));
        }

        public void NotifyAuthStateChanged() =>
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}