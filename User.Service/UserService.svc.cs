using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using User.Service.Enums;
using User.Service.Data;
using User.Service.Validations;
using User.Service.Models;
namespace User.Service
{
    
    public class UserService : IUserService
    {
        public Guid Agregar(Models.User usuario)
        {
            UserValidator.Validate(usuario);
            using (var cn = ConnectionDB.GetConnection())
            using (var cmd = UserCommands.CreateUser(cn, usuario))
            {
                cn.Open();
                return (Guid)cmd.ExecuteScalar();
            }
        }

        public bool Modificar(Models.User usuario)
        {
            UserValidator.Validate(usuario);
            using (var cn = ConnectionDB.GetConnection())
            using (var cmd = UserCommands.UpdateUser(cn, usuario))
            {
                cn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public List<Models.User> Consultar(Guid? id)
        {
            var lista = new List<Models.User>();
            using (var cn = ConnectionDB.GetConnection())
            using (var cmd = UserCommands.GetUsers(cn, id))
            {
                cn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Models.User
                        {
                            Id = dr.GetGuid(0),
                            Nombre = dr.GetString(1),
                            FechaNacimiento = dr.GetDateTime(2),
                            Sexo = dr.GetString(3)
                        });
                    }
                }
            }
            return lista;
        }

        public bool Eliminar(Guid id)
        {
            using (var cn = ConnectionDB.GetConnection())
            using (var cmd = UserCommands.DeleteUser(cn, id))
            {
                cn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }
}
