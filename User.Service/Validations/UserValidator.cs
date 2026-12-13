using System;
using System.ServiceModel;
using User.Service.Models;

namespace User.Service.Validations
{
    internal static class UserValidator
    {
        public static void Validate(Models.User u)
        {
            if (string.IsNullOrWhiteSpace(u.Nombre) || u.Nombre.Length > 100)
                throw new FaultException("El nombre es obligatorio y admite máximo 100 caracteres.");
            if (u.FechaNacimiento < new DateTime(1900, 1, 1) || u.FechaNacimiento.Date > DateTime.Today)
                throw new FaultException("La fecha de nacimiento no es válida.");
            if (u.Sexo != "M" && u.Sexo != "F")
                throw new FaultException("Sexo no válido.");
        }
    }
}