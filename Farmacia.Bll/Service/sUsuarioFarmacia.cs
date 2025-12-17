using Farmacia.Bll.Interface;
using Farmacia.Bll.Model;
using Farmacia.Share.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Farmacia.Bll.Service
{
    public class sUsuarioFarmacia : IUsuarioFarmacia
    {
        private string urlApi = "";

        public async Task<List<cUsuarioFarmacia>> GetUsuarios()
        {
            try
            {
                var mapi = new cApiUrl();
                // 1. IMPRIMIR LA URL EXACTA PARA VER SI ESTÁ BIEN
                urlApi = mapi.getWebApiUrl().Trim() + "api/usuariofarmacia/getusuarios";
                System.Diagnostics.Debug.WriteLine($"[API] Intentando conectar a: {urlApi}");

                using var httpClient = new HttpClient();

                // Aumentar el tiempo de espera por si la red es lenta
                httpClient.Timeout = TimeSpan.FromSeconds(10);

                var respuesta = await httpClient.GetAsync(urlApi);

                if (respuesta.IsSuccessStatusCode)
                {
                    // 2. VER SI LLEGARON DATOS
                    var lista = await respuesta.Content.ReadFromJsonAsync<List<cUsuarioFarmacia>>();
                    System.Diagnostics.Debug.WriteLine($"[API] Éxito. Usuarios descargados: {lista?.Count ?? 0}");
                    return lista ?? new List<cUsuarioFarmacia>();
                }
                else
                {
                    // 3. SI EL SERVIDOR RESPONDE ERROR (404, 500, etc)
                    System.Diagnostics.Debug.WriteLine($"[API] Error del Servidor: {respuesta.StatusCode}");
                    return new List<cUsuarioFarmacia>();
                }
            }
            catch (Exception ex)
            {
                // 4. AQUÍ ESTÁ TU PROBLEMA: EL ERROR REAL SE ESTABA OCULTANDO
                System.Diagnostics.Debug.WriteLine($"[API] EXCEPCIÓN CRÍTICA: {ex.Message}");
                // IMPORTANTE: Si es Android, suele ser "Connection refused" (URL mal) o SSL.
                return new List<cUsuarioFarmacia>();
            }
        }

        public async Task<bool> InsertarUsuario(cUsuarioFarmacia usuario)
        {
            try
            {
                var mapi = new cApiUrl();
                urlApi = mapi.getWebApiUrl().Trim() + "api/usuariofarmacia/agregar";
                using var httpClient = new HttpClient();
                var payload = JsonSerializer.Serialize(usuario);
                using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                var respuesta = await httpClient.PostAsync(urlApi, content);
                return respuesta.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ActualizarUsuario(cUsuarioFarmacia usuario)
        {
            try
            {
                var mapi = new cApiUrl();
                urlApi = mapi.getWebApiUrl().Trim() + "api/usuariofarmacia/actualizar";
                using var httpClient = new HttpClient();
                var payload = JsonSerializer.Serialize(usuario);
                using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                var respuesta = await httpClient.PutAsync(urlApi, content);
                return respuesta.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> EliminarUsuario(string idUsuario)
        {
            try
            {
                var mapi = new cApiUrl();
                urlApi = mapi.getWebApiUrl().Trim() + $"api/usuariofarmacia/eliminar/{idUsuario}";
                using var httpClient = new HttpClient();
                var respuesta = await httpClient.DeleteAsync(urlApi);
                return respuesta.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}