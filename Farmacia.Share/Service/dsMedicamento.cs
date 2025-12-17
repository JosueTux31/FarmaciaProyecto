using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Farmacia.Share.Model;
using Microsoft.Data.SqlClient;

namespace Farmacia.Share.Service
{
    public class dsMedicamento
    {
        private string sqlConnectionString { get; set; }

        public dsMedicamento(string _sqlConnectionString)
        {
            sqlConnectionString = _sqlConnectionString;
        }

        protected SqlConnection dbcon() => new SqlConnection(sqlConnectionString);

        public async Task<List<cMedicamento>> GetMedicamentos()
        {
            try
            {
                using var db = dbcon();
                var sql = @"SELECT IdMedicamento, Descripcion, Presentacion, Marca, Estado, Indicaciones
                            FROM Medicamento
                            ORDER BY IdMedicamento";
                var resultado = await db.QueryAsync<cMedicamento>(sql);
                return resultado.ToList();
            }
            catch
            {
                return new List<cMedicamento>();
            }
        }

        public async Task<bool> InsertarMedicamento(cMedicamento med)
        {
            try
            {
                using var db = dbcon();
                var sql = @"INSERT INTO Medicamento (Descripcion, Presentacion, Marca, Estado, Indicaciones)
                            VALUES (@Descripcion, @Presentacion, @Marca, @Estado, @Indicaciones)";
                var res = await db.ExecuteAsync(sql, med);
                return res > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ActualizarMedicamento(cMedicamento med)
        {
            try
            {
                using var db = dbcon();
                var sql = @"UPDATE Medicamento
                            SET Descripcion = @Descripcion,
                                Presentacion = @Presentacion,
                                Marca = @Marca,
                                Estado = @Estado,
                                Indicaciones = @Indicaciones
                            WHERE IdMedicamento = @IdMedicamento";
                var res = await db.ExecuteAsync(sql, med);
                return res > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> EliminarMedicamento(int idMedicamento)
        {
            try
            {
                using var db = dbcon();
                var sql = @"DELETE FROM Medicamento WHERE IdMedicamento = @IdMedicamento";
                var res = await db.ExecuteAsync(sql, new { IdMedicamento = idMedicamento });
                return res > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}