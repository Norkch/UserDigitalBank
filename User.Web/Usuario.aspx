<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Usuario.aspx.cs" Inherits="User.Web.Usuario" %>
<!DOCTYPE html>
<html>
<head runat="server">
  <meta charset="utf-8" />
  <title>Usuario</title>
  <link href="~/Styles/estilos.css" rel="stylesheet" />
</head>
<body>
  <form id="form1" runat="server" class="tarjeta">
    <h1>Usuario</h1>
    <asp:ValidationSummary runat="server" CssClass="resumen" />
    <asp:HiddenField ID="hfId" runat="server" />

    <div class="campo">
      <label for="txtNombre">Nombre</label>
      <asp:TextBox ID="txtNombre" runat="server" MaxLength="100" CssClass="control" />
      <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre"
          ErrorMessage="El nombre es obligatorio" Text="*" CssClass="error" />
    </div>
    <div class="campo">
      <label for="txtFecha">Fecha de nacimiento</label>
      <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" CssClass="control" />
      <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFecha"
          ErrorMessage="La fecha es obligatoria" Text="*" CssClass="error" />
    </div>
    <div class="campo">
      <label for="ddlSexo">Sexo</label>
      <asp:DropDownList ID="ddlSexo" runat="server" CssClass="control">
        <asp:ListItem Value="">Seleccione...</asp:ListItem>
        <asp:ListItem Value="M">Masculino</asp:ListItem>
        <asp:ListItem Value="F">Femenino</asp:ListItem>
      </asp:DropDownList>
      <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlSexo"
          ErrorMessage="El sexo es obligatorio" Text="*" CssClass="error" />
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="error" />
    <div class="acciones">
      <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="boton" OnClick="btnGuardar_Click" />
      <asp:HyperLink runat="server" NavigateUrl="~/UsuarioConsulta.aspx" Text="Ver usuarios" />
    </div>
  </form>
</body>
</html>