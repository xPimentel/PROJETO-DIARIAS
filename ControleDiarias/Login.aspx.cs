//#define LOGIN_SEM_SENHA
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ControleDiarias.Aplicacao;
using ControleDiarias.Dominio;
using System.Web.Security;
using FormsAuth;
using System.Configuration;

namespace ControleDiarias
{
    public partial class Login : Page
    {
        //protected TextBox UserName;
        //protected TextBox Password;
        //protected Button LoginButton;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                this.UserName.Focus();
                if (this.Session["nomeUsuario"] != null && this.Session["nomeUsuario"].ToString().Equals("Usuário"))
                    throw new ArgumentException("Sua sessão expirou. Faça o login novamente.");
            }
            catch (ArgumentException ex)
            {
                this.Session["nomeUsuario"] = (object)null;
                this.Master.ShowMensagemHtml(ex.Message, TipoMensagem.msgErro);
            }
        }

        protected void LoginButton_Click(object sender, EventArgs e)
        {
            LdapAuthentication ldapAuthentication = new LdapAuthentication(ConfigurationManager.AppSettings["LDAPConnection"].ToString());
            if (ldapAuthentication.IsAuthenticated("SEDU", this.UserName.Text, this.Password.Text))
            {
                List<Usuario> usuarioList = new GestorDeUsuario().BuscaUsuarioAtivo(this.UserName.Text);
                if (usuarioList.Count != 0)
                {
                    this.Master.NomeUsuario = ldapAuthentication.getUsuario().Split('|')[0];
                    this.Session["login"] = (object)this.UserName.Text;
                    this.Master.NivelDeAcesso = usuarioList[0].IdTipoAcesso != 0 ? (Acesso)usuarioList[0].IdTipoAcesso : Acesso.NaoDefinido;
                    this.Master.IdUsuario = (long)usuarioList[0].IdUsuario;
                    this.Master.ControleLblUsuario(true);
                    this.Master.LeuTodasNoticias = false;
                    new GestorDeLogTransacao().Inserir(new LogTransacao()
                    {
                        IdUsuarioLogado = int.Parse(this.Session["IdUsuario"].ToString()),
                        Transacao = nameof(Login),
                        Pagina = this.Request.Url.ToString(),
                        DataTransacao = DateTime.Now
                    });
                    this.Response.Redirect("~/Default.aspx");
                }
                else
                    this.Master.ShowMensagemHtml("Usuário não autorizado!", TipoMensagem.msgErro);
            }
            else
                this.Master.ShowMensagemHtml("O Usuário não foi Encontrado. Verifique o seu Login/Senha!", TipoMensagem.msgErro);
        }
    }
}