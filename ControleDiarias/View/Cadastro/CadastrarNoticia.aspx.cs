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
    /// Tela responsável por Cadastrar, Editar e Excluir uma Notícia.
    /// </summary>
    public partial class CadastrarNoticia : System.Web.UI.Page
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
                        //Pesquisa de Notícias:
                        pnlPesquisa.Visible = true;
                        pnlListagem.Visible = false;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        //Lista de Notícias:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = true;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeListagem();
                        break;
                    case StatusTela.TL_INSERCAO:
                    case StatusTela.TL_EDICAO:
                        //Cadastro e Edição de Notícias:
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

        private List<Noticias> listaNoticiaGlobal
        {
            get
            {
                return (List<Noticias>)Session["listaNoticiaGlobal"];
            }
            set
            {
                Session["listaNoticiaGlobal"] = value;
            }
        }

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

        #region Tela de Busca de Notícias

        private void LimparPesquisa()
        {
            txtTituloPesquisa.Text = string.Empty;
            listaNoticiaGlobal = null;

            grdNoticias.SelectedIndex = -1;
            grdNoticias.DataSource = null;
            grdNoticias.DataBind();
        }

        public void ValidarBusca()
        {
            if (rbPeriodoCustomisado.Checked)
            {
                if (string.IsNullOrEmpty(txtDataPesquisaInicio.Text) || txtDataPesquisaInicio.Text == "__/__/____")
                    throw new ArgumentException("Favor informar a data inicial do período desejado.");
                if (string.IsNullOrEmpty(txtDataPesquisaFim.Text) || txtDataPesquisaFim.Text == "__/__/____")
                    throw new ArgumentException("Favor informar a data final do período desejado.");
                DateTime resultado = DateTime.MinValue;
                if ((!DateTime.TryParse(txtDataPesquisaInicio.Text, out resultado)) || (!DateTime.TryParse(txtDataPesquisaFim.Text, out resultado)))
                    throw new ArgumentException("Data inválida.");
            }
        }

        protected void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = (RadioButton)sender;

            if (rb.ID == "rbPeriodoDefinido")
            {
                rbPeriodoCustomisado.Checked = false;
                txtDataPesquisaInicio.Enabled = false;
                txtDataPesquisaFim.Enabled = false;
                ddlPeriodoSimples.Enabled = true;
            }
            else
            {
                rbPeriodoDefinido.Checked = false;
                txtDataPesquisaInicio.Enabled = true;
                txtDataPesquisaFim.Enabled = true;
                ddlPeriodoSimples.Enabled = false;
            }
        }

        public string DataInicial
        {
            get
            {
                if (rbPeriodoDefinido.Checked)
                {
                    DateTime data;

                    switch (ddlPeriodoSimples.SelectedValue)
                    {
                        case "1":
                            //Hoje:
                            return string.Format("{0:dd/MM/yyyy}", DateTime.Now);
                        case "2":
                            //Esta semana
                            data = DateTime.Now.AddDays(-(int)DateTime.Now.DayOfWeek);
                            return string.Format("{0:dd/MM/yyyy}", data);
                        case "3":
                            //Semana passada
                            data = DateTime.Now.AddDays(-((int)DateTime.Now.DayOfWeek + 7));
                            return string.Format("{0:dd/MM/yyyy}", data);
                        case "4":
                            //Este mês
                            data = DateTime.Now;
                            return string.Format("{0:00}/{1:00}/{2:0000}", 1, data.Month, data.Year);
                        case "5":
                            //Mês passado
                            data = DateTime.Now.AddMonths(-1);
                            return string.Format("{0:00}/{1:00}/{2:0000}", 1, data.Month, data.Year);
                        case "6":
                            //Últimos três meses
                            data = DateTime.Now.AddMonths(-3);
                            return string.Format("{0:dd/MM/yyyy}", data);
                        default:
                            //Todos:
                            return string.Format("{0:dd/MM/yyyy}", "01/01/0001");
                    }
                }
                return txtDataPesquisaInicio.Text;
            }
        }

        public string DataFinal
        {
            get
            {
                if (rbPeriodoDefinido.Checked)
                {
                    DateTime data;

                    switch (ddlPeriodoSimples.SelectedValue)
                    {
                        case "1":
                            //Hoje:
                            return string.Format("{0:dd/MM/yyyy}", DateTime.Now);
                        case "2":
                            //Esta semana
                            data = DateTime.Now.AddDays(-(int)DateTime.Now.DayOfWeek);
                            return string.Format("{0:dd/MM/yyyy}", data.AddDays(6));
                        case "3":
                            //Semana passada
                            data = DateTime.Now.AddDays(-((int)DateTime.Now.DayOfWeek + 7));
                            return string.Format("{0:dd/MM/yyyy}", data.AddDays(6));
                        case "4":
                            //Este mês
                            data = DateTime.Now;
                            return string.Format("{0:00}/{1:00}/{2:0000}", DateTime.DaysInMonth(data.Year, data.Month), data.Month, data.Year);
                        case "5":
                            //Mês passado
                            data = DateTime.Now.AddMonths(-1);
                            return string.Format("{0:00}/{1:00}/{2:0000}", DateTime.DaysInMonth(data.Year, data.Month), data.Month, data.Year);
                        case "6":
                            //Últimos três meses
                            return string.Format("{0:dd/MM/yyyy}", DateTime.Now);
                        default:
                            //Todos:
                            return string.Format("{0:dd/MM/yyyy}", "31/12/9999");
                    }
                }
                return txtDataPesquisaFim.Text;
            }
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
                //Limpa Grid de Notícias
                grdNoticias.SelectedIndex = -1;
                grdNoticias.PageIndex = 0;
                ValidarBusca();
                lblTitulo.Text = "Listagem de Notícias";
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
            this.txtTituloPesquisa.Focus();
            lblTitulo.Text = "Notícias";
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

            if (grdNoticias.PageCount < num_fim)
                num_fim = grdNoticias.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }
            rptPagerNoticia.DataSource = tab;
            rptPagerNoticia.DataBind();
        }

        protected void rptPagerNoticia_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int pagina = -1;
            bool atualizar = false;

            LimparMensagemDeErro();
            grdNoticias.SelectedIndex = -1;//LinhaSelecionada =

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = grdNoticias.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = grdNoticias.PageIndex + 1;
                    atualizar = pagina < grdNoticias.PageCount;
                    break;
            }

            if (atualizar)
                grdNoticias.PageIndex = pagina;

            grdNoticias.DataSource = listaNoticiaGlobal;
            grdNoticias.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdNoticias.PageIndex.ToString()));
        }

        #endregion

        private string ObterRegistro(Noticias Noticia)
        {
            System.Reflection.PropertyInfo[] pis = Noticia.GetType().GetProperties();

            string registro = "";
            string coluna = "";

            foreach (System.Reflection.PropertyInfo p in pis)
            {
                if (!(p.PropertyType.IsInterface) && (p.PropertyType.IsSealed))
                {
                    coluna = string.Format("{0}: {1} | ", p.Name, p.GetValue(Noticia, null));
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
                GestorDeNoticia GestorDeNoticia = new GestorDeNoticia();
                Noticias apagaNoticia = GestorDeNoticia.BuscaNoticia(int.Parse(lblIdNoticia.Text));
                if (apagaNoticia != null)
                {
                    GestorDeNoticia.Excluir(apagaNoticia);
                    listaNoticiaGlobal.Remove(apagaNoticia); // aqui
                    MostrarMensagemDeSucesso("A Notícias foi excluída com sucesso.");

                    grdNoticias.SelectedIndex = -1;
                    grdNoticias.DataSource = null;
                }
                else
                {
                    throw new ArgumentException("A Notícias Não pode ser Excluída");
                }
                //listaNoticiaGlobal = GestorDeNoticia.BuscaNoticia(); // Problema na exclusão da lista acima
                CarregaGrid();
                lblIdNoticia.Text = string.Empty;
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
            lblIdNoticia.Text = string.Empty;
            txtTituloNoticia.Text = string.Empty;
            //editNoticia.Content = string.Empty;
            editNoticia.Text = string.Empty;
            txtDataPesquisaInicio.Text = string.Empty;
            txtDataPesquisaFim.Text = string.Empty;
            txtDataPesquisaInicio.Enabled = false;
            txtDataPesquisaFim.Enabled = false;
            txtData.Text = DateTime.Now.Date.ToString(); //string.Empty;
            btnInserir.Visible = true;

            //ddlTipoAcesso.SelectedIndex = -1;
            rblSituacao.SelectedIndex = 0;
        }

        private void ValidarPesquisa()
        {
            int codigoNoticia = grdNoticias.SelectedIndex >= 0 ? int.Parse(grdNoticias.DataKeys[grdNoticias.SelectedIndex].Value.ToString()) : -1;

            if (codigoNoticia < 0)
                throw new ArgumentException("Selecione uma Notícia.");
        }

        protected void grdNoticias_SelectedIndexChanged(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
        }

        protected void grdNoticias_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowIndex >= 0)
                {
                    Noticias autorizacao = listaNoticiaGlobal[e.Row.RowIndex + (grdNoticias.PageIndex * 5)];

                    if (autorizacao != null)
                    {
                        e.Row.Cells[4].Text = int.Parse(autorizacao.Status.ToString()) == 1 ? "ATIVA" : "INATIVA";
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
                if (listaNoticiaGlobal.Count() > 0)
                {
                    grdNoticias.DataSource = listaNoticiaGlobal;
                    grdNoticias.DataBind();
                }
                else
                {
                    grdNoticias.DataSource = null;
                    grdNoticias.DataBind();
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
                lblIdNoticia.Text = grdNoticias.DataKeys[grdNoticias.SelectedIndex].Value.ToString();

                //Abrir uma janela em popup solicitando confirmacao:
                BoxConfirmarExclusao.ExibirMensagem("Você tem certeza que deseja excluir esta Notícia?");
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
                GestorDeNoticia GestorDeNoticia = new GestorDeNoticia();
                Noticias atualizaNoticia = new Noticias();
                atualizaNoticia = GestorDeNoticia.BuscaNoticia(int.Parse(grdNoticias.DataKeys[grdNoticias.SelectedIndex].Value.ToString()));

                //CarregaGrid();
                lblIdNoticia.Text = atualizaNoticia.IdNoticias.ToString();
                txtTituloNoticia.Text = atualizaNoticia.Titulo;
                //CarregarComboTipoAcesso(ddlTipoAcesso);
                //ddlTipoAcesso.SelectedValue = atualizaNoticia.IdTipoAcesso.ToString();
                rblSituacao.SelectedValue = atualizaNoticia.Status.ToString();
                txtData.Text = atualizaNoticia.DataNoticias.ToString();
                //editNoticia.Content = atualizaNoticia.Noticias.ToString();
                editNoticia.Text = atualizaNoticia.Noticia.ToString();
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
            GestorDeNoticia GestorDeNoticia = new GestorDeNoticia();
            btnEditar.Visible = false;

            grdNoticias.SelectedIndex = -1;
            grdNoticias.PageIndex = 0;
            List<Noticias> listaNoticia = new List<Noticias>();

            if (txtTituloPesquisa.Text != "")
            {
                //filtro por Titulo e 
                listaNoticia = GestorDeNoticia.BuscaNoticiaFiltro(txtTituloPesquisa.Text, DateTime.Parse(DataInicial), DateTime.Parse(DataFinal));
            }
            else
                //todos
                listaNoticia = GestorDeNoticia.BuscaNoticiaData(DateTime.Parse(DataInicial), DateTime.Parse(DataFinal));

            //Ativar os botões de edição e exclusão se houver registros.
            btnExcluir.Visible = listaNoticia != null && listaNoticia.Count > 0;
            btnEditar.Visible = listaNoticia != null && listaNoticia.Count > 0;

            listaNoticiaGlobal = null;
            listaNoticiaGlobal = listaNoticia;
            grdNoticias.DataSource = null;

            //Exibe a listagem
            grdNoticias.DataSource = listaNoticia;
            grdNoticias.PageIndex = 0;
            grdNoticias.SelectedIndex = -1;
            grdNoticias.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdNoticias.PageIndex.ToString()));

            //txtEmailPesquisa.Text = string.Empty;
            //ddlTipoAcessoPesquisa.SelectedIndex = -1;
            //rblSituacaoPesquisa.SelectedIndex = -1;
        }

        #endregion

        #region Tela de Editar/Inserir um Usuário

        void CarregarComboTipoAcesso(DropDownList ddlTipo)
        {
            ddlTipo.Items.Clear();
            ddlTipo.Items.Add(new ListItem("SELECIONE UM TIPO DE ACESSO", "0"));
            ddlTipo.SelectedIndex = -1;

            GestorDeTipoAcesso GestorDeTipoAcesso = new GestorDeTipoAcesso();

            ddlTipo.DataSource = GestorDeTipoAcesso.BuscaTipoAcesso();
            ddlTipo.DataBind();
        }

        private void ValidaCampos()
        {
            if (string.IsNullOrEmpty(txtTituloNoticia.Text))
                throw new ArgumentException("Informe o Título da Notícia.");

            //if (ddlTipoAcesso.SelectedIndex < 1)
            //    throw new ArgumentException("Selecione um Tipo de Acesso.");

            if (string.IsNullOrEmpty(txtData.Text) || txtData.Text == "__/__/____")
                throw new ArgumentException("Informe a Data de Saída da Solicitação.");

            //if (string.IsNullOrEmpty(editNoticia.Content))
            if (string.IsNullOrEmpty(editNoticia.Text))
                throw new ArgumentException("Informe a Notícia.");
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
                GestorDeNoticia GestorDeNoticia = new GestorDeNoticia();

                ValidaCampos();

                Noticias novoNoticia;

                switch (StatusAtualDaTela)
                {
                    case StatusTela.TL_INSERCAO:
                        novoNoticia = new Noticias();
                        novoNoticia.Titulo = txtTituloNoticia.Text.ToUpper();
                        //novoNoticia.IdTipoAcesso = int.Parse(ddlTipoAcesso.SelectedValue.ToString());
                        novoNoticia.IdTipoAcesso = 1;
                        novoNoticia.Status = int.Parse(rblSituacao.SelectedValue.ToString());
                        //novoNoticia.Noticias = editNoticia.Content;
                        novoNoticia.Noticia = editNoticia.Text;
                        novoNoticia.DataNoticias = DateTime.Parse(this.txtData.Text);
                        novoNoticia.Prioridade = 1;
                        GestorDeNoticia.Inserir(novoNoticia);
                        txtTituloPesquisa.Text = string.Empty; // Limpa campo do Filtro na busca
                        break;

                    case StatusTela.TL_EDICAO:
                        novoNoticia = GestorDeNoticia.BuscaNoticia(int.Parse(lblIdNoticia.Text));
                        novoNoticia.Titulo = txtTituloNoticia.Text.ToUpper();
                        //novoNoticia.IdTipoAcesso = int.Parse(ddlTipoAcesso.SelectedValue.ToString());
                        novoNoticia.IdTipoAcesso = 1;
                        novoNoticia.Status = int.Parse(rblSituacao.SelectedValue.ToString());
                        //novoNoticia.Noticias = editNoticia.Content;
                        novoNoticia.Noticia = editNoticia.Text;
                        novoNoticia.DataNoticias = DateTime.Parse(this.txtData.Text);
                        GestorDeNoticia.Atualizar(novoNoticia);
                        break;
                }
                lblTitulo.Text = "Listagem de Notícias";
                MostrarMensagemDeSucesso("A Notícia foi salva com sucesso.");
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
            //CarregarComboTipoAcesso(ddlTipoAcesso);

            switch (StatusAtualDaTela)
            {
                case StatusTela.TL_INSERCAO:
                    lblTitulo.Text = "Cadastro de Notícia";
                    txtTituloNoticia.Enabled = true;
                    this.txtTituloNoticia.Focus();
                    break;
                case StatusTela.TL_EDICAO:
                    lblTitulo.Text = "Edição de Notícia";
                    txtTituloNoticia.Enabled = true;
                    this.txtTituloNoticia.Focus();
                    break;
            }
            btnInserir.Visible = false;
        }

        #endregion
    }
}