using ControleDiarias.Dominio;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ControleDiarias
{
    public enum TipoPermicao
    {
        SomenteLeitura = 10,
        LeituraEscrita = 20,
    }

    public enum StatusTela
    {
        TL_BUSCA = 100,
        TL_NAVEGACAO = 200,
        TL_CONFIGURACAO = 201,
        TL_EDICAO = 300,
        TL_INSERCAO = 400,
        TL_VISUALIZAR = 500,
        TL_TESTE = 600,
        TL_INSERCAO_CONCEITO = 700,
        ERRO = 701,
        TL_RESULTADO = 702,
        SUCESSO = 703,
        TL_RETORNO = 704,
        TL_EDICAO2 = 705,
        TL_EDICAO3 = 706,
        TL_EXCLUSAO = 707,
        TL_INDEFINIDA = 708,
        TL_ANTERIOR = 709,
        REFRESH = 710,
        TL_CONFIGURACAO2 = 711,
        TL_INSERCAO2 = 712,
        TL_INSERCAO3 = 713,
        TL_BUSCA2 = 714,
    }

    public enum TipoMensagem
    {
        msgErro,
        msgAlerta,
        msgOK,
    }

    public partial class Site1 : MasterPage
    {
        private List<string> itensMenuRemovidos = new List<string>();
        //protected HtmlHead Head1;
        //protected HtmlForm wrap;
        //protected Label lblLoginUsuario;
        //protected Label lblNomeUsuario;
        //protected Menu NavigationMenu;
        //protected SiteMapDataSource SMDS;
        //protected Panel pnlMensagem;
        //protected Label lblMensagem;
        //protected ContentPlaceHolder ContentPlaceHolder1;        

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Session["nomeUsuario"] != null)
                this.lblNomeUsuario.Text = this.Session["nomeUsuario"].ToString();
            this.MontaMenu();
        }

        private HtmlGenericControl ResolveScriptUrl(string scriptUrl)
        {
            HtmlGenericControl htmlGenericControl = new HtmlGenericControl();
            htmlGenericControl.TagName = "script";
            htmlGenericControl.Attributes.Add("type", "text/javascript");
            htmlGenericControl.Attributes.Add("language", "javascript");
            htmlGenericControl.Attributes.Add("src", this.ResolveUrl(scriptUrl));
            return htmlGenericControl;
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            Page.Header.Controls.Add(ResolveScriptUrl("~/App_Themes/layoutit/js/jquery.min.js"));
            Page.Header.Controls.Add(ResolveScriptUrl("~/App_Themes/layoutit/js/bootstrap.min.js"));
            Page.Header.Controls.Add(ResolveScriptUrl("~/App_Themes/layoutit/js/scripts.js"));
        }

        public void ShowMensagemHtml(string mensagem, TipoMensagem tipoMensagem = TipoMensagem.msgOK)
        {
            if (!Enum.IsDefined(typeof(TipoMensagem), tipoMensagem))
                throw new ArgumentException();
            switch (tipoMensagem)
            {
                case TipoMensagem.msgErro:
                    this.pnlMensagem.CssClass = "alert alert-error";
                    break;
                case TipoMensagem.msgAlerta:
                    this.pnlMensagem.CssClass = "alert alert-block";
                    break;
                case TipoMensagem.msgOK:
                    this.pnlMensagem.CssClass = "alert alert-success";
                    break;
                default:
                    this.pnlMensagem.CssClass = "alert alert-info";
                    break;
            }
            this.lblMensagem.Text = mensagem;
            this.pnlMensagem.Visible = true;
        }

        public void CleanMensagemHtml()
        {
            this.pnlMensagem.Visible = false;
        }

        public long CodigoFuncional
        {
            get
            {
                return Session["CodigoFuncional"] != null ? Convert.ToInt64(Session["CodigoFuncional"]) : -1;
            }
            set
            {
                if (value < 0)
                    Session["CodigoFuncional"] = null;
                else
                    Session["CodigoFuncional"] = value;
            }
        }

        public Acesso NivelDeAcesso
        {
            get
            {
                return Session["NivelDeAcesso"] != null ? (Acesso)Convert.ToInt32(Session["NivelDeAcesso"]) : Acesso.NaoDefinido;
            }
            set
            {
                if (value < Acesso.Visualizar)
                    Session["NivelDeAcesso"] = null;
                else
                    Session["NivelDeAcesso"] = value;
            }
        }

        public bool LeuTodasNoticias
        {
            get => this.Session[nameof(LeuTodasNoticias)] != null && Convert.ToBoolean(this.Session[nameof(LeuTodasNoticias)]);
            set => this.Session[nameof(LeuTodasNoticias)] = (object)value;
        }

        public int Funcao
        {
            get => this.Session[nameof(Funcao)] != null ? Convert.ToInt32(this.Session[nameof(Funcao)]) : -1;
            set
            {
                if (value < 0)
                    this.Session[nameof(Funcao)] = (object)null;
                else
                    this.Session[nameof(Funcao)] = (object)value;
            }
        }

        public long IdUsuario
        {
            get => this.Session[nameof(IdUsuario)] != null ? Convert.ToInt64(this.Session[nameof(IdUsuario)]) : -1L;
            set
            {
                if (value < 0L)
                    this.Session[nameof(IdUsuario)] = (object)null;
                else
                    this.Session[nameof(IdUsuario)] = (object)value;
            }
        }

        public string NomeUsuario
        {
            get => this.Session["nomeUsuario"] != null && !string.IsNullOrEmpty(this.Session["nomeUsuario"].ToString()) ? this.Session["nomeUsuario"].ToString() : string.Empty;
            set
            {
                if (string.IsNullOrEmpty(value))
                    this.Session["nomeUsuario"] = (object)null;
                else
                    this.Session["nomeUsuario"] = (object)value;
            }
        }

        public void MontaMenu()
        {
            switch (this.NivelDeAcesso)
            {
                case Acesso.Administrador:
                    this.SMDS.SiteMapProvider = "Administrador";
                    break;
                case Acesso.Pagamento:
                    this.SMDS.SiteMapProvider = "Pagamento";
                    break;
                case Acesso.PrestacaoConta:
                    this.SMDS.SiteMapProvider = "PrestacaoConta";
                    break;
                case Acesso.Consulta:
                    this.SMDS.SiteMapProvider = "Consulta";
                    break;
                case Acesso.Solicitante:
                    this.SMDS.SiteMapProvider = "Solicitante";
                    break;
                default:
                    this.SMDS.SiteMapProvider = "Convidado";
                    break;
            }
        }

        internal void ControleLblUsuario(bool value) => this.lblNomeUsuario.Visible = value;

        protected void NavigationMenu_DataBound(object sender, EventArgs e)
        {
            foreach (string itensMenuRemovido in this.itensMenuRemovidos)
            {
                try
                {
                    MenuItem menuItem = this.NavigationMenu.FindItem(itensMenuRemovido);
                    if (menuItem.Parent == null)
                        this.NavigationMenu.Items.Remove(menuItem);
                    else
                        menuItem.Parent.ChildItems.Remove(menuItem);
                }
                catch
                {
                }
            }
        }

        public string ObterRegistro<T>(T tabela)
        {
            PropertyInfo[] properties = tabela.GetType().GetProperties();
            string str1 = "";
            foreach (PropertyInfo propertyInfo in properties)
            {
                if (!propertyInfo.PropertyType.IsInterface && propertyInfo.PropertyType.IsSealed)
                {
                    string str2 = string.Format("{0}: {1} | ", (object)propertyInfo.Name, propertyInfo.GetValue((object)tabela, (object[])null));
                    str1 += str2;
                }
            }
            return str1;
        }

        public RegistroSolicitacao ObterValues<T>(T tabela)
        {
            PropertyInfo[] properties = tabela.GetType().GetProperties();
            RegistroSolicitacao registroSolicitacao = new RegistroSolicitacao();
            foreach (PropertyInfo propertyInfo in properties)
            {
                if (!propertyInfo.PropertyType.IsInterface && propertyInfo.PropertyType.IsSealed)
                {
                    string fullName = tabela.GetType().GetProperty(propertyInfo.Name).PropertyType.FullName;
                    if (propertyInfo.Name == "DataViagem")
                        registroSolicitacao.DataViagem = string.Format("{0}", tabela, null);
                    else if (propertyInfo.Name == "DataChegada")
                        registroSolicitacao.DataChegada = string.Format("{0}", tabela, null);
                    else if (propertyInfo.Name == "DataAtualizacao")
                        registroSolicitacao.DataAtualizacao = string.Format("{0}", tabela, null);
                    else if (propertyInfo.Name == "DataCriacao")
                    {
                        registroSolicitacao.DataCriacao = string.Format("{0}", tabela, null);
                    }
                    else
                    {
                        string str = !(fullName == "System.String") || !(propertyInfo.Name != "Processo") ? string.Format("{0}, ", propertyInfo.GetValue((object)tabela, (object[])null) ?? (object)"null") : string.Format("'{0}', ", propertyInfo.GetValue((object)tabela, (object[])null));
                        registroSolicitacao.Registro += str;
                    }
                }
            }
            return registroSolicitacao;
        }
    }
}
