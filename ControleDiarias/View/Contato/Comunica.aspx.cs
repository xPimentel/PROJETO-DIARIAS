using ControleDiarias.Aplicacao;
using ControleDiarias.Dominio;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI.WebControls;

namespace ControleDiarias
{
    /// <summary>
    /// Tela responsável por Enviar e-mail para os Usuários.
    /// </summary>
    public partial class Comunica : System.Web.UI.Page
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

        private void MostrarMensagemDeAlerta(string mensagem_alerta)
        {
            _status_anterior = _status_atual;
            _status_atual = StatusTela.ERRO;
            Master.ShowMensagemHtml(mensagem_alerta, TipoMensagem.msgAlerta);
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
                    case StatusTela.TL_BUSCA:
                        //Pesquisa de Usuários:
                        pnlDestinatario.Visible = true;
                        ddlDepartamento.Enabled = false;
                        divDestinatario.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                }
            }
        }

        #endregion

        #region Dados na Memória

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

        #region PageLoad

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                //SetFocus(LoginLog);
                //this.UserName.Focus();

                // Verifica se o usuário expirou (Session["nomeUsuario"] = Usuário) e mostra msg
                if (Session["nomeUsuario"] != null && Session["nomeUsuario"].ToString().Equals("Usuário"))
                    throw new ArgumentException("Sua sessão expirou. Faça o login novamente.");
            }
            catch (ArgumentException erro)
            {
                Session["nomeUsuario"] = null;
                Master.ShowMensagemHtml(erro.Message, TipoMensagem.msgErro);
            }

            if (!IsPostBack)
            {
                StatusAtualDaTela = StatusTela.TL_BUSCA;
            }
        }

        #endregion

        #region Busca de Usuários

        void CarregarComboTipoAcesso()
        {
            ddlTipoAcesso.Items.Clear();
            ddlTipoAcesso.Items.Add(new ListItem("SELECIONE O TIPO DE ACESSO", "0"));
            ddlTipoAcesso.Items.Add(new ListItem("** TODOS **", "-2"));
            ddlTipoAcesso.SelectedIndex = -1;

            GestorDeTipoAcesso GestorDeTipoAcesso = new GestorDeTipoAcesso();

            foreach (var item in GestorDeTipoAcesso.BuscaTipoAcesso())
                ddlTipoAcesso.Items.Add(new ListItem(item.Descricao.ToUpper(), item.IdTipoAcesso.ToString()));

        }

        void CarregarComboDepartamento(int tipo)
        {
            ddlDepartamento.Items.Clear();
            ddlDepartamento.Items.Add(new ListItem("SELECIONE O DEPARTAMENTO", "0"));
            ddlDepartamento.Items.Add(new ListItem("** TODOS **", "-2"));
            ddlDepartamento.SelectedIndex = -1;

            GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();

            ddlDepartamento.DataSource = GestorDeUsuario.BuscaDepartamento(tipo);
            ddlDepartamento.DataBind();
        }

        void CarregarListaServidores(string dep)
        {
            cblServidores.Items.Clear();
            cblServidores.SelectedIndex = -1;

            GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();

            cblServidores.DataSource = GestorDeUsuario.BuscaUsuarioAtivoDepartamento(dep, 0);
            cblServidores.DataBind();
        }

        protected void ddlTipoAcesso_SelectedIndexChanged(object sender, EventArgs e)
        {
            LimparMensagemDeErro();

            int tipo = int.Parse(ddlTipoAcesso.SelectedValue.ToString());
            ddlDepartamento.Enabled = true;
            if (tipo == -2)
                tipo = 0;
            CarregarComboDepartamento(tipo);
        }

        protected void ddlDepartamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            var dep = ddlDepartamento.SelectedValue.ToString();
            divDestinatario.Visible = true;
            if (dep == "-2")
                dep = null;
            CarregarListaServidores(dep);
        }

        protected void SelecaoComponemte(bool status, ListControl componente)
        {
            foreach (ListItem item in componente.Items)
                item.Selected = status;
        }

        protected void btnTodos_Click(object sender, EventArgs e)
        {
            if (btnTodos.Text == "Todos")
            {
                SelecaoComponemte(true, cblServidores);
                btnTodos.Text = "Limpar";
            }
            else
            {
                SelecaoComponemte(false, cblServidores);
                btnTodos.Text = "Todos";
            }
        }

        private void LimparPesquisa()
        {
            SelecaoComponemte(false, ddlTipoAcesso);
            ddlTipoAcesso.SelectedIndex = 0;
            SelecaoComponemte(false, ddlDepartamento);
            ddlDepartamento.SelectedIndex = 0;
            SelecaoComponemte(false, cblServidores);
            cblServidores.Items.Clear();
            fupAnexo.Attributes.Clear();
            txtAssunto.Text = string.Empty;
            editMensagem.Text = string.Empty;
        }

        private void CarregarTelaDeBusca()
        {
            LimparPesquisa();

            //Verifica se o Usuário logado no sistema tem permissão para enviar email para todos os usuários.
            GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();
            var Usuario = GestorDeUsuario.BuscaUsuarioPorNome(Session["login"].ToString());
            lblIdTipoAcesso.Text = Usuario.IdTipoAcesso.ToString(); // Id do Tipo de Acesso 

            if (int.Parse(lblIdTipoAcesso.Text) < 4) // Se o usuário logado tiver permissão ele terá acesso ao filtro com todos usuários cadastrados no sistema
            {
                divFiltro.Visible = true;
                CarregarComboTipoAcesso();
                CarregarComboDepartamento(0);
                this.ddlTipoAcesso.Focus();
            }
            else
            {
                divFiltro.Visible = false;
                this.txtAssunto.Focus();
            }
        }

        #endregion

        #region Enviar Email

        private void ValidaCampos()
        {
            if (ddlTipoAcesso.SelectedIndex == 0)
                throw new ArgumentException("Selecione um Tipo de Acesso.");

            if (ddlDepartamento.SelectedIndex == 0)
                throw new ArgumentException("Selecione um Departamento.");

            if (cblServidores.SelectedItem == null)
                throw new ArgumentException("Selecione um Destinatário.");

            if (string.IsNullOrEmpty(txtAssunto.Text))
                throw new ArgumentException("Informe o Assunto do Email.");

            if (string.IsNullOrEmpty(editMensagem.Text))
                throw new ArgumentException("Informe a Mensagem do Email.");
        }

        void EnviarEmail(string Assunto, string Servidor, string EmailDestinatario, string NomeDestinatario, string Msg, List<ListItem> ListCC, string pathAnexo)
        {
            var novoEmail = new Email();

            novoEmail.Assunto = string.Format("Contato - Sistema de Controle de Diárias: {0}", Assunto.ToString());
            novoEmail.Descricao = Msg;
            novoEmail.DataRegistro = DateTime.Now.ToString();
            novoEmail.Servidor = Servidor.ToString();
            novoEmail.EmailDestinatario = EmailDestinatario;
            novoEmail.NomeDestinatario = NomeDestinatario;

            // Enviar Email
            Util.EnviarEmail(novoEmail, ListCC, pathAnexo);
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            string pathAnexo = null;

            try
            {
                ValidaCampos();

                //// Verifica e salva o anexo.
                if (fupAnexo.HasFile)
                    if (fupAnexo.PostedFile.ContentLength < 2097152)
                    {
                        var NomeArquivo = Path.GetFileName(fupAnexo.FileName);
                        pathAnexo = ("~/App_Data/" + NomeArquivo);
                        fupAnexo.SaveAs(Server.MapPath(pathAnexo));
                    }
                    else
                        throw new ArgumentException("Arquivo em Anexo deve ter tamanho máximo de 2Mb");

                //Usuário logado no sistema.
                GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();
                var Usuario = GestorDeUsuario.BuscaUsuarioPorNome(Session["login"].ToString());

                List<ListItem> ListaDestinatarios = new List<ListItem>();
                foreach (ListItem item in cblServidores.Items)
                    if (item.Selected) ListaDestinatarios.Add(item);

                if (int.Parse(lblIdTipoAcesso.Text) < 4) // Se o usuário logado tiver permissão ele terá acesso ao filtro com todos usuários cadastrados no sistema
                    //EnviarEmail(txtAssunto.Text, Usuario.Nome.ToString(), null, null, Server.HtmlEncode(txtMensagem.Text).Replace("\r\n", "<br/>"), ListaDestinatarios, pathAnexo); //Usuario.Email.ToLower(), Usuario.Nome.ToString()
                    //EnviarEmail(txtAssunto.Text, Usuario.Nome.ToString(), null, null, editMensagem.Content, ListaDestinatarios, pathAnexo); //Usuario.Email.ToLower(), Usuario.Nome.ToString()
                    EnviarEmail(txtAssunto.Text, Usuario.Nome.ToString(), null, null, editMensagem.Text, ListaDestinatarios, pathAnexo); //Usuario.Email.ToLower(), Usuario.Nome.ToString()
                else
                    //EnviarEmail(txtAssunto.Text, Usuario.Nome.ToString(), "financeiro@sedu.es.gov.br", "Atendimento GEOFI", Server.HtmlEncode(txtMensagem.Text).Replace("\r\n", "<br/>"), null, pathAnexo);
                    //EnviarEmail(txtAssunto.Text, Usuario.Nome.ToString(), "financeiro@sedu.es.gov.br", "Atendimento GEOFI", editMensagem.Content, null, pathAnexo);
                    //EnviarEmail(txtAssunto.Text, Usuario.Nome.ToString(), "financeiro@sedu.es.gov.br", "Atendimento GEOFI", editMensagem.Text, null, pathAnexo);
                    EnviarEmail(txtAssunto.Text, Usuario.Nome.ToString(), "financeiro@sedu.es.gov.br", "Atendimento GEOFI", editMensagem.Text, null, pathAnexo);
                MostrarMensagemDeSucesso("Email enviado com sucesso.");
                StatusAtualDaTela = StatusTela.TL_BUSCA;
            }

            catch (Exception erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            LimparPesquisa();
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        #endregion
    }
}