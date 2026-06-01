using Actividad.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Actividad.Repositories
{
    public static class SolicitudSoporteRepository
    {
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["SoporteTIConnection"].ConnectionString;

        public static List<SolicitudSoporte> ObtenerTodas()
        {
            var solicitudes = new List<SolicitudSoporte>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        s.Id,
                        s.UsuarioId,
                        u.NombreCompleto,
                        u.Correo,
                        s.AreaSolicitanteId,
                        a.NombreArea          AS AreaSolicitante,
                        s.TipoProblemaId,
                        t.NombreTipoProblema  AS TipoProblema,
                        s.PrioridadId,
                        p.NombrePrioridad     AS Prioridad,
                        s.EstadoSolicitudId,
                        e.NombreEstado        AS EstadoSolicitud,
                        s.Descripcion,
                        s.FechaSolicitud,
                        s.FechaRegistro
                    FROM SolicitudesSoporte s
                    INNER JOIN Usuarios          u ON s.UsuarioId          = u.Id
                    INNER JOIN AreasSolicitantes  a ON s.AreaSolicitanteId  = a.Id
                    INNER JOIN TiposProblema      t ON s.TipoProblemaId     = t.Id
                    INNER JOIN Prioridades        p ON s.PrioridadId        = p.Id
                    INNER JOIN EstadosSolicitud   e ON s.EstadoSolicitudId  = e.Id
                    ORDER BY s.Id DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    solicitudes.Add(MapearSolicitud(reader));
                }
            }

            return solicitudes;
        }

        public static SolicitudSoporte ObtenerPorId(int id)
        {
            SolicitudSoporte solicitud = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        s.Id,
                        s.UsuarioId,
                        u.NombreCompleto,
                        u.Correo,
                        s.AreaSolicitanteId,
                        a.NombreArea          AS AreaSolicitante,
                        s.TipoProblemaId,
                        t.NombreTipoProblema  AS TipoProblema,
                        s.PrioridadId,
                        p.NombrePrioridad     AS Prioridad,
                        s.EstadoSolicitudId,
                        e.NombreEstado        AS EstadoSolicitud,
                        s.Descripcion,
                        s.FechaSolicitud,
                        s.FechaRegistro
                    FROM SolicitudesSoporte s
                    INNER JOIN Usuarios          u ON s.UsuarioId          = u.Id
                    INNER JOIN AreasSolicitantes  a ON s.AreaSolicitanteId  = a.Id
                    INNER JOIN TiposProblema      t ON s.TipoProblemaId     = t.Id
                    INNER JOIN Prioridades        p ON s.PrioridadId        = p.Id
                    INNER JOIN EstadosSolicitud   e ON s.EstadoSolicitudId  = e.Id
                    WHERE s.Id = @Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    solicitud = MapearSolicitud(reader);
                }
            }

            return solicitud;
        }

        public static SolicitudSoporte Agregar(SolicitudSoporte solicitud)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO SolicitudesSoporte
                    (
                        UsuarioId,
                        AreaSolicitanteId,
                        TipoProblemaId,
                        PrioridadId,
                        EstadoSolicitudId,
                        Descripcion,
                        FechaSolicitud,
                        FechaRegistro
                    )
                    OUTPUT INSERTED.Id
                    VALUES
                    (
                        @UsuarioId,
                        @AreaSolicitanteId,
                        @TipoProblemaId,
                        @PrioridadId,
                        1,
                        @Descripcion,
                        @FechaSolicitud,
                        @FechaRegistro
                    )";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@UsuarioId",         SqlDbType.Int).Value             = solicitud.UsuarioId;
                cmd.Parameters.Add("@AreaSolicitanteId", SqlDbType.Int).Value             = solicitud.AreaSolicitanteId;
                cmd.Parameters.Add("@TipoProblemaId",    SqlDbType.Int).Value             = solicitud.TipoProblemaId;
                cmd.Parameters.Add("@PrioridadId",       SqlDbType.Int).Value             = solicitud.PrioridadId;
                cmd.Parameters.Add("@Descripcion",       SqlDbType.NVarChar, 500).Value   = solicitud.Descripcion;
                cmd.Parameters.Add("@FechaSolicitud",    SqlDbType.Date).Value            = solicitud.FechaSolicitud;
                cmd.Parameters.Add("@FechaRegistro",     SqlDbType.DateTime).Value        = DateTime.Now;

                con.Open();
                int idGenerado = Convert.ToInt32(cmd.ExecuteScalar());
                solicitud.Id = idGenerado;
                solicitud.EstadoSolicitudId = 1;
                solicitud.EstadoSolicitud = "Pendiente";
                solicitud.FechaRegistro = DateTime.Now;
            }

            return solicitud;
        }

        public static bool ActualizarEstado(int id, int nuevoEstadoId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE SolicitudesSoporte
                    SET EstadoSolicitudId = @EstadoSolicitudId
                    WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@EstadoSolicitudId", SqlDbType.Int).Value = nuevoEstadoId;
                cmd.Parameters.Add("@Id",                SqlDbType.Int).Value = id;

                con.Open();
                int filasAfectadas = cmd.ExecuteNonQuery();
                return filasAfectadas > 0;
            }
        }

        public static bool Eliminar(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"DELETE FROM SolicitudesSoporte WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                con.Open();
                int filasAfectadas = cmd.ExecuteNonQuery();
                return filasAfectadas > 0;
            }
        }

        // ── helpers ──────────────────────────────────────────────────────────
        private static SolicitudSoporte MapearSolicitud(SqlDataReader reader)
        {
            return new SolicitudSoporte
            {
                Id                = Convert.ToInt32(reader["Id"]),
                UsuarioId         = Convert.ToInt32(reader["UsuarioId"]),
                NombreCompleto    = reader["NombreCompleto"].ToString(),
                Correo            = reader["Correo"].ToString(),
                AreaSolicitanteId = Convert.ToInt32(reader["AreaSolicitanteId"]),
                AreaSolicitante   = reader["AreaSolicitante"].ToString(),
                TipoProblemaId    = Convert.ToInt32(reader["TipoProblemaId"]),
                TipoProblema      = reader["TipoProblema"].ToString(),
                PrioridadId       = Convert.ToInt32(reader["PrioridadId"]),
                Prioridad         = reader["Prioridad"].ToString(),
                EstadoSolicitudId = Convert.ToInt32(reader["EstadoSolicitudId"]),
                EstadoSolicitud   = reader["EstadoSolicitud"].ToString(),
                Descripcion       = reader["Descripcion"].ToString(),
                FechaSolicitud    = Convert.ToDateTime(reader["FechaSolicitud"]),
                FechaRegistro     = Convert.ToDateTime(reader["FechaRegistro"])
            };
        }
    }
}
