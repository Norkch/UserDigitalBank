using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace User.Web.Services
{
    public class ClientService
    {
        public static T CallService<T>(Func<ServiceWs.UserServiceClient, T> accion)
        {
            var cliente = new ServiceWs.UserServiceClient();
            try
            {
                T resultado = accion(cliente);
                cliente.Close();
                return resultado;
            }
            catch
            {
                cliente.Abort();
                throw;
            }
        }
    }
}