# Registro de usuarios

Prueba técnica para desarrollador: sistema por capas para crear, consultar, modificar y eliminar usuarios, con .NET Framework 4.8, ASP.NET Web Forms, WCF y SQL Server.

## Arquitectura

```text
User.Web  --SOAP-->  User.Service  --procedimiento almacenado-->  SQL Server
```

La capa web no accede a la base de datos. La conexión se hace solo desde el servicio WCF.

| Capa | Proyecto | Responsabilidad |
|---|---|---|
| Presentación | `User.Web` | Formularios Web Forms y consumo del servicio |
| Negocio | `User.Service` | Contrato WCF, validaciones y acceso a datos |
| Datos | `UsersDB` | Tabla `TBL_USER` y procedimiento `PROC_USER_CRUD` |

```text
User.Service/
  Contracs/IUserService.cs        Contrato del servicio
  Data/ConnectionDB.cs            Creación de la conexión
  Data/UserCommands.cs            Comandos y parámetros SQL
  Enums/Action.cs                 Acciones del CRUD
  Models/User.cs                  Modelo (DataContract)
  Validations/UserValidator.cs    Reglas de negocio
  UserService.svc                 Operaciones del servicio
User.Web/
  Services/ClientService.cs       Apertura y cierre del cliente WCF
  Styles/Estilos.css              Estilos
  Usuario.aspx                    Crear y modificar
  UsuarioConsulta.aspx            Consultar y eliminar
UsersDB/
  Tables/TBL_USER.sql             Tabla
  StoredProcedure/PROC_USER_CRUD.sql  Procedimiento del CRUD
```

## Requisitos

- Visual Studio 2022 (17.13 o superior) o Visual Studio 2026, con:
  - Desarrollo de ASP.NET y web
  - Windows Communication Foundation (componente individual)
  - .NET Framework 4.8 targeting pack
  - SQL Server Data Tools, para publicar el proyecto `UsersDB`
- SQL Server LocalDB, Express o superior

## Ejecución

1. **Abrir `User.slnx`.**
2. **Publicar la base de datos.** Clic derecho en `UsersDB` > *Publicar*. En *Editar*, elegir el servidor `(localdb)\MSSQLLocalDB`, escribir `UsersDB` como nombre de la base y pulsar *Publicar*. Crea la base, la tabla y el procedimiento.
3. **Revisar la conexión.** La cadena está en `User.Service/Web.config` y apunta a `(localdb)\MSSQLLocalDB`. Cambiarla si la base se publicó en otro servidor.
4. **Compilar la solución.** Los paquetes NuGet se restauran al compilar.
5. **Configurar el inicio.** En las propiedades de la solución, elegir *Proyectos de inicio múltiples*: `User.Service` y `User.Web`, en ese orden.
6. **Ejecutar** (F5) y abrir `Usuario.aspx`.

El servicio corre en `http://localhost:60544/UserService.svc`. Si el puerto cambia, actualizar el `endpoint` en `User.Web/Web.config`.

## Servicio WCF

| Operación | Entrada | Respuesta |
|---|---|---|
| `Agregar` | Usuario | `Guid` del nuevo registro |
| `Modificar` | Usuario | `true` si se actualizó |
| `Consultar` | `Guid` opcional | Un usuario, o todos si no se envía |
| `Eliminar` | `Guid` | `true` si se eliminó |

## Validaciones

- Nombre obligatorio, máximo 100 caracteres.
- Fecha de nacimiento entre el 1 de enero de 1900 y hoy.
- Sexo `M` o `F`.

La web valida los campos obligatorios y el servicio aplica las reglas anteriores.

## Decisiones técnicas

- **Web Forms y WCF sobre .NET Framework 4.8:** cubren de forma directa los controles y el servicio que pide la prueba.
- **GUID como identificador (`NEWID()`):** dificulta deducir otros registros a partir de una URL.
- **Clave primaria no agrupada e índice agrupado por nombre:** evita ordenar la tabla por valores aleatorios.
- **Comandos parametrizados:** los datos del usuario no se concatenan en SQL.
