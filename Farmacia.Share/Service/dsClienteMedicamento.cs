using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Farmacia.Share.Model;
using Microsoft.Data.SqlClient;

namespace Farmacia.Share.Service
{
    public class dsClienteMedicamento
    {
        private string sqlConnectionString { get; set; }

        public dsClienteMedicamento(string _sqlConnectionString)
        {
            sqlConnectionString = _sqlConnectionString;
        }

        protected SqlConnection dbcon() => new SqlConnection(sqlConnectionString);

        public async Task<List<cClienteMedicamento>> GetClienteMedicamentos()
        {
            try
            {
                using var db = dbcon();
                var sql = @"SELECT Identificacion, IdMedicamento, Dosis
                            FROM ClienteMedicamento
                            ORDER BY Identificacion, IdMedicamento";
                var resultado = await db.QueryAsync<cClienteMedicamento>(sql);
                return resultado.ToList();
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
                using var db = dbcon();
                var sql = @"INSERT INTO ClienteMedicamento (Identificacion, IdMedicamento, Dosis)
                            VALUES (@Identificacion, @IdMedicamento, @Dosis)";
                var res = await db.ExecuteAsync(sql, cm);
                return res > 0;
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
                using var db = dbcon();
                var sql = @"UPDATE ClienteMedicamento
                            SET Dosis = @Dosis
                            WHERE Identificacion = @Identificacion AND IdMedicamento = @IdMedicamento";
                var res = await db.ExecuteAsync(sql, cm);
                return res > 0;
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
                using var db = dbcon();
                var sql = @"DELETE FROM ClienteMedicamento
                            WHERE Identificacion = @Identificacion AND IdMedicamento = @IdMedicamento";
                var res = await db.ExecuteAsync(sql, new { Identificacion = identificacion, IdMedicamento = idMedicamento });
                return res > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}