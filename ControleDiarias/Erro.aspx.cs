using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using ControleDiarias.Aplicacao;
using ControleDiarias.Dominio;

namespace ControleDiarias
{
    public partial class Erro : System.Web.UI.Page
    {
        #region Estados

        private void LimparMensagemDeErro()
        {
            if (_status_atual == StatusTela.ERRO)
                _status_atual = _status_anterior;
            if (_status_atual != StatusTela.SUCESSO)
                Master.CleanMensagemHtml();
        }

        private void MostrarMensagemDeSucesso(string mensagem_sucesso)
        {
            _status_anterior = _status_atual;
            _status_atual = StatusTela.SUCESSO;
            Master.ShowMensagemHtml(mensagem_sucesso, TipoMensagem.msgOK);
        }

        private void MostrarMensagemDeErro(string mensagem_erro)
        {
            _status_anterior = _status_atual;
            _status_atual = StatusTela.ERRO;
            Master.ShowMensagemHtml(mensagem_erro, TipoMensagem.msgErro);
        }

        public StatusTela StatusAtualDaTela
        {
            get
            {
                return _status_atual;
            }
            set
            {
                switch (_status_atual = value)
                {
                    case StatusTela.TL_VISUALIZAR:
                        pnlErro.Visible = true;
                        pnlChamado.Visible = false;
                        pnlResultado.Visible = false;
                        break;
                    case StatusTela.TL_EDICAO:
                        pnlErro.Visible = false;
                        pnlChamado.Visible = true;
                        pnlResultado.Visible = false;
                        CarregarTelaEdicao();
                        break;
                    case StatusTela.TL_RESULTADO:
                        pnlErro.Visible = false;
                        pnlChamado.Visible = false;
                        pnlResultado.Visible = true;
                        break;
                }
            }
        }

        #endregion

        #region Page Load

        protected void Page_Load(object sender, EventArgs e)
        {
            //Verifica se a sessão expirou
            if ((string)Session["nomeUsuario"] == null)
            {
                Session["nomeUsuario"] = "Usuário";
                Response.Redirect("~/Login.aspx");
            }

            if (!IsPostBack)
            {
                StatusAtualDaTela = StatusTela.TL_VISUALIZAR;
                ProcessarErro();
            }
        }

        #endregion

        #region Dados na memoria

        private StatusTela _status_atual
        {
            get
            {
                return ViewState["_status_atual"] == null ? StatusTela.TL_INDEFINIDA : (StatusTela)ViewState["_status_atual"];
            }
            set
            {
                ViewState["_status_atual"] = value;
            }
        }

        private StatusTela _status_anterior
        {
            get
            {
                return ViewState["_status_anterior"] == null ? StatusTela.TL_INDEFINIDA : (StatusTela)ViewState["_status_anterior"];
            }
            set
            {
                ViewState["_status_anterior"] = value;
            }
        }

        #endregion

        void MostrarErroDesconhecidoSemCodigo()
        {
            StringBuilder MensagemAviso = new StringBuilder();

            //Site em manutencao:
            MensagemAviso.Append("<p>Desculpe-nos pelo transtorno. Sua solicitação não foi processada.</p>");
            MensagemAviso.Append("<p>Por favor, abra um chamado abaixo e relate o problema.</p>");
            MensagemAviso.Append("<p>Tentaremos respondê-lo o mais breve possível.</p>");
            MensagemAviso.Append("<p>Obrigado por sua compreensão,</p>");
            MensagemAviso.Append("<p>Secretária de Estado da Educação</p>");
            lblTitulo.Text = "Em manutenção!!";
            lblMensagem.Text = MensagemAviso.ToString();
            btnAbrirChamado.Visible = true;
        }

        void MostrarErroDesconhecidoComCodigo()
        {
            StringBuilder MensagemAviso = new StringBuilder();

            MensagemAviso.Append("<p>Desculpe-nos pelo transtorno. Sua solicitação não foi processada.</p>");
            MensagemAviso.Append(string.Format("<p>Ocorreu uma falha {0}.</p>", Session["LastErrorCode"].ToString()));
            MensagemAviso.Append("<p>Por favor, abra um chamado abaixo e relate o problema.</p>");
            MensagemAviso.Append("<p>Tentaremos respondê-lo o mais breve possível.</p>");
            MensagemAviso.Append("<p>Obrigado por sua compreensão,</p>");
            MensagemAviso.Append("<p>Secretária de Estado da Educação</p>");
            lblTitulo.Text = "Ocorreu uma falha no sistema!!";
            lblMensagem.Text = MensagemAviso.ToString();
            btnAbrirChamado.Visible = true;
        }

        void MostrarErroNivelAcesso()
        {
            StringBuilder MensagemAviso = new StringBuilder();

            MensagemAviso.Append("<p>" + Session["LastErrorMsg"].ToString() + "</p>");
            MensagemAviso.Append("<p>Por favor, abra um chamado abaixo e relate o problema.</p>");
            MensagemAviso.Append("<p>Tentaremos respondê-lo o mais breve possível.</p>");
            MensagemAviso.Append("<p>Obrigado por sua compreensão,</p>");
            MensagemAviso.Append("<p>Secretária de Estado da Educação</p>");
            lblTitulo.Text = "Problema no acesso ao sistema!!";
            lblMensagem.Text = MensagemAviso.ToString();
            btnAbrirChamado.Visible = true;
        }

        void MostrarErroUsuNaoLogado()
        {
            StringBuilder MensagemAviso = new StringBuilder();

            MensagemAviso.Append("<p>Desculpe-nos pelo transtorno. Não foi identificado o seu LOGIN - usuário e senha de acesso.</p>");
            MensagemAviso.Append("Favor entrar em contato com o HelpDesk por meio do e-mail: helpdesk@sedu.es.gov.br.</p>");
            MensagemAviso.Append("<p>Obrigado por sua compreensão,</p>");
            MensagemAviso.Append("<p>Secretária de Estado da Educação</p>");
            lblTitulo.Text = "Problema no acesso ao sistema!!";
            lblMensagem.Text = MensagemAviso.ToString();
            btnAbrirChamado.Visible = false;
        }

        void MostrarErroCustomisado()
        {
            StringBuilder MensagemAviso = new StringBuilder();

            MensagemAviso.Append("<p>" + Session["LastErrorMsg"].ToString() + "</p>");
            MensagemAviso.Append("<p>Por favor, abra um chamado abaixo e relate o problema.</p>");
            MensagemAviso.Append("<p>Tentaremos respondê-lo o mais breve possível.</p>");
            MensagemAviso.Append("<p>Obrigado por sua compreensão,</p>");
            MensagemAviso.Append("<p>Secretária de Estado da Educação</p>");
            lblTitulo.Text = "Ocorreu uma falha no sistema!!";
            lblMensagem.Text = MensagemAviso.ToString();
            btnAbrirChamado.Visible = true;

        }

        private void LimparCadastro()
        {
            txtUsuario.Text = string.Empty;
            txtTela.Text = string.Empty;
            txtErro.Text = string.Empty;
            txtHorario.Text = string.Empty;
            txtDescricao.Text = string.Empty;
        }

        void ValidarEdicaoParticipante()
        {
            if (txtDescricao.Text == "")
                    throw new ArgumentException("Infomar qual operação estava sendo realizada em que botão ocorreu o problema, qual o nº do processo ou CPF do servidor.");
        }

        private void ProcessarErro()
        {
            StringBuilder MensagemAviso = new StringBuilder();

            try
            {
                if (Session["LastErrorCode"] == null)
                {
                    MostrarErroDesconhecidoSemCodigo();
                    return;
                }

                string codigoErro = Session["LastErrorCode"].ToString();

                if (codigoErro == "-1")
                {
                    //Erro customisado:
                    //if (Session["LastErrorType"].ToString().Contains("ValidaNivelDeAcesso"))
                    //    MostrarErroNivelAcesso();
                    //else
                    //MostrarErroCustomisado();

                    MostrarErroCustomisado();
                }
                else
                {
                    MostrarErroCustomisado();
                    //Erro mapeado:
                    //switch (codigoErro)
                    //{
                    //case "F47ED409":
                    //    MostrarErroUsuNaoLogado();
                    //    break;
                    //default:
                    //MostrarErroDesconhecidoComCodigo();
                    //break;
                    //}
                }
            }
            finally
            {
                //Session["LastErrorMsg"] = null;
                //Session["LastErrorType"] = null;
                //Session["LastErrorCode"] = null;
                //Session["LastErrorPage"] = null;
            }
        }

        void EnviarEmail(string Servidor, string EmailServidor, string EmailDestinatario, string Data, string tela, string msg, string info)
        {
            var novoEmail = new Email();

            novoEmail.Assunto = "Solicitação de Chamado - Sistema de Controle de Diárias";
            novoEmail.DataRegistro = Data;
            novoEmail.Servidor = Servidor.ToString();
            novoEmail.EmailDestinatario = EmailDestinatario;
            novoEmail.NomeDestinatario = "Sistema de Controle de Diárias";

            // Criar o corpo e assunto da menssagem
            novoEmail.Descricao = string.Format("Prezado(a)," + "<br/><br/>" +
            "Solicito a abertura do chamado abaixo:" + "<br/><br/>" +
            "Sistema: Controle de Diária" + "<br/>" +
            "Solicitante: {0}   -   Email: {1}" + "<br/>" +
            "Tela: {2}" + "<br/>" +
            "Mensagem de Erro: {3}" + "<br/>" +
            "Horário: {4}" + "<br/>" +
            "Informações Complementares: {5}" + "<br/><br/>" +
            "Atenciosamente,"
            + "<br/><br/><br/>" +
            "{0}", novoEmail.Servidor, EmailServidor, tela, msg, novoEmail.DataRegistro, info);

            // Mandar Email para o Servidor e Solicitante
            Util.EnviarEmail(novoEmail, null, null); // Solicitação RedMine #389
        }

        protected void btnAbrirChamado_Click(object sender, EventArgs e)
        {
            StatusAtualDaTela = StatusTela.TL_EDICAO;
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimparCadastro();
            Response.Redirect("~/Default.aspx");
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                ValidarEdicaoParticipante();
                string email = System.Configuration.ConfigurationManager.AppSettings["EmailAtendimento"];

                //Usuário logado no sistema.
                GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();
                var Usuario = GestorDeUsuario.BuscaUsuarioPorNome(Session["login"].ToString());

                //Garvar log de erro no banco
                GestorDeLogErro GestorDeLogErro = new GestorDeLogErro();
                var novoErro = new LogErro();

                novoErro.CodigoErro = Session["LastErrorCode"].ToString();
                novoErro.MsgErro = Session["LastErrorMsg"].ToString();
                novoErro.PaginaErro = txtTela.Text;
                novoErro.IdUsuario = Usuario.IdUsuario;
                novoErro.InfoUsuario = txtDescricao.Text;
                novoErro.DataLog = DateTime.Parse(txtHorario.Text);
                GestorDeLogErro.Inserir(novoErro);

                //Email para o Help Desk Servidor
                EnviarEmail(Usuario.Nome.ToUpper(), Usuario.Email.ToLower(), email.ToLower(), txtHorario.Text, txtTela.Text, txtErro.Text, txtDescricao.Text);

                MostrarMensagemDeSucesso("Chamado enviado com sucesso!");
                StatusAtualDaTela = StatusTela.TL_RESULTADO;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaEdicao()
        {
            LimparCadastro();
            txtUsuario.Text = string.Format("{0}", Master.NomeUsuario);
            txtTela.Text = Session["LastErrorPage"] != null && !string.IsNullOrEmpty(Session["LastErrorPage"].ToString()) ? Session["LastErrorPage"].ToString() : string.Empty;

            string codigoErro = Session["LastErrorCode"].ToString();
            if (codigoErro == "-1")
            {
                //Erro customisado:
                txtErro.Text = Session["LastErrorMsg"] != null ? Session["LastErrorMsg"].ToString() : string.Empty;
            }
            else
            {
                //Erro mapeado:
                //txtErro.Text = Session["LastErrorCode"] != null ? Session["LastErrorCode"].ToString() : string.Empty;
                txtErro.Text = Session["LastErrorMsg"] != null ? Session["LastErrorMsg"].ToString() + " - Código: " + Session["LastErrorCode"] : string.Empty;
            }
            txtHorario.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss");
        }
    }
}