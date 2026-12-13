using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using User.Service.Models;

namespace User.Service
{
    [ServiceContract]
    public interface IUserService
    {
        [OperationContract] 
        Guid Agregar(Models.User usuario);
        
        [OperationContract] 
        bool Modificar(Models.User usuario);
        
        [OperationContract] 
        List<Models.User> Consultar(Guid? id);
        
        [OperationContract] 
        bool Eliminar(Guid id);
    }
}
