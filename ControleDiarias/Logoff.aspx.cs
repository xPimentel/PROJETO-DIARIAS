using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ControleDiarias.Dominio;
using ControleDiarias.Aplicacao;


namespace ControleDiarias
{
    public partial class Logoff : System.Web.UI.Page
    {
        private string nmUser;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.Master.NivelDeAcesso = Acesso.Visualizar;
            this.nmUser = (string)this.Session["Login"];
            new GestorDeLogTransacao().Inserir(new LogTransacao()
            {
                IdUsuarioLogado = int.Parse(this.Session["IdUsuario"].ToString()),
                Transacao = nameof(Logoff),
                Pagina = this.Request.Url.ToString(),
                DataTransacao = DateTime.Now
            });
            this.Session.Clear();
            this.Session.Abandon();
            this.Session["nomeUsuario"] = (object)"Usuário";
            this.Response.Redirect("~/Login.aspx");
        }
    }
}