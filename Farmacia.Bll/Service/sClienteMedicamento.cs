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
    public class sClienteMedicamento : IClienteMedicamento
    {
        private string urlApi = "";

        public async Task<List<cClienteMedicamento>> GetClienteMedicamentos()
        {
            try
            {
                var mapi = new cApiUrl();
                urlApi = mapi.getWebApiUrl().Trim() + "api/clientemedicamento/get";
                using var httpClient = new HttpClient();
                var respuesta = await httpClient.GetAsync(urlApi);
                if (respuesta.IsSuccessStatusCode)
                {
                    return await respuesta.Content.ReadFromJsonAsync<List<cClienteMedicamento>>() ?? new List<cClienteMedicamento>();
                }
                return new List<cClienteMedicamento>();
            }
            catch
            {
                return new List<cClienteMedicamento>();
            }
        }

        public async Task<bool> InsertarClienteMedicamento(cClienteMedicamento cm)
        {
            try
            {
                var mapi = new cApiUrl();
                urlApi = mapi.getWebApiUrl().Trim() + "api/clientemedicamento/agregar";
                using var httpClient = new HttpClient();
                var payload = JsonSerializer.Serialize(cm);
                using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                var respuesta = await httpClient.PostAsync(urlApi, content);
                return respuesta.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ActualizarClienteMedicamento(cClienteMedicamento cm)
        {
            try
            {
                var mapi = new cApiUrl();
                urlApi = mapi.getWebApiUrl().Trim() + "api/clientemedicamento/actualizar";
                using var httpClient = new HttpClient();
                var payload = JsonSerializer.Serialize(cm);
                using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                var respuesta = await httpClient.PutAsync(urlApi, content);
                return respuesta.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> EliminarClienteMedicamento(string identificacion, int idMedicamento)
        {
            try
            {
                var mapi = new cApiUrl();
                urlApi = mapi.getWebApiUrl().Trim() + $"api/clientemedicamento/eliminar/{identificacion}/{idMedicamento}";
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