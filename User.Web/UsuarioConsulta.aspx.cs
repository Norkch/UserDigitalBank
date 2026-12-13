using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using User.Web.Services;

namespace User.Web
{
    public partial class UsuarioConsulta : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Cargar();
        }

        protected void gvUsuarios_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Guid id = (Guid)gvUsuarios.DataKeys[e.RowIndex].Value;
            ClientService.CallService(s => s.Eliminar(id));
            Cargar();
        }

        private void Cargar()
        {
            gvUsuarios.DataSource = ClientService.CallService(s => s.Consultar(null));
            gvUsuarios.DataBind();
        }
    }
}