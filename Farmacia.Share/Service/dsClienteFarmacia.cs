using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Farmacia.Share.Model;
using Microsoft.Data.SqlClient;

namespace Farmacia.Share.Service
{
    public class dsClienteFarmacia
    {
        private string sqlConnectionString { get; set; }

        public dsClienteFarmacia(string _sqlConnectionString)
        {
            sqlConnectionString = _sqlConnectionString;
        }

        protected SqlConnection dbcon() => new SqlConnection(sqlConnectionString);

        public async Task<List<cClienteFarmacia>> GetClientes()
        {
            try
            {
                using var db = dbcon();
                var sql = @"SELECT Identificacion, Nombre, FechaNacimiento, Telefono, Email, Estado, Password, Role
                            FROM ClienteFarmacia
                            ORDER BY Identificacion";
                var resultado = await db.QueryAsync<cClienteFarmacia>(sql);
                return resultado.ToList();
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
                using var db = dbcon();
                var sql = @"INSERT INTO ClienteFarmacia
                                (Identificacion, Nombre, FechaNacimiento, Telefono, Email, Estado, Password, Role)
                            VALUES
                                (@Identificacion, @Nombre, @FechaNacimiento, @Telefono, @Email, @Estado, @Password, @Role)";
                var res = await db.ExecuteAsync(sql, cli);
                return res > 0;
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
                using var db = dbcon();
                var sql = @"UPDATE ClienteFarmacia
                            SET Nombre = @Nombre,
                                FechaNacimiento = @FechaNacimiento,
                                Telefono = @Telefono,
                                Email = @Email,
                                Estado = @Estado,
                                Password = @Password,
                                Role = @Role
                            WHERE Identificacion = @Identificacion";
                var res = await db.ExecuteAsync(sql, cli);
                return res > 0;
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
                using var db = dbcon();
                var sql = @"DELETE FROM ClienteFarmacia WHERE Identificacion = @Identificacion";
                var res = await db.ExecuteAsync(sql, new { Identificacion = identificacion });
                return res > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}