using Farmacia.Bll.Interface;
using Farmacia.Share.Model;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Farmacia.Bll.Service
{
    public class sMedicamento : IMedicamento
    {
        private readonly HttpClient _http;

        public sMedicamento(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<cMedicamento>> GetMedicamentos()
        {
            var resp = await _http.GetAsync("api/medicamento/getmedicamentos");
            if (resp.IsSuccessStatusCode)
                return await resp.Content.ReadFromJsonAsync<List<cMedicamento>>() ?? new List<cMedicamento>();

            var err = await resp.Content.ReadAsStringAsync();
            throw new Exception($"GET falló: {(int)resp.StatusCode} {resp.ReasonPhrase}. {err}");
        }

        public async Task<bool> InsertarMedicamento(cMedicamento med)
        {
            var payload = JsonSerializer.Serialize(med);
            using var content = new StringContent(payload, Encoding.UTF8, "application/json");
            var resp = await _http.PostAsync("api/medicamento/agregar", content);
            if (resp.IsSuccessStatusCode) return true;

            var err = await resp.Content.ReadAsStringAsync();
            throw new Exception($"POST falló: {(int)resp.StatusCode} {resp.ReasonPhrase}. {err}");
        }

        public async Task<bool> ActualizarMedicamento(cMedicamento med)
        {
            var payload = JsonSerializer.Serialize(med);
            using var content = new StringContent(payload, Encoding.UTF8, "application/json");
            var resp = await _http.PutAsync("api/medicamento/actualizar", content);
            if (resp.IsSuccessStatusCode) return true;

            var err = await resp.Content.ReadAsStringAsync();
            throw new Exception($"PUT falló: {(int)resp.StatusCode} {resp.ReasonPhrase}. {err}");
        }

        public async Task<bool> EliminarMedicamento(int idMedicamento)
        {
            var resp = await _http.DeleteAsync($"api/medicamento/eliminar/{idMedicamento}");
            if (resp.IsSuccessStatusCode) return true;

            var err = await resp.Content.ReadAsStringAsync();
            throw new Exception($"DELETE falló: {(int)resp.StatusCode} {resp.ReasonPhrase}. {err}");
        }
    }
}