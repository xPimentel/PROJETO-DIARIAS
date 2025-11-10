



using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using ControleDiarias.Dominio;
using ControleDiarias.Aplicacao;
using System.DirectoryServices;

namespace ControleDiarias.View.Cadastro
{

    /// <summary>
    /// Tela responsável por Cadastrar, Editar e Excluir um Usuário.
    /// </summary>
    public partial class CadastrarUsuario : System.Web.UI.Page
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
                        pnlPesquisa.Visible = true;
                        pnlListagem.Visible = false;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        //Lista de Usuários:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = true;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeListagem();
                        break;
                    case StatusTela.TL_INSERCAO:
                    case StatusTela.TL_EDICAO:
                        //Cadastro e Edição de Usuários:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = false;
                        pnlCadastro.Visible = true;
                        CarregarTelaCadastrarEditar();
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

        private List<Usuario> listaUsuarioGlobal
        {
            get
            {
                return (List<Usuario>)Session["listaUsuarioGlobal"];
            }
            set
            {
                Session["listaUsuarioGlobal"] = value;
            }
        }

        //static List<Usuario> listaUsuarioGlobal = new List<Usuario>();

        #endregion

        #region PageLoad

        protected void Page_Load(object sender, EventArgs e)
        {
            //Verifica se a sessão expirou
            if ((string)Session["nomeUsuario"] == null)
            {
                Session["nomeUsuario"] = "Usuário";
                Response.Redirect("~/Login.aspx");
            }

            ////Verifica se leu todas as noticias
            //if (!Master.LeuTodasNoticias)
            //{
            //    Response.Redirect("~/Default.aspx");
            //}

            if (!IsPostBack)
            {
                StatusAtualDaTela = StatusTela.TL_BUSCA;
            }
        }

        #endregion

        #region Tela de Busca de Usuário

        void CarregarComboTipoAcesso(DropDownList ddlTipo)
        {
            ddlTipo.Items.Clear();
            ddlTipo.Items.Add(new ListItem("SELECIONE UM TIPO DE ACESSO", "0"));
            ddlTipo.SelectedIndex = -1;

            GestorDeTipoAcesso GestorDeTipoAcesso = new GestorDeTipoAcesso();

            ddlTipo.DataSource = GestorDeTipoAcesso.BuscaTipoAcesso();
            ddlTipo.DataBind();
        }

        void CarregarComboGerencia(DropDownList ddlGerencia)
        {
            ddlGerencia.Items.Clear();
            ddlGerencia.Items.Add(new ListItem("SELECIONE UM DEPARTAMENTO", "0"));
            ddlGerencia.SelectedIndex = -1;

            GestorDeGerencia GestorDeGerencia = new GestorDeGerencia();

            ddlGerencia.DataSource = GestorDeGerencia.BuscaGerencia();
            ddlGerencia.DataValueField = "IdGerencia";
            ddlGerencia.DataTextField = "Nome";
            ddlGerencia.DataBind();
        }

        private void LimparPesquisa()
        {
            txtEmailPesquisa.Text = string.Empty;
            ddlTipoAcessoPesquisa.Items.Clear();
            ddlTipoAcessoPesquisa.Items.Add(new ListItem("SELECIONE UM DEPARTAMENTO", "0"));
            ddlTipoAcessoPesquisa.SelectedIndex = -1;
            listaUsuarioGlobal = null;
            rblSituacaoPesquisa.SelectedIndex = -1;

            grdUsuario.SelectedIndex = -1;
            grdUsuario.DataSource = null;
            grdUsuario.DataBind();
        }

        protected void btnInserir_Click(object sender, EventArgs e)
        {
            _status_anterior = StatusAtualDaTela;
            StatusAtualDaTela = StatusTela.TL_INSERCAO;
            //pnlPesquisa.Visible = false;
            //pnlListagem.Visible = false;
            //pnlCadastro.Visible = true;
            //btnSalvar.Visible = true;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                //Limpa Grid de Usuários
                grdUsuario.SelectedIndex = -1;
                grdUsuario.PageIndex = 0;
                lblTitulo.Text = "Listagem de Usuários";
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
            }
            catch (Exception erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaDeBusca()
        {
            LimparMensagemDeErro();
            LimparCadastro();
            LimparPesquisa();
            CarregarComboTipoAcesso(ddlTipoAcessoPesquisa);
            CarregarComboGerencia(ddlGerenciaPesquisa);
            this.txtEmailPesquisa.Focus();
            lblTitulo.Text = "Usuário";
        }

        #endregion

        #region Tela de Listagem de Usuário

        #region Paginação

        void CarregarBarraDePaginacao(int pg)
        {
            DataTable tab = new DataTable();

            tab.Columns.Add(new DataColumn("Text", typeof(string)));
            tab.Columns.Add(new DataColumn("Value", typeof(string)));

            int num_ini = 0; int num_fim = 10;

            num_ini = (pg / 10);
            if (pg > 9)
            {
                num_ini = num_ini * 10;
                num_fim = num_ini + 10;
            }

            if (grdUsuario.PageCount < num_fim)
                num_fim = grdUsuario.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }
            rptPagerUsuario.DataSource = tab;
            rptPagerUsuario.DataBind();
        }

        protected void rptPagerUsuario_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int pagina = -1;
            bool atualizar = false;

            LimparMensagemDeErro();
            grdUsuario.SelectedIndex = -1;//LinhaSelecionada =

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = grdUsuario.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = grdUsuario.PageIndex + 1;
                    atualizar = pagina < grdUsuario.PageCount;
                    break;
            }

            if (atualizar)
                grdUsuario.PageIndex = pagina;

            grdUsuario.DataSource = listaUsuarioGlobal;
            grdUsuario.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdUsuario.PageIndex.ToString()));
        }

        #endregion

        private string ObterRegistro(Usuario usuario)
        {
            System.Reflection.PropertyInfo[] pis = usuario.GetType().GetProperties();

            string registro = "";
            string coluna = "";

            foreach (System.Reflection.PropertyInfo p in pis)
            {
                if (!(p.PropertyType.IsInterface) && (p.PropertyType.IsSealed))
                {
                    coluna = string.Format("{0}: {1} | ", p.Name, p.GetValue(usuario, null));
                    registro = string.Concat(registro, coluna);
                }
            }
            return registro;
        }

        #region Excluir

        protected void BoxConfirmarExclusao_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();
                Usuario apagaUsuario = GestorDeUsuario.BuscaUsuario(int.Parse(lblIdUsuario.Text));
                if (apagaUsuario != null)
                {
                    GestorDeUsuario.Excluir(apagaUsuario);
                    listaUsuarioGlobal.Remove(apagaUsuario); // aqui
                    MostrarMensagemDeSucesso("O Usuário foi excluído com sucesso.");

                    grdUsuario.SelectedIndex = -1;
                    grdUsuario.DataSource = null;

                    //Gera log
                    GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                    LogTransacao novaTransacao = new LogTransacao();
                    novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                    novaTransacao.Transacao = "Exclusão";
                    novaTransacao.Tabela = "Usuario";
                    novaTransacao.Pagina = Request.Url.ToString();
                    novaTransacao.IdUsuario = apagaUsuario.IdUsuario;
                    novaTransacao.Registro = Master.ObterRegistro<Usuario>(apagaUsuario);
                    novaTransacao.DataTransacao = DateTime.Now;
                    GestorDeLogTransacao.Inserir(novaTransacao);
                }
                else
                {
                    throw new ArgumentException("O Usuário Não pode ser Excluído");
                }
                listaUsuarioGlobal = GestorDeUsuario.BuscaUsuario(); // Problema na exclusão da lista acima
                CarregaGrid();
                lblIdUsuario.Text = string.Empty;
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        private void LimparCadastro()
        {
            lblIdUsuario.Text = string.Empty;
            txtEmailUsuario.Text = string.Empty;
            txtDeptoUsuario.Text = string.Empty;
            btnInserir.Visible = true;

            ddlTipoAcesso.SelectedIndex = -1;
            rblSituacao.SelectedIndex = 0;
        }

        private void ValidarPesquisa()
        {
            int codigoUsuario = grdUsuario.SelectedIndex >= 0 ? int.Parse(grdUsuario.DataKeys[grdUsuario.SelectedIndex].Value.ToString()) : -1;

            if (codigoUsuario < 0)
                throw new ArgumentException("Selecione um Usuário.");
        }

        protected void grdUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
        }

        protected void grdUsuario_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowIndex >= 0)
                {
                    Usuario autorizacao = listaUsuarioGlobal[e.Row.RowIndex + (grdUsuario.PageIndex * 5)];

                    if (autorizacao != null)
                    {
                        e.Row.Cells[4].Text = autorizacao.TipoAcesso.Descricao.ToUpper();
                        e.Row.Cells[6].Text = int.Parse(autorizacao.IdSituacao.ToString()) == 1 ? "ATIVO" : "INATIVO";
                    }
                }
            }
            catch (Exception erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregaGrid()
        {
            try
            {
                //DataTable dtCustomer = customer.Fetch();
                if (listaUsuarioGlobal.Count() > 0)
                {
                    grdUsuario.DataSource = listaUsuarioGlobal;
                    grdUsuario.DataBind();
                }
                else
                {
                    grdUsuario.DataSource = null;
                    grdUsuario.DataBind();
                }
            }
            catch (Exception erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnRetPesquisa_Click(object sender, EventArgs e)
        {
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                ValidarPesquisa();
                lblIdUsuario.Text = grdUsuario.DataKeys[grdUsuario.SelectedIndex].Value.ToString();

                //Abrir uma janela em popup solicitando confirmacao:
                BoxConfirmarExclusao.ExibirMensagem("Você tem certeza que deseja excluir este Usuário?");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnEditar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                ValidarPesquisa();
                GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();
                Usuario atualizaUsuario = new Usuario();
                atualizaUsuario = GestorDeUsuario.BuscaUsuario(int.Parse(grdUsuario.DataKeys[grdUsuario.SelectedIndex].Value.ToString()));

                //CarregaGrid();
                lblIdUsuario.Text = atualizaUsuario.IdUsuario.ToString();
                txtEmailUsuario.Text = atualizaUsuario.Login;
                txtDeptoUsuario.Text = atualizaUsuario.Departamento.ToString();
                CarregarComboTipoAcesso(ddlTipoAcesso);
                ddlGerencia.SelectedItem.Text = atualizaUsuario.Departamento.ToString();
                ddlTipoAcesso.SelectedValue = atualizaUsuario.IdTipoAcesso.ToString();
                rblSituacao.SelectedValue = atualizaUsuario.IdSituacao.ToString();
                _status_anterior = StatusAtualDaTela;
                StatusAtualDaTela = StatusTela.TL_EDICAO;
            }
            catch (Exception erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaDeListagem()
        {
            GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();
            btnEditar.Visible = false;

            grdUsuario.SelectedIndex = -1;
            grdUsuario.PageIndex = 0;
            List<Usuario> listaUsuario = new List<Usuario>();

            //método criado para chamado 7031
            listaUsuario = GestorDeUsuario.BuscaUsuarioFiltro(txtEmailPesquisa.Text, ddlGerenciaPesquisa.SelectedItem.Text, ddlTipoAcessoPesquisa.SelectedValue.ToString(), rblSituacaoPesquisa.SelectedValue.ToString());

            //alterado por chamado 7031
            //if (txtEmailPesquisa.Text != "")
            //{
            //    //filtro por Email
            //    listaUsuario = GestorDeUsuario.BuscaUsuario(txtEmailPesquisa.Text);
            //}
            //else
            //{
            //    if (ddlGerenciaPesquisa.SelectedIndex != 0)
            //    {
            //        //filtro por Gerência
            //        listaUsuario = GestorDeUsuario.BuscaUsuarioAtivoDepartamento(ddlGerenciaPesquisa.SelectedItem.Text,0);
            //    }
            //    else
            //    {
            //        if (ddlTipoAcessoPesquisa.SelectedIndex != 0)
            //        {
            //            //filtro por Tipo de Acesso
            //            listaUsuario = GestorDeUsuario.BuscaUsuarioTipo(int.Parse(ddlTipoAcessoPesquisa.SelectedValue.ToString()));
            //        }
            //        else
            //        {
            //            if (rblSituacaoPesquisa.SelectedValue.ToString() != "")
            //            {
            //                //filtro por Situação
            //                listaUsuario = GestorDeUsuario.BuscaUsuarioSituacao(int.Parse(rblSituacaoPesquisa.SelectedValue.ToString()));
            //            }
            //            else
            //                //todos
            //                listaUsuario = GestorDeUsuario.BuscaUsuario();
            //        }
            //    }
            //}

            //Ativar os botões de edição e exclusão se houver registros.
            btnExcluir.Visible = listaUsuario != null && listaUsuario.Count > 0;
            btnEditar.Visible = listaUsuario != null && listaUsuario.Count > 0;

            listaUsuarioGlobal = null;
            listaUsuarioGlobal = listaUsuario;
            grdUsuario.DataSource = null;

            //Exibe a listagem
            grdUsuario.DataSource = listaUsuario;
            grdUsuario.PageIndex = 0;
            grdUsuario.SelectedIndex = -1;
            grdUsuario.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdUsuario.PageIndex.ToString()));

            //txtEmailPesquisa.Text = string.Empty;
            //ddlTipoAcessoPesquisa.SelectedIndex = -1;
            //rblSituacaoPesquisa.SelectedIndex = -1;
        }

        #endregion

        #region Tela de Editar/Inserir um Usuário

        /// <summary>
        /// Método para retornar o usuário do AD
        /// </summary>
        /// <returns>Retorna Nome,Usuario,Email e Departamento</returns>
        public DataTable ListaUsuarioAD(string user)
        {
            //string LDAP = "LDAP://DC=SEDU,DC=ES,DC=gov,DC=br,DC=local";
            //Para utilizar web.config
            string LDAP = System.Configuration.ConfigurationManager.AppSettings["LDAPConnection"].ToString();

            DataTable table = new DataTable("Results");

            table.Columns.Add("Nome");
            table.Columns.Add("Usuario");
            table.Columns.Add("Email");
            table.Columns.Add("Departamento");

            DataRow row;
            DirectoryEntry deRoot = new DirectoryEntry(LDAP);
            //DirectorySearcher deSrch = new DirectorySearcher(deRoot, "(&(sAMAccountName=apcorrea)(objectClass=user)(objectCategory=person))");
            DirectorySearcher deSrch = new DirectorySearcher(deRoot, "(&(sAMAccountName=" + user.ToString() + ")(objectClass=user)(objectCategory=person))");

            deSrch.PropertiesToLoad.Add("cn");
            deSrch.PropertiesToLoad.Add("userPrincipalName");
            deSrch.PropertiesToLoad.Add("sAMAccountName");
            deSrch.PropertiesToLoad.Add("mail");
            deSrch.PropertiesToLoad.Add("department");
            deSrch.Sort.PropertyName = "sAMAccountName";

            if (deSrch.FindAll().Count > 0)
            {
                foreach (SearchResult oRes in deSrch.FindAll())
                {
                    row = table.NewRow();
                    row["Nome"] = oRes.Properties["cn"][0].ToString();
                    row["Usuario"] = oRes.Properties["sAMAccountName"][0].ToString();
                    row["Departamento"] = oRes.Properties["department"].Count > 0 ? oRes.Properties["department"][0].ToString() : ""; // Verificar o cadastro dos usuários no AD, registro incompleto.

                    if (oRes.Properties.Contains("mail"))
                    {
                        row["Email"] = oRes.Properties["mail"][0].ToString();
                    }
                    table.Rows.Add(row);
                }
                return table;
            }
            else
                return null;
        }

        private void ValidaCampos()
        {
            if (string.IsNullOrEmpty(txtEmailUsuario.Text))
                throw new ArgumentException("Informe o Email do Usuário.");

            if (ddlGerencia.SelectedIndex < 1 && StatusAtualDaTela == StatusTela.TL_INSERCAO)
                throw new ArgumentException("Selecione um Departamento.");

            if (ddlTipoAcesso.SelectedIndex < 1)
                throw new ArgumentException("Selecione um Tipo de Acesso.");
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            switch (_status_anterior)
            {
                case StatusTela.TL_BUSCA:
                case StatusTela.TL_INSERCAO:
                    StatusAtualDaTela = StatusTela.TL_BUSCA;
                    break;
                case StatusTela.TL_NAVEGACAO:
                case StatusTela.TL_EDICAO:
                case StatusTela.ERRO:
                    btnInserir.Visible = true;
                    lblTitulo.Text = "Listagem de Usuários";
                    StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
                    break;
            }
            LimparMensagemDeErro();
            LimparCadastro();
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();

                ValidaCampos();

                var Tab_User_LDAP = ListaUsuarioAD(txtEmailUsuario.Text.ToLower());

                if (StatusAtualDaTela != StatusTela.TL_EDICAO) // RedMine #481
                if (Tab_User_LDAP == null)
                    throw new ArgumentException("O Email não encontrado.");

                Usuario novoUsuario;

                switch (StatusAtualDaTela)
                {
                    case StatusTela.TL_INSERCAO:
                        if (GestorDeUsuario.BuscaUsuarioAtivo(txtEmailUsuario.Text.ToLower()).Count != 0) // Verifica se ao cadastrar um Usuário se o mesmo já não está cadastrado.
                            throw new ArgumentException("Usuário já cadastrado.");

                        novoUsuario = new Usuario();
                        novoUsuario.Login = txtEmailUsuario.Text.ToLower();
                        novoUsuario.Nome = Tab_User_LDAP.Rows[0].ItemArray[0].ToString().ToUpper();
                        novoUsuario.Email = Tab_User_LDAP.Rows[0].ItemArray[2].ToString().ToLower();
                        //novoUsuario.Departamento = Tab_User_LDAP.Rows[0].ItemArray[3].ToString().ToUpper(); // RedMine #415
                        novoUsuario.Departamento = this.ddlGerencia.SelectedItem.Text;
                        novoUsuario.IdTipoAcesso = int.Parse(ddlTipoAcesso.SelectedValue.ToString());
                        novoUsuario.IdSituacao = int.Parse(rblSituacao.SelectedValue.ToString());
                        novoUsuario.DataCriacao = DateTime.Now;       // Data de Criação
                        novoUsuario.DataAlteracao = DateTime.Now;     // Data de Alteração
                        GestorDeUsuario.Inserir(novoUsuario);
                        txtEmailPesquisa.Text = string.Empty; // Limpa campo do Filtro na busca
                        break;

                    case StatusTela.TL_EDICAO:
                        novoUsuario = GestorDeUsuario.BuscaUsuario(int.Parse(lblIdUsuario.Text));
                        if (novoUsuario.IdSituacao != int.Parse(rblSituacao.SelectedValue.ToString())) // Verifica se a edição é no campo Situação
                            if (novoUsuario.IdSituacao == 0) // Se Situação atual for Inativo = 0
                                if (GestorDeUsuario.BuscaUsuarioAtivo(txtEmailUsuario.Text.ToLower()).Count != 0) // Verifica se ao editar se o Usuário não tem uma conta ativa = 1.
                                    throw new ArgumentException("Já existe usuário ativo para o Servidor.");

                        novoUsuario = GestorDeUsuario.BuscaUsuario(int.Parse(lblIdUsuario.Text));
                        novoUsuario.Departamento = txtDeptoUsuario.Text.ToUpper(); // Departamento
                        novoUsuario.IdTipoAcesso = int.Parse(ddlTipoAcesso.SelectedValue.ToString());
                        novoUsuario.IdSituacao = int.Parse(rblSituacao.SelectedValue.ToString());
                        novoUsuario.DataAlteracao = DateTime.Now;     // Data de Alteração
                        GestorDeUsuario.Atualizar(novoUsuario);

                        //Gera log
                        GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                        LogTransacao novaTransacao = new LogTransacao();
                        novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                        novaTransacao.Transacao = "Edição";
                        novaTransacao.Tabela = "Usuario";
                        novaTransacao.Pagina = Request.Url.ToString();
                        novaTransacao.IdUsuario = novoUsuario.IdUsuario;
                        novaTransacao.Registro = Master.ObterRegistro<Usuario>(novoUsuario);
                        novaTransacao.DataTransacao = DateTime.Now;
                        GestorDeLogTransacao.Inserir(novaTransacao);
                        break;
                }
                lblTitulo.Text = "Listagem de Usuários";
                MostrarMensagemDeSucesso("O Usuário foi salvo com sucesso.");
                LimparCadastro();
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
            }
            catch (Exception erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaCadastrarEditar()
        {
            LimparMensagemDeErro();
            CarregarComboTipoAcesso(ddlTipoAcesso);
            CarregarComboGerencia(ddlGerencia);

            switch (StatusAtualDaTela)
            {
                case StatusTela.TL_INSERCAO:
                    lblTitulo.Text = "Cadastro de Usuário";
                    txtEmailUsuario.Enabled = true;
                    this.dvDepto.Visible = false;
                    this.dvDDLDepto.Visible = true;
                    this.txtEmailUsuario.Focus();
                    break;
                case StatusTela.TL_EDICAO:
                    lblTitulo.Text = "Edição de Usuário";
                    txtEmailUsuario.Enabled = false;
                    this.dvDepto.Visible = true;
                    this.dvDDLDepto.Visible = false;
                    this.ddlTipoAcesso.Focus();
                    break;
            }
            btnInserir.Visible = false;
        }

        #endregion
    }
}