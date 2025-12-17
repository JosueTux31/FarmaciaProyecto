using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic; // Necesario para List<>
using Microsoft.AspNetCore.Components.Authorization;
using Farmacia.Share.Model;
using Farmacia.Appt.Auth;

namespace Farmacia.Appt.Auth
{
    public class SimpleAuthStateProvider : AuthenticationStateProvider
    {
        private readonly AuthSession _session;

        public SimpleAuthStateProvider(AuthSession session)
        {
            _session = session;
        }

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                // Verificar si _session fue inyectado correctamente
                if (_session == null)
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: _session es NULL");
                    return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));
                }

                // Si no hay usuario, retornamos anónimo (Login)
                if (_session.CurrentUser is null)
                {
                    return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));
                }

                // Si hay usuario, construimos la identidad
                var u = _session.CurrentUser;

                // --- CORRECCIÓN IMPORTANTE ---
                // Limpiamos espacios en blanco del Rol para evitar errores de seguridad
                // Ejemplo: convierte "Admin " en "Admin"
                string roleLimpio = (u.Role ?? "User").Trim();

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, u.IdUsuario ?? ""),
                    new Claim(ClaimTypes.Name, u.Nombre ?? "Usuario"),
                    new Claim(ClaimTypes.Email, u.Email ?? ""),
                    
                    // Usamos el rol limpio
                    new Claim(ClaimTypes.Role, roleLimpio)
                };

                var identity = new ClaimsIdentity(claims, "CustomAuth");
                var userPrincipal = new ClaimsPrincipal(identity);

                return Task.FromResult(new AuthenticationState(userPrincipal));
            }
            catch (Exception ex)
            {
                // SI OCURRE UN ERROR, LO ATRAPAMOS Y MOSTRAMOS EL LOGIN
                System.Diagnostics.Debug.WriteLine($"ERROR EN AUTH: {ex.Message}");

                // Devolvemos anónimo para desbloquear la pantalla
                var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
                return Task.FromResult(new AuthenticationState(anonymous));
            }
        }

        public void Autenticar(cUsuarioFarmacia usuario)
        {
            _session.SetUser(usuario);
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public void Salir()
        {
            _session.SetUser(null);
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
    }
}