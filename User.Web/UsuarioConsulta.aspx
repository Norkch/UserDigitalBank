<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UsuarioConsulta.aspx.cs" Inherits="User.Web.UsuarioConsulta" %>
<!DOCTYPE html>
<html>
<head runat="server">
  <meta charset="utf-8" />
  <title>Usuario consulta</title>
  <link href="~/Styles/estilos.css" rel="stylesheet" />
</head>
<body>
  <form id="form1" runat="server" class="tarjeta ancha">
    <h1>Usuario consulta</h1>
    <asp:HyperLink runat="server" NavigateUrl="~/Usuario.aspx" Text="Nuevo" CssClass="boton" />

    <div class="tabla-contenedor">
      <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="false" DataKeyNames="Id"
          CssClass="tabla" GridLines="None"
          OnRowDeleting="gvUsuarios_RowDeleting" EmptyDataText="No hay usuarios registrados.">
        <Columns>
          <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
          <asp:BoundField DataField="FechaNacimiento" HeaderText="Fecha de nacimiento"
              DataFormatString="{0:dd/MM/yyyy}" />
          <asp:BoundField DataField="Sexo" HeaderText="Sexo" />
          <asp:HyperLinkField Text="Modificar" DataNavigateUrlFields="Id"
              DataNavigateUrlFormatString="~/Usuario.aspx?id={0}" />
          <asp:TemplateField>
            <ItemTemplate>
              <asp:LinkButton runat="server" CommandName="Delete" Text="Eliminar" CssClass="eliminar"
                  OnClientClick="return confirm('¿Eliminar este usuario?');" />
            </ItemTemplate>
          </asp:TemplateField>
        </Columns>
      </asp:GridView>
    </div>
  </form>
</body>
</html>