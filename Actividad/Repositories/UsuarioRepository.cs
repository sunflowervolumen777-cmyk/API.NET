using Actividad.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace Actividad.Repositories
{
    public static class UsuarioRepository
    {
        private static readonly string _conn =
            ConfigurationManager.ConnectionStrings["SoporteTIConnection"].ConnectionString;

        public static string HashSHA256(string texto)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static Usuario Login(string loginOCorreo, string clave)
        {
            string hash = HashSHA256(clave);
            using (var con = new SqlConnection(_conn))
            {
                string sql = @"
                    SELECT u.Id, u.RolId, r.NombreRol, u.NombreCompleto,
                           u.NombreUsuario, u.Correo, u.Estado, u.FechaRegistro
                    FROM Usuarios u
                    INNER JOIN Roles r ON r.Id = u.RolId
                    WHERE (u.NombreUsuario = @Login OR u.Correo = @Login)
                      AND u.ClaveHash = @Hash AND u.Estado = 1";
                var cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@Login", SqlDbType.NVarChar, 100).Value = loginOCorreo;
                cmd.Parameters.Add("@Hash",  SqlDbType.NVarChar, 255).Value = hash;
                con.Open();
                using (var r = cmd.ExecuteReader())
                    if (r.Read()) return MapearUsuario(r);
            }
            return null;
        }

        public static Usuario ObtenerPorId(int id)
        {
            using (var con = new SqlConnection(_conn))
            {
                string sql = @"
                    SELECT u.Id, u.RolId, r.NombreRol, u.NombreCompleto,
                           u.NombreUsuario, u.Correo, u.Estado, u.FechaRegistro
                    FROM Usuarios u INNER JOIN Roles r ON r.Id = u.RolId
                    WHERE u.Id = @Id";
                var cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                con.Open();
                using (var r = cmd.ExecuteReader())
                    if (r.Read()) return MapearUsuario(r);
            }
            return null;
        }

        public static List<Usuario> ObtenerTodos()
        {
            var lista = new List<Usuario>();
            using (var con = new SqlConnection(_conn))
            {
                string sql = @"
                    SELECT u.Id, u.RolId, r.NombreRol, u.NombreCompleto,
                           u.NombreUsuario, u.Correo, u.Estado, u.FechaRegistro
                    FROM Usuarios u INNER JOIN Roles r ON r.Id = u.RolId ORDER BY u.Id";
                var cmd = new SqlCommand(sql, con);
                con.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(MapearUsuario(r));
            }
            return lista;
        }

        public static bool ActualizarPerfil(int id, string nombreCompleto, string nombreUsuario, string correo)
        {
            using (var con = new SqlConnection(_conn))
            {
                var cmd = new SqlCommand(@"
                    UPDATE Usuarios SET NombreCompleto=@Nombre, NombreUsuario=@NomUsr, Correo=@Correo
                    WHERE Id=@Id", con);
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = nombreCompleto;
                cmd.Parameters.Add("@NomUsr", SqlDbType.NVarChar, 50).Value  = nombreUsuario;
                cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 100).Value = correo;
                cmd.Parameters.Add("@Id",     SqlDbType.Int).Value            = id;
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool CambiarClave(int id, string claveActual, string claveNueva)
        {
            string hashActual = HashSHA256(claveActual);
            using (var con = new SqlConnection(_conn))
            {
                var ver = new SqlCommand("SELECT COUNT(1) FROM Usuarios WHERE Id=@Id AND ClaveHash=@Hash", con);
                ver.Parameters.Add("@Id",   SqlDbType.Int).Value           = id;
                ver.Parameters.Add("@Hash", SqlDbType.NVarChar, 255).Value = hashActual;
                con.Open();
                if (Convert.ToInt32(ver.ExecuteScalar()) == 0) return false;
            }
            using (var con = new SqlConnection(_conn))
            {
                var cmd = new SqlCommand("UPDATE Usuarios SET ClaveHash=@Hash WHERE Id=@Id", con);
                cmd.Parameters.Add("@Hash", SqlDbType.NVarChar, 255).Value = HashSHA256(claveNueva);
                cmd.Parameters.Add("@Id",   SqlDbType.Int).Value            = id;
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool CambiarEstado(int id, bool estado)
        {
            using (var con = new SqlConnection(_conn))
            {
                var cmd = new SqlCommand("UPDATE Usuarios SET Estado=@Estado WHERE Id=@Id", con);
                cmd.Parameters.Add("@Estado", SqlDbType.Bit).Value = estado;
                cmd.Parameters.Add("@Id",     SqlDbType.Int).Value  = id;
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool ExisteCorreo(string correo)
        {
            using (var con = new SqlConnection(_conn))
            {
                var cmd = new SqlCommand("SELECT COUNT(1) FROM Usuarios WHERE Correo=@Correo", con);
                cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 100).Value = correo;
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static bool Crear(Usuario usuario, string clavePlana)
        {
            string hash = HashSHA256(clavePlana);
            using (var con = new SqlConnection(_conn))
            {
                string sql = @"
                    INSERT INTO Usuarios (RolId, NombreCompleto, NombreUsuario, Correo, ClaveHash, Estado)
                    VALUES (@RolId, @Nombre, @NomUsr, @Correo, @Hash, @Estado);
                    SELECT SCOPE_IDENTITY();";
                var cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@RolId",  SqlDbType.Int).Value           = usuario.RolId;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = usuario.NombreCompleto;
                cmd.Parameters.Add("@NomUsr", SqlDbType.NVarChar, 50).Value  = usuario.NombreUsuario;
                cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 100).Value = usuario.Correo;
                cmd.Parameters.Add("@Hash",   SqlDbType.NVarChar, 255).Value = hash;
                cmd.Parameters.Add("@Estado", SqlDbType.Bit).Value            = usuario.Estado;
                con.Open();
                var idGen = cmd.ExecuteScalar();
                if (idGen != null && idGen != DBNull.Value) { usuario.Id = Convert.ToInt32(idGen); return true; }
            }
            return false;
        }

        private static Usuario MapearUsuario(SqlDataReader r)
        {
            return new Usuario
            {
                Id             = Convert.ToInt32(r["Id"]),
                RolId          = Convert.ToInt32(r["RolId"]),
                NombreRol      = r["NombreRol"].ToString(),
                NombreCompleto = r["NombreCompleto"].ToString(),
                NombreUsuario  = r["NombreUsuario"].ToString(),
                Correo         = r["Correo"].ToString(),
                Estado         = Convert.ToBoolean(r["Estado"]),
                FechaRegistro  = r["FechaRegistro"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(r["FechaRegistro"])
            };
        }
    }
}
