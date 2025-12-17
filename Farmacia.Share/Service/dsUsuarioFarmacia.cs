using Farmacia.Share.Model;
using Microsoft.Data.SqlClient;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmacia.Share.Service
{
    public class dsUsuarioFarmacia
    {
        private string sqlConnectionString { get; set; }

        public dsUsuarioFarmacia(string _sqlConnectionString)
        {
            sqlConnectionString = _sqlConnectionString;
        }

        protected SqlConnection dbcon() => new SqlConnection(sqlConnectionString);

        public async Task<List<cUsuarioFarmacia>> GetUsuarios()
        {
            try
            {
                using var db = dbcon();
                var sql = @"SELECT IdUsuario, Nombre, Email, Passwod AS Password, Estado, Role
                            FROM UsuarioFarmacia
                            ORDER BY IdUsuario";
                var resultado = await db.QueryAsync<cUsuarioFarmacia>(sql);
                return resultado.ToList();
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
                using var db = dbcon();
                var sql = @"INSERT INTO UsuarioFarmacia (IdUsuario, Nombre, Email, Passwod, Estado, Role)
                            VALUES (@IdUsuario, @Nombre, @Email, @Password, @Estado, @Role)";
                var res = await db.ExecuteAsync(sql, usuario);
                return res > 0;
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
                using var db = dbcon();
                var sql = @"UPDATE UsuarioFarmacia
                            SET Nombre = @Nombre,
                                Email = @Email,
                                Passwod = @Password,
                                Estado = @Estado,
                                Role = @Role
                            WHERE IdUsuario = @IdUsuario";
                var res = await db.ExecuteAsync(sql, usuario);
                return res > 0;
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
                using var db = dbcon();
                var sql = @"DELETE FROM UsuarioFarmacia WHERE IdUsuario = @IdUsuario";
                var res = await db.ExecuteAsync(sql, new { IdUsuario = idUsuario });
                return res > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}