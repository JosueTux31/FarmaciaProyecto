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
    public class sClienteFarmacia : IClienteFarmacia
    {
        private string urlApi = "";

        public async Task<List<cClienteFarmacia>> GetClientes()
        {
            try
            {
                var mapi = new cApiUrl();
                urlApi = mapi.getWebApiUrl().Trim() + "api/clientefarmacia/getclientes";
                using var httpClient = new HttpClient();
                var respuesta = await httpClient.GetAsync(urlApi);
                if (respuesta.IsSuccessStatusCode)
                {
                    return await respuesta.Content.ReadFromJsonAsync<List<cClienteFarmacia>>() ?? new List<cClienteFarmacia>();
                }
                return new List<cClienteFarmacia>();
            }
            catch
            {
                return new List<cClienteFarmacia>();
            }
        }

        public async Task<bool> InsertarCliente(cClienteFarmacia cli)
        {
            try
            {
                var mapi = new cApiUrl();
                urlApi = mapi.getWebApiUrl().Trim() + "api/clientefarmacia/agregar";
                using var httpClient = new HttpClient();
                var payload = JsonSerializer.Serialize(cli);
                using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                var respuesta = await httpClient.PostAsync(urlApi, content);
                return respuesta.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ActualizarCliente(cClienteFarmacia cli)
        {
            try
            {
                var mapi = new cApiUrl();
                urlApi = mapi.getWebApiUrl().Trim() + "api/clientefarmacia/actualizar";
                using var httpClient = new HttpClient();
                var payload = JsonSerializer.Serialize(cli);
                using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                var respuesta = await httpClient.PutAsync(urlApi, content);
                return respuesta.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> EliminarCliente(string identificacion)
        {
            try
            {
                var mapi = new cApiUrl();
                urlApi = mapi.getWebApiUrl().Trim() + $"api/clientefarmacia/eliminar/{identificacion}";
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