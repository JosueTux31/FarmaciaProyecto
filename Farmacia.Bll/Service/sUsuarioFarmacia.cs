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
                urlApi = mapi.getWebApiUrl().Trim() + "api/usuariofarmacia/getusuarios";
                using var httpClient = new HttpClient();
                var respuesta = await httpClient.GetAsync(urlApi);
                if (respuesta.IsSuccessStatusCode)
                {
                    return await respuesta.Content.ReadFromJsonAsync<List<cUsuarioFarmacia>>() ?? new List<cUsuarioFarmacia>();
                }
                return new List<cUsuarioFarmacia>();
            }
            catch
            {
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