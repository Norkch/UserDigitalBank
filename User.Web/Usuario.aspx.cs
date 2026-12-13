using System;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.Web.UI;
using User.Web.Services;


namespace User.Web
{
    public partial class Usuario : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Guid id;
            if (IsPostBack || !Guid.TryParse(Request.QueryString["id"], out id)) return;

            var u = ClientService.CallService(s => s.Consultar(id)).FirstOrDefault();
            if (u == null)
            {
                Response.Redirect("~/UsuarioConsulta.aspx");
                return;
            }

            hfId.Value = u.Id.ToString();
            txtNombre.Text = u.Nombre;
            txtFecha.Text = u.FechaNacimiento.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            ddlSexo.SelectedValue = u.Sexo;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;

            DateTime fecha;
            if (!DateTime.TryParseExact(txtFecha.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out fecha))
            {
                lblError.Text = "Fecha no válida.";
                return;
            }

            var u = new ServiceWs.User
            {
                Id = string.IsNullOrEmpty(hfId.Value) ? Guid.Empty : Guid.Parse(hfId.Value),
                Nombre = txtNombre.Text,
                FechaNacimiento = fecha,
                Sexo = ddlSexo.SelectedValue
            };

            try
            {
                if (u.Id == Guid.Empty) ClientService.CallService(s => s.Agregar(u));
                else ClientService.CallService(s => s.Modificar(u));
            }
            catch (FaultException ex)
            {
                lblError.Text = ex.Message;
                return;
            }

            Response.Redirect("~/UsuarioConsulta.aspx");
        }
    }
}
