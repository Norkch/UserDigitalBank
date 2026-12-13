using System;
using System.Data;
using System.Data.SqlClient;
using User.Service.Enums;
using User.Service.Models;
namespace User.Service.Data
{
        internal static class UserCommands
        {
            private const string Procedimiento = "dbo.PROC_USER_CRUD";

            public static SqlCommand CreateUser(SqlConnection cn, Models.User usuario)
            {
                var cmd = Base(cn, AccionCrud.Crear, null);
                AddData(cmd, usuario);
                return cmd;
            }

            public static SqlCommand UpdateUser(SqlConnection cn, Models.User usuario)
            {
                var cmd = Base(cn, AccionCrud.Actualizar, usuario.Id);
                AddData(cmd, usuario);
                return cmd;
            }

            public static SqlCommand GetUsers(SqlConnection cn, Guid? id)
            {
                return Base(cn, AccionCrud.Consultar, id);
            }

            public static SqlCommand DeleteUser(SqlConnection cn, Guid id)
            {
                return Base(cn, AccionCrud.Eliminar, id);
            }

            private static SqlCommand Base(SqlConnection cn, AccionCrud accion, Guid? id)
            {
                var cmd = new SqlCommand(Procedimiento, cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.Add("@Accion", SqlDbType.Char, 1).Value = ((char)accion).ToString();
                cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = (object)id ?? DBNull.Value;
                return cmd;
            }

            private static void AddData(SqlCommand cmd, Models.User u)
            {
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = u.Nombre.Trim();
                cmd.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = u.FechaNacimiento;
                cmd.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = u.Sexo;
            }
        }
    
}