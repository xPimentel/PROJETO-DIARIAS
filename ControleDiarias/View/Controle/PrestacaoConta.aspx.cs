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
using ControleDiarias.View.Cadastro;

namespace ControleDiarias.View.Controle
{
    /// <summary>
    /// Tela responsável por Cadastrar, Editar e Excluir uma Diária.
    /// </summary>
    public partial class PrestacaoConta : System.Web.UI.Page
    {
        #region Estados

        private void LimparMensagemDeErro()
        {
            //if (_status_atual == StatusTela.ERRO)
            //    _status_atual = _status_anterior;
            //if (_status_atual != StatusTela.SUCESSO)
            Master.CleanMensagemHtml();
        }

        private void MostrarMensagemDeSucesso(string mensagem_sucesso)
        {
            //_status_anterior = _status_atual;
            //_status_atual = StatusTela.SUCESSO;
            Master.ShowMensagemHtml(mensagem_sucesso, TipoMensagem.msgOK);
        }

        private void MostrarMensagemDeErro(string mensagem_erro)
        {
            //_status_anterior = _status_atual;
            //_status_atual = StatusTela.ERRO;
            Master.ShowMensagemHtml(mensagem_erro, TipoMensagem.msgErro);
        }

        private void MostrarMensagemDeAlerta(string mensagem_alerta)
        {
            //_status_anterior = _status_atual;
            //_status_atual = StatusTela.ERRO;
            Master.ShowMensagemHtml(mensagem_alerta, TipoMensagem.msgAlerta);
        }

        //public enum Status
        //{
        //    EmAnalise = 1, Aprovada = 2, ComPendencia = 3, Reprovada = 4, Cancelada = 5
        //}

        public StatusTela StatusAtualDaTela
        {
            get
            {
                return _status_atual;
            }
            set
            {
                LimparMensagemDeErro();

                switch (_status_atual = value)
                {
                    case StatusTela.TL_BUSCA:
                        pnlPesquisa.Visible = true;
                        pnlListagem.Visible = false;
                        pnlAnalise.Visible = false;
                        pnlCorregedoria.Visible = false;
                        pnlCadastroItens.Visible = false;
                        pnlBotoesPretacao.Visible = false;
                        CarregarTelaBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = true;
                        pnlAnalise.Visible = false;
                        pnlCorregedoria.Visible = false;
                        pnlCadastroItens.Visible = false;
                        pnlBotoesPretacao.Visible = false;
                        CarregarTelaNavegacao();
                        break;
                    case StatusTela.TL_INSERCAO:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = false;
                        pnlAnalise.Visible = true;
                        pnlIncluirPendencia.Visible = false;
                        pnlCadastroItens.Visible = true;
                        pnlBotoesPretacao.Visible = true;
                        CarregarTelaInsercaoEdicao();
                        break;
                    case StatusTela.TL_INSERCAO2:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = false;
                        pnlAnalise.Visible = true;
                        pnlCorregedoria.Visible = false;
                        pnlIncluirPendencia.Visible = true;
                        pnlCadastroItens.Visible = false;
                        pnlBotoesPretacao.Visible = true;
                        CarregarTelaInsercaoEdicaoPendencia();
                        break;
                    case StatusTela.TL_EDICAO:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = false;
                        pnlAnalise.Visible = true;
                        pnlCorregedoria.Visible = false;
                        pnlIncluirPendencia.Visible = true;
                        pnlCadastroItens.Visible = false;
                        pnlBotoesPretacao.Visible = true;
                        break;
                }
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

            //Verifica se leu todas as noticias
            if (!Master.LeuTodasNoticias)
            {
                Response.Redirect("~/Default.aspx");
            }

            if (!Page.IsPostBack)
            {
                StatusAtualDaTela = StatusTela.TL_BUSCA;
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

        private List<ServidorDiaria> listaServidorDiariaGlobal
        {
            get
            {
                return (List<ServidorDiaria>)Session["listaServidorDiariaGlobal"];
            }
            set
            {
                Session["listaServidorDiariaGlobal"] = value;
            }
        }

        private List<PendenciaDiaria> listaPendenciaDiariaGlobal
        {
            get
            {
                return (List<PendenciaDiaria>)Session["listaPendenciaDiariaGlobal"];
            }
            set
            {
                Session["listaPendenciaDiariaGlobal"] = value;
            }
        }

        private List<PendenciaDiaria> listaPendenciaGlobal
        {
            get
            {
                return (List<PendenciaDiaria>)Session["listaPendenciaGlobal"];
            }
            set
            {
                Session["listaPendenciaGlobal"] = value;
            }
        }

        //static List<PendenciaDiaria> listaPendenciaGlobal = new List<PendenciaDiaria>();

        #endregion

        #region Tela de Busca de Prestação de Contas

        public int fValidaCpfs(string CPF)
        {
            try
            {
                CPF = CPF.Substring(0, 14);
                if (!Validacoes.ValidaCPF(CPF))
                {
                    return 0;
                }
                return 1;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                return 0;
            }
        }

        void DestacaCPFInvalidoPesquisa()
        {
            for (int i = 1; i < ddlServidorPesquisa.Items.Count; i++)
            {
                string dados = ddlServidorPesquisa.Items[i].Text;
                if (fValidaCpfs(dados.Substring(0, 14)) == 0)
                    ddlServidorPesquisa.Items[i].Attributes.Add("style", "color:red");
                else
                    ddlServidorPesquisa.Items[i].Attributes.Add("style", "color:back");
            }
        }

        void ValidarPesquisa()
        {
            if (ddlServidorPesquisa.SelectedIndex < 1)
                throw new ArgumentException("Favor selecionar um Servidor.");
        }

        void LimparCamposTelaBusca(bool value)
        {
            if (value)
            {
                ddlServidorPesquisa.Items.Clear();
                ddlServidorPesquisa.Items.Add(new ListItem("SELECIONE UM SERVIDOR", "0"));
                ddlServidorPesquisa.SelectedIndex = -1;
            }
            else
            {
                ddlServidorPesquisa.SelectedIndex = -1;
            }
        }

        void CarregarComboServidor()
        {
            ddlServidorPesquisa.Items.Clear();
            ddlServidorPesquisa.Items.Add(new ListItem("SELECIONE UM SERVIDOR", "0"));

            GestorDeServidor GestorDeServidor = new GestorDeServidor();
            foreach (var r in GestorDeServidor.BuscaServidor())
                ddlServidorPesquisa.Items.Add(new ListItem(string.Format("{0} - {1}", r.CPF, r.Nome), r.IdServidor.ToString()));
            DestacaCPFInvalidoPesquisa();
        }

        protected void ddlServidorPesquisa_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.btnPesquisar.Focus();
        }

        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                if ((fValidaCpfs(ddlServidorPesquisa.SelectedItem.ToString()) == 1) | (ddlServidorPesquisa.SelectedIndex == 0))
                {
                    ValidarPesquisa();
                    lblTitulo.Text = "Listagem de Diárias com Prestação de Contas";
                    StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
                    grdDiarias.Visible = true;
                }
                else
                {
                    MostrarMensagemDeErro("Favor alterar o CPF do funcionário, pois o mesmo está errado");
                    grdDiarias.Visible = false;
                    DestacaCPFInvalidoPesquisa();
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                DestacaCPFInvalidoPesquisa();
            }
        }

        void CarregarTelaBusca()
        {
            lblTitulo.Text = "Pesquisa de Diárias com Prestação de Contas";
            LimparCamposTelaBusca(true);
            CarregarComboServidor();
            this.ddlServidorPesquisa.Focus();
        }

        #endregion

        #region Tela de Listagem de Prestação de Contas

        #region Paginação

        void CarregarBarraDePaginacaoListagem(int pg)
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

            if (grdDiarias.PageCount < num_fim)
                num_fim = grdDiarias.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }
            rptPagerListagem.DataSource = tab;
            rptPagerListagem.DataBind();
        }

        protected void rptPagerListagem_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int pagina = -1;
            bool atualizar = false;

            LimparMensagemDeErro();
            grdDiarias.SelectedIndex = -1;//LinhaSelecionada =

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = grdDiarias.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = grdDiarias.PageIndex + 1;
                    atualizar = pagina < grdDiarias.PageCount;
                    break;
            }

            if (atualizar)
                grdDiarias.PageIndex = pagina;

            grdDiarias.DataSource = listaServidorDiariaGlobal;
            grdDiarias.DataBind();
            CarregarBarraDePaginacaoListagem(int.Parse(grdDiarias.PageIndex.ToString()));
        }

        #endregion

        #region Excluir

        protected void BoxConfirmarExclusao_Confirmada(object sender, EventArgs e)
        {
            try
            {
                GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                ServidorDiaria apagaServidorDiaria = ServidorDiaria.BuscaServidorDiaria(int.Parse(lblIdServidorDiaria.Text));
                GestorDeDiariaPendente PendenciaDiaria = new GestorDeDiariaPendente();

                GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                LogTransacao novaTransacao = new LogTransacao();

                foreach (PendenciaDiaria itemPend in PendenciaDiaria.BuscaPorServidorDiaria(int.Parse(ServidorDiaria.BuscaServidorDiaria(int.Parse(lblIdServidorDiaria.Text)).IdServidorDiaria.ToString()))) // Loop para ler as Pendências da Diárias do processo.
                {
                    try
                    {
                        PendenciaDiaria.Excluir(itemPend); // Exclui a Pendência da Diária.

                        //Gera log
                        novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                        novaTransacao.Transacao = "Exclusão";
                        novaTransacao.Tabela = "PendenciaDiaria";
                        novaTransacao.Pagina = Request.Url.ToString();
                        novaTransacao.IdPendenciaDiaria = itemPend.IdPendenciaDiaria;
                        novaTransacao.Registro = Master.ObterRegistro<PendenciaDiaria>(itemPend);
                        novaTransacao.DataTransacao = DateTime.Now;
                        GestorDeLogTransacao.Inserir(novaTransacao);
                    }
                    catch
                    { }
                }
                var item = ServidorDiaria.BuscaServidorDiaria(int.Parse(lblIdServidorDiaria.Text));

                //Gera log
                novaTransacao = new LogTransacao();
                novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                novaTransacao.Transacao = "Exclusão";
                novaTransacao.Tabela = "ServidorDiaria";
                novaTransacao.Pagina = Request.Url.ToString();
                novaTransacao.IdDiaria = item.IdDiaria;
                novaTransacao.IdServidorDiaria = item.IdServidorDiaria;
                novaTransacao.IdServidor = item.IdServidor;
                novaTransacao.IdSolicitacao = item.IdSolicitacaoDiaria == null ? null : item.IdSolicitacaoDiaria;
                novaTransacao.Processo = item.Diaria.Processo.ToString();
                novaTransacao.Registro = Master.ObterRegistro<ServidorDiaria>(item);
                novaTransacao.DataTransacao = DateTime.Now;

                ServidorDiaria.Excluir(item); // Exclui a Diária do processo.

                //listaServidorDiariaGlobal.Remove(apagaServidorDiaria); // Exclui a Diária da lista.
                listaServidorDiariaGlobal = ServidorDiaria.BuscaPorBaixa(2, int.Parse(ddlServidorPesquisa.SelectedValue));

                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
                MostrarMensagemDeSucesso("Exclusão de Diária efetuada com sucesso.");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        private void CarregaGrid()
        {
            try
            {
                if (listaServidorDiariaGlobal != null && listaServidorDiariaGlobal.Count() > 0)
                {
                    grdDiarias.DataSource = listaServidorDiariaGlobal;
                    grdDiarias.DataBind();
                }
                else
                {
                    grdDiarias.DataSource = null;
                    grdDiarias.DataBind();
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void grdDiarias_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdDiarias.SelectedIndex = -1;
            grdDiarias.DataSource = listaServidorDiariaGlobal;
            grdDiarias.PageIndex = e.NewPageIndex;
            grdDiarias.DataBind();
        }

        protected void grdDiarias_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            lblIdServidorDiaria.Text = grdDiarias.DataKeys[e.RowIndex].Values[0].ToString();
            StatusAtualDaTela = StatusTela.TL_EXCLUSAO;
        }

        protected void grdDiarias_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            try
            {
                ServidorDiaria autorizacao = listaServidorDiariaGlobal[e.NewSelectedIndex];
                btnAnalisar.Visible = true;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void grdDiarias_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowIndex >= 0)
                {
                    ServidorDiaria autorizacao = listaServidorDiariaGlobal[e.Row.RowIndex + (grdDiarias.PageIndex * 5)];

                    if (autorizacao != null)
                    {
                        e.Row.Cells[2].Text = autorizacao.Diaria.Processo;
                        e.Row.Cells[3].Text = autorizacao.Servidor.CPF + ' ' + autorizacao.Servidor.Nome;
                        e.Row.Cells[4].Text = autorizacao.TipoPrestouConta.Descricao;
                        e.Row.Cells[5].Text = autorizacao.TipoBaixa.Descricao;
                        e.Row.Cells[7].Text = int.Parse(autorizacao.Status.ToString()) == 1 ? "Em Análise" : int.Parse(autorizacao.Status.ToString()) == 2 ? "Aprovada" : int.Parse(autorizacao.Status.ToString()) == 3 ? "Com Pendência" : int.Parse(autorizacao.Status.ToString()) == 4 ? "Reprovado" : "Cancelado";
                        e.Row.Cells[8].Text = autorizacao.IdServidorDiaria.ToString();
                    }
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnVoltarPesquisa_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        protected void btnAnalisar_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                int codigoServidorDiaria = grdDiarias.SelectedIndex >= 0 ? int.Parse(grdDiarias.DataKeys[grdDiarias.SelectedIndex].Value.ToString()) : -1;

                if (codigoServidorDiaria < 0)
                    throw new ArgumentException("Favor selecionar uma diária.");

                lblIdServidorDiaria.Text = codigoServidorDiaria.ToString();
                lblTitulo.Text = "Análise da Prestação de Contas";
                StatusAtualDaTela = StatusTela.TL_INSERCAO;
            }
            catch (ArgumentException error)
            {
                MostrarMensagemDeErro(error.Message);
            }
        }

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                int codigoServidorDiaria = grdDiarias.SelectedIndex >= 0 ? int.Parse(grdDiarias.DataKeys[grdDiarias.SelectedIndex].Value.ToString()) : -1;

                if (codigoServidorDiaria < 0)
                    throw new ArgumentException("Favor selecionar uma diária.");

                lblIdServidorDiaria.Text = codigoServidorDiaria.ToString();

                //Abrir uma janela em popup solicitando confirmacao:
                BoxConfirmarExclusao.ExibirMensagem("Tem certeza que deseja excluir esta diária?");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                DestacaCPFInvalidoPesquisa();
            }
        }

        void CarregarTelaNavegacao()
        {
            lblIdServidorDiaria.Text = string.Empty;

            grdDiarias.SelectedIndex = -1;
            grdDiarias.PageIndex = 0;
            List<ServidorDiaria> listaServidorDiaria = new List<ServidorDiaria>();

            GestorDeDiaria Diaria = new GestorDeDiaria();

            if (ddlServidorPesquisa.SelectedIndex > 0)
            {
                listaServidorDiaria = Diaria.BuscaPorBaixa(2, int.Parse(ddlServidorPesquisa.SelectedValue));//.Where(pnlCadastro => pnlCadastro.IdServidor == int.Parse(ddlServidorPesquisa.SelectedValue)).ToList();// db.ServidorDiaria.ToList();
            }

            btnAnalisar.Visible = listaServidorDiaria != null && listaServidorDiaria.Count > 0;
            btnExcluir.Visible = listaServidorDiaria != null && listaServidorDiaria.Count > 0;

            listaServidorDiariaGlobal = listaServidorDiaria;
            CarregaGrid();
            CarregarBarraDePaginacaoListagem(int.Parse(grdDiarias.PageIndex.ToString()));
        }

        #endregion

        #region Tela de Edição/Inserir de Prestação de Contas

        #region Paginação

        void CarregarBarraDePaginacaoPendencia(int pg)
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

            if (grdPendencia.PageCount < num_fim)
                num_fim = grdPendencia.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }
            rptPagerPendencia.DataSource = tab;
            rptPagerPendencia.DataBind();
        }

        protected void rptPagerPendencia_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int pagina = -1;
            bool atualizar = false;

            LimparMensagemDeErro();
            grdPendencia.SelectedIndex = -1;//LinhaSelecionada =

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = grdPendencia.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = grdPendencia.PageIndex + 1;
                    atualizar = pagina < grdPendencia.PageCount;
                    break;
            }

            if (atualizar)
                grdPendencia.PageIndex = pagina;

            grdPendencia.DataSource = listaPendenciaGlobal;
            grdPendencia.DataBind();
            CarregarBarraDePaginacaoListagem(int.Parse(grdPendencia.PageIndex.ToString()));
        }

        #endregion

        #region Excluir

        protected void BoxConfirmarExclusaoPend_Confirmada(object sender, EventArgs e)
        {
            try
            {
                GestorDeDiariaPendente PendenciaDiaria = new GestorDeDiariaPendente();

                GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                LogTransacao novaTransacao = new LogTransacao();

                if (cbxExcluirTodos.Checked)
                {
                    foreach (PendenciaDiaria itemPend in PendenciaDiaria.BuscaPorServidorDiaria(int.Parse(lblIdServidorDiaria.Text))) // Loop para ler as Pendências da Diárias do processo.
                    {
                        try
                        {
                            PendenciaDiaria.Excluir(itemPend); // Exclui a Pendência da Diária.

                            //Gera log
                            novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                            novaTransacao.Transacao = "Exclusão";
                            novaTransacao.Tabela = "PendenciaDiaria";
                            novaTransacao.Pagina = Request.Url.ToString();
                            novaTransacao.IdPendenciaDiaria = itemPend.IdPendenciaDiaria;
                            novaTransacao.Registro = Master.ObterRegistro<PendenciaDiaria>(itemPend);
                            novaTransacao.DataTransacao = DateTime.Now;
                            GestorDeLogTransacao.Inserir(novaTransacao);
                        }
                        catch
                        { }
                    }
                }
                else
                {
                    var itemPendencia = PendenciaDiaria.BuscaPendenciaDiaria(int.Parse(lblIdPendencia.Text));
                    PendenciaDiaria.Excluir(itemPendencia);// Exclui a Pendências da Diária.

                    //Gera log
                    novaTransacao = new LogTransacao();
                    novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                    novaTransacao.Transacao = "Exclusão";
                    novaTransacao.Tabela = "PendenciaDiaria";
                    novaTransacao.Pagina = Request.Url.ToString();
                    novaTransacao.IdPendenciaDiaria = itemPendencia.IdPendenciaDiaria;
                    novaTransacao.Registro = Master.ObterRegistro<PendenciaDiaria>(itemPendencia);
                    novaTransacao.DataTransacao = DateTime.Now;
                    GestorDeLogTransacao.Inserir(novaTransacao);
                }

                //Atualizar Status da diária para em análise caso não exista mais pendências.              
                listaPendenciaGlobal = new GestorDeDiariaPendente().BuscaPorServidorDiaria(int.Parse(lblIdServidorDiaria.Text));

                if (!(listaPendenciaGlobal != null && listaPendenciaGlobal.Count > 0))
                {
                    ServidorDiaria upServidorDiaria;
                    GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                    upServidorDiaria = ServidorDiaria.BuscaServidorDiaria(int.Parse(lblIdServidorDiaria.Text));
                    upServidorDiaria.DataAtualizacao = DateTime.Now;// Data de Atualização
                    upServidorDiaria.Status = (int)Status.EmAnalise;
                    ServidorDiaria.Atualizar(upServidorDiaria);

                    //Gera log
                    novaTransacao = new LogTransacao();
                    novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                    novaTransacao.Transacao = "Edição";
                    novaTransacao.Tabela = "ServidorDiaria";
                    novaTransacao.Pagina = Request.Url.ToString();
                    novaTransacao.IdDiaria = upServidorDiaria.IdDiaria;
                    novaTransacao.IdServidorDiaria = upServidorDiaria.IdServidorDiaria;
                    novaTransacao.IdServidor = upServidorDiaria.IdServidor;
                    novaTransacao.IdSolicitacao = upServidorDiaria.IdSolicitacaoDiaria == null ? null : upServidorDiaria.IdSolicitacaoDiaria;
                    novaTransacao.Processo = upServidorDiaria.Diaria.Processo.ToString();
                    novaTransacao.Registro = Master.ObterRegistro<ServidorDiaria>(upServidorDiaria);
                    novaTransacao.DataTransacao = DateTime.Now;
                    GestorDeLogTransacao.Inserir(novaTransacao);
                }
                StatusAtualDaTela = StatusTela.TL_INSERCAO;
                MostrarMensagemDeSucesso("Exclusão da Pendência(s) efetuada com sucesso.");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        private void LimparCamposTelaEdicao()
        {
            txtDataAprovacao.Text = string.Empty;
            txtDataReprovacao.Text = string.Empty;
            //txtDescricao.Text = string.Empty;
            txtDtSolicitacao.Text = string.Empty;
            txtObservacao.Text = string.Empty;
            txtDataSaida.Text = string.Empty;
            txtDataEntrada.Text = string.Empty;
            txtDtResposta.Text = "__/__/____";
            cbxExcluirTodos.Checked = false;
            txtDataPrestacaoContas.Enabled = true;
            rblStatus.Enabled = true;
        }

        private void LimparSelecaoTelaEdicao()
        {
            //Limpa Grid de Pendências
            grdPendencia.SelectedIndex = -1;
            grdPendencia.DataSource = null;

            rblStatus.SelectedIndex = -1;
            rblStatus.Items[0].Enabled = true;  //Status Aprovado
            rblStatus.Items[2].Enabled = false; //Status Reprovado
        }

        private void HabilitarEdicao()
        {
            dvAprovacao.Visible = false;
            dvReprovacao.Visible = false;
            dvObs.Visible = false;
            btnAnalisar.Visible = false;
            btnNovaPendencia.Visible = false;
            cbxExcluirTodos.Visible = false;
            btnEditarPendencia.Visible = false;
            btnExcluirPendencia.Visible = false;
            grdPendencia.Columns[0].Visible = false;

            pnlCorregedoria.Visible = false;
        }

        private void HabilitarTelaPorStatus(int Status)
        {
            if (Status == 3) // Se a diária tiver com status de pendência
            {
                grdPendencia.Columns[0].Visible = true;
                btnNovaPendencia.Visible = true;
                cbxExcluirTodos.Visible = listaPendenciaGlobal != null && listaPendenciaGlobal.Count > 0 && listaPendenciaGlobal[0].IdServidorDiaria != -1;
                btnEditarPendencia.Visible = listaPendenciaGlobal != null && listaPendenciaGlobal.Count > 0 && listaPendenciaGlobal[0].IdServidorDiaria != -1;
                btnExcluirPendencia.Visible = listaPendenciaGlobal != null && listaPendenciaGlobal.Count > 0 && listaPendenciaGlobal[0].IdServidorDiaria != -1;
                rblStatus.SelectedIndex = 1;
            }
            if (Status == 4) // Se a diária tiver com status de reprovação
            {
                pnlCadastroItens.Visible = true;
                pnlIncluirPendencia.Visible = false;
                dvAprovacao.Visible = false;
                dvReprovacao.Visible = true;
                dvObs.Visible = true;
                rblStatus.SelectedIndex = 2;
                //this.txtDataReprovacao.Focus();
            }
        }

        private void ValidaPesquisa()
        {
            if (ddlServidorPesquisa.SelectedIndex == 0)
                throw new ArgumentException("Favor selecionar um servidor para realizar a pesquisa.");
        }

        private void ValidaCampos(int IdTipoPrestouConta)
        {
            if (string.IsNullOrEmpty(txtNomeServidorDiaria.Text))
                throw new ArgumentException("Informe o Nome do Servidor.");

            if (rblStatus.SelectedIndex < 0)
            {
                throw new ArgumentException("Informe uma Opção de Status.");
            }
            else
            {
                DateTime resultado = DateTime.MinValue;
                if (int.Parse(rblStatus.SelectedValue) == 2)
                {
                    if (string.IsNullOrEmpty(txtDataAprovacao.Text) || txtDataAprovacao.Text == "__/__/____")
                        throw new ArgumentException("Informe a Data de Aprovação da Prestação de Contas do Servidor.");
 
                    if (!DateTime.TryParse(txtDataAprovacao.Text, out resultado)) 
                        throw new ArgumentException("Data inválida.");    
                }

                else

                    if (int.Parse(rblStatus.SelectedValue) == 4)
                    {
                        if (string.IsNullOrEmpty(txtDataReprovacao.Text) || txtDataReprovacao.Text == "__/__/____")
                            throw new ArgumentException("Informe a Data de Reprovação da Prestação de Contas do Servidor.");

                        if (!DateTime.TryParse(txtDataReprovacao.Text, out resultado))
                            throw new ArgumentException("Data inválida.");   

                        if (string.IsNullOrEmpty(txtObservacao.Text))
                            throw new ArgumentException("Informe uma Observação sobre a Reprovação da Prestação de Contas do Servidor.");
                    }

                    else
                        if (int.Parse(rblStatus.SelectedValue) == 3 && StatusAtualDaTela != StatusTela.TL_INSERCAO)
                        {
                            //if (string.IsNullOrEmpty(txtDescricao.Text))
                            if (ddlDescricaoPendencia.SelectedIndex < 1)
                                throw new ArgumentException("Informe uma Descrição para Pendência da Diária do Servidor.");

                            if (string.IsNullOrEmpty(txtDtSolicitacao.Text) || txtDtSolicitacao.Text == "__/__/____")
                                throw new ArgumentException("Informe a Data de Solicitação da Pendência da Diária do Servidor.");

                            if (!DateTime.TryParse(txtDtSolicitacao.Text, out resultado))
                                throw new ArgumentException("Data inválida.");  
                        }
                        else
                            if (listaPendenciaGlobal[0].IdServidorDiaria == -1) // Verifica se a lista de Pendências esta vazia.
                                throw new ArgumentException("Informe uma Pendência da Diária do Servidor.");
            }

            if (int.Parse(rblStatus.SelectedValue) != 3) // Não verificar o preenchimento do campo de Data Prestação Contas em caso de Pedência
                if (string.IsNullOrEmpty(txtDataPrestacaoContas.Text) || txtDataPrestacaoContas.Text == "__/__/____")
                    throw new ArgumentException("Informe a Data em que o Servidor Prestou Contas.");

            if (IdTipoPrestouConta == 5)
            {
                if (string.IsNullOrEmpty(txtDataEntrada.Text) || txtDataEntrada.Text == "__/__/____")
                    throw new ArgumentException("Informe a Data de Entrada da Corregedoria.");

                if (string.IsNullOrEmpty(txtDataSaida.Text) || txtDataSaida.Text == "__/__/____")
                    throw new ArgumentException("Informe a Data de Saída da Corregedoria.");

                DateTime resultado = DateTime.MinValue;
                if ((!DateTime.TryParse(txtDataEntrada.Text, out resultado)) || (!DateTime.TryParse(txtDataSaida.Text, out resultado)))
                    throw new ArgumentException("Data inválida.");    
            }
        }

        private void AtualizaCamposTelaPendencia(ServidorDiaria ServidorDiaria)
        {
            if (ServidorDiaria.DataPrestacao.HasValue)
                txtDataPrestacaoContas.Text = ServidorDiaria.DataPrestacao.Value.ToShortDateString();
            else
                txtDataPrestacaoContas.Text = string.Empty;

            if (ServidorDiaria.DataReprovacao.HasValue)
                txtDataReprovacao.Text = ServidorDiaria.DataReprovacao.Value.ToShortDateString();
            else
                txtDataReprovacao.Text = string.Empty;

            if (!string.IsNullOrEmpty(ServidorDiaria.Observacao))
                txtObservacao.Text = ServidorDiaria.Observacao.ToString();
            else
                txtObservacao.Text = string.Empty;

            if (ServidorDiaria.DataEntrada.HasValue)
                txtDataEntrada.Text = ServidorDiaria.DataEntrada.Value.ToShortDateString();
            else
                txtDataEntrada.Text = string.Empty;

            if (ServidorDiaria.DataSaida.HasValue)
                txtDataSaida.Text = ServidorDiaria.DataSaida.Value.ToShortDateString();
            else
                txtDataSaida.Text = string.Empty;

            txtDataAprovacao.Text = string.Empty;
            //txtDescricao.Text = string.Empty;
            CarregarComboPendencia();
            txtDtSolicitacao.Text = string.Empty;
            txtDtResposta.Text = "__/__/____";
            cbxExcluirTodos.Checked = false;
            rblStatus.Enabled = true;
        }

        protected void BindEmployeeDetails()
        {
            if (listaPendenciaGlobal != null && listaPendenciaGlobal.Count > 0 && listaPendenciaGlobal[0].IdServidorDiaria != -1)
            {
                grdPendencia.DataSource = listaPendenciaGlobal;
                grdPendencia.DataBind();
                rblStatus.Items[2].Enabled = true; //Status Reprovado: só aparece se tiver Pendência.
            }
            else
            {
                listaPendenciaGlobal = new List<PendenciaDiaria>();
                listaPendenciaGlobal.Add(new PendenciaDiaria());
                listaPendenciaGlobal[0].IdServidorDiaria = -1;
                grdPendencia.DataSource = listaPendenciaGlobal;
                grdPendencia.DataBind();

                int columncount = grdPendencia.Rows[0].Cells.Count;
                grdPendencia.Rows[0].Cells.Clear();
                grdPendencia.Rows[0].Cells.Add(new TableCell());
                grdPendencia.Rows[0].Cells[0].ColumnSpan = columncount;
                grdPendencia.Rows[0].Cells[0].Text = "Nenhuma Pendência cadastrada";
            }
            grdPendencia.SelectedIndex = -1;
        }

        protected void grdPendencia_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if ((e.Row.RowIndex >= 0) && (e.Row.RowType == DataControlRowType.DataRow))
                {
                    PendenciaDiaria autorizacao = listaPendenciaGlobal[e.Row.RowIndex + (grdPendencia.PageIndex * 5)];
                    if (autorizacao.IdPendenciaDiaria != 0)
                    {
                        e.Row.Cells[1].Text = autorizacao.IdServidorDiaria.ToString();
                        e.Row.Cells[2].Text = autorizacao.DataSolicitacao.ToShortDateString();
                        Label lblDescricao = (Label)e.Row.FindControl("lblDescricao");
                        if (lblDescricao != null)
                        {
                            lblDescricao.Text = autorizacao.Descricao.ToString();
                        }
                        if (!string.IsNullOrEmpty(autorizacao.DataResposta.ToString()))
                            e.Row.Cells[4].Text = autorizacao.DataResposta.ToString().Substring(0, 10);
                    }
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void grdPendencia_SelectedIndexChanged(object sender, EventArgs e)
        {
            Util.FocusControlOnPageLoad(pnlCadastroItens.ClientID, this.Page);
        }

        protected void grdPendencia_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdPendencia.SelectedIndex = -1;
            grdPendencia.DataSource = listaServidorDiariaGlobal;
            grdPendencia.PageIndex = e.NewPageIndex;
            grdPendencia.DataBind();
        }

        /// <summary>
        /// Método responsável por alterar as opções da tela de acordo com o Status selecionado. 
        /// </summary>
        protected void rblStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            HabilitarEdicao();
            //LimparCamposTelaEdicao();
            GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
            ServidorDiaria atualizaServidorDiaria = ServidorDiaria.BuscaServidorDiaria(Convert.ToInt32(lblIdServidorDiaria.Text));
            AtualizaCamposTelaPendencia(atualizaServidorDiaria);

            if (int.Parse(rblStatus.SelectedValue) == 2) // Se a diária tiver com status em análise.
            {
                pnlCadastroItens.Visible = true;
                pnlIncluirPendencia.Visible = false;
                dvAprovacao.Visible = true;
                dvReprovacao.Visible = false;
                //this.txtDataAprovacao.Focus();
                //lblDataAprovacao.Visible = true;
            }
            else
                HabilitarTelaPorStatus(int.Parse(rblStatus.SelectedValue));

            this.txtDataPrestacaoContas.Focus();

            BindEmployeeDetails();
        }

        /// <summary>
        /// Método responsável por chamar a tela de salvar uma nova Pendência.  
        /// </summary>
        protected void btnNovaPendencia_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                StatusAtualDaTela = StatusTela.TL_INSERCAO2;
            }
            catch (ArgumentException error)
            {
                MostrarMensagemDeErro(error.Message);
            }

        }

        /// <summary>
        /// Método responsável por excluir Pendência(s). 
        /// </summary>
        protected void btnExcluirPendencia_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                if (cbxExcluirTodos.Checked)
                {
                    BoxConfirmarExclusaoPend.ExibirMensagem("Tem certeza que deseja excluir Todas Pendências desta Diária?");
                }
                else
                {
                    int codigoPendenciaDiaria = grdPendencia.SelectedIndex >= 0 ? int.Parse(grdPendencia.DataKeys[grdPendencia.SelectedIndex].Value.ToString()) : -1;

                    if (codigoPendenciaDiaria < 0)
                        throw new ArgumentException("Favor selecionar uma Pendência.");

                    lblIdPendencia.Text = codigoPendenciaDiaria.ToString();

                    //Abrir uma janela em popup solicitando confirmacao:
                    BoxConfirmarExclusaoPend.ExibirMensagem("Tem certeza que deseja excluir esta Pendência?");
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        /// <summary>
        /// Método responsável por editar uma Pendência. 
        /// </summary>
        protected void btnEditarPendencia_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                int codigoPendenciaDiaria = grdPendencia.SelectedIndex >= 0 ? int.Parse(grdPendencia.DataKeys[grdPendencia.SelectedIndex].Value.ToString()) : -1;

                if (codigoPendenciaDiaria < 0)
                    throw new ArgumentException("Favor selecionar uma Pendência.");

                lblIdPendencia.Text = codigoPendenciaDiaria.ToString();

                GestorDeDiariaPendente PendenciaDiaria = new GestorDeDiariaPendente();
                PendenciaDiaria LocalizaPendencia = PendenciaDiaria.BuscaPendenciaDiaria(codigoPendenciaDiaria);

                ddlDescricaoPendencia.SelectedValue = LocalizaPendencia.idTipoPendencia.ToString();
                txtDtSolicitacao.Text = LocalizaPendencia.DataSolicitacao.ToString();

                if (string.IsNullOrEmpty(txtDtResposta.Text))
                {
                    DateTime data = DateTime.Now.Date;
                    txtDtResposta.Text = String.Format("{0:dd/MM/yyyy}", data);
                }
                else
                    txtDtResposta.Text = LocalizaPendencia.DataResposta.ToString();

                txtDataPrestacaoContas.Enabled = false;
                txtDtResposta.Visible = true;
                //lblDtResposta.Visible = true;
                rblStatus.Enabled = false;
                ddlDescricaoPendencia.Focus();
                //this.txtDescricao.Focus();
                StatusAtualDaTela = StatusTela.TL_EDICAO;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaInsercaoEdicao()
        {
            try
            {
                //LimparCamposTelaEdicao();
                LimparSelecaoTelaEdicao();
                HabilitarEdicao();

                GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                ServidorDiaria atualizaServidorDiaria = ServidorDiaria.BuscaServidorDiaria(Convert.ToInt32(lblIdServidorDiaria.Text));

                lblIdServidorDiaria.Text = atualizaServidorDiaria.IdServidorDiaria.ToString();
                txtProcesso.Text = atualizaServidorDiaria.Diaria.Processo;
                txtNomeServidorDiaria.Text = atualizaServidorDiaria.Servidor.CPF + " - " + atualizaServidorDiaria.Servidor.Nome;
                txtDataPrestacaoContas.Enabled = true;

                AtualizaCamposTelaPendencia(atualizaServidorDiaria);

                if (atualizaServidorDiaria.TipoPrestouConta.IdTipoPrestouConta == 5)
                {
                    pnlCorregedoria.Visible = true;
                    rblStatus.Enabled = false;
                    this.txtDataPrestacaoContas.Focus();
                    //this.txtDataEntrada.Focus();
                }

                if (atualizaServidorDiaria.TipoPrestouConta.IdTipoPrestouConta == 2) //PrestouConta Não
                {
                    rblStatus.Items[0].Enabled = false; //Status Aprovado
                }

                listaPendenciaGlobal = new GestorDeDiariaPendente().BuscaPorServidorDiaria(int.Parse(lblIdServidorDiaria.Text));
                BindEmployeeDetails();

                CarregarBarraDePaginacaoPendencia(int.Parse(grdPendencia.PageIndex.ToString()));

                if (atualizaServidorDiaria.Status != 1)
                    HabilitarTelaPorStatus(int.Parse(atualizaServidorDiaria.Status.ToString()));

                rblStatus.Focus();
                //this.txtDataPrestacaoContas.Focus();
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeAlerta(erro.Message);
            }
        }

        #endregion

        #region Tela de Edição/Inserir de Pendência da Prestação de Contas

        void CarregarComboPendencia()
        {
            ddlDescricaoPendencia.Items.Clear();
            ddlDescricaoPendencia.Items.Add(new ListItem("SELECIONE UM TIPO DE PENDÊNCIA", "0"));
            ddlDescricaoPendencia.SelectedIndex = -1;

            GestorDeTipoPendencia GestorDeTipoPendencia = new GestorDeTipoPendencia();
            foreach (var r in GestorDeTipoPendencia.BuscaTipoPendencia())
                ddlDescricaoPendencia.Items.Add(new ListItem(r.Descricao, r.IdTipoPendencia.ToString()));
        }

        private void CarregarTelaInsercaoEdicaoPendencia()
        {
            DateTime data = DateTime.Now.Date;
            txtDtSolicitacao.Text = String.Format("{0:dd/MM/yyyy}", data);
            txtDataPrestacaoContas.Enabled = false;
            rblStatus.Enabled = false;
            CarregarComboPendencia();
            ddlDescricaoPendencia.Focus();
            // txtDescricao.Focus();
        }

        void EnviarEmail(string Processo, string Servidor, string EmailDestinatario, string NomeDestinatario, string Texto, List<Usuario> ListCC)
        {
            var novoEmail = new Email();

            novoEmail.Processo = Processo.ToString();
            novoEmail.Assunto = string.Format("Sistema de Controle de Diárias - Notificação Prestação de Contas do Processo: {0}", novoEmail.Processo);
            novoEmail.DataRegistro = DateTime.Now.ToString();
            novoEmail.Servidor = Servidor.ToString();
            novoEmail.EmailDestinatario = EmailDestinatario;
            novoEmail.NomeDestinatario = NomeDestinatario;

            // Criar o corpo e assunto da menssagem
            novoEmail.Descricao = string.Format("Prezado(a),"
            + "<br/><br/>" +
            "{1}"
            + "<br/><br/>" +
            "Duvidas entre em contato no e-mail financeiro@sedu.es.gov.br"
            + "<br/><br/>" +
            "Atenciosamente,"
            + "<br/><br/><br/>" +
            "GEOFI/SEDU"
             + "<br/><br/>" +
            "<b>Este email foi enviado automaticamente, não é necessário responder.</b>", novoEmail.Servidor, Texto);

            List<ListItem> ListaCC = new List<ListItem>();

            //Verifica se a lista é null, se não for carrega para um lista generica
            if (ListCC != null)
                foreach (Usuario item in ListCC)
                    ListaCC.Add(new ListItem() { Value = item.Email.ToLower(), Text = item.Nome.ToString() });

            // Mandar Email para o Servidor, Solicitante e Usuário
            Util.EnviarEmail(novoEmail, ListaCC, null);
        }

        /// <summary>
        /// Método responsável por sair da tela de Análise de Diárias. 
        /// </summary>
        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();

            if (StatusAtualDaTela != StatusTela.TL_INSERCAO)
            {
                StatusAtualDaTela = StatusTela.TL_INSERCAO;
            }
            else
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
        }

        /// <summary>
        /// Método responsável por salvar a Prestação de Contas e Pendências. 
        /// </summary>
        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                ServidorDiaria upServidorDiaria;
                GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                upServidorDiaria = ServidorDiaria.BuscaServidorDiaria(int.Parse(lblIdServidorDiaria.Text));
                ValidaCampos(int.Parse(upServidorDiaria.IdTipoPrestouConta.ToString()));

                //Usuário logado no sistema.
                GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();
                var Usuario = GestorDeUsuario.BuscaUsuarioPorNome(Session["login"].ToString());

                //string Destino = "Solicitação não é Online"; // Solicitação RedMine #388
                //string Motivo = "Solicitação não é Online";
                string Destino = string.Empty;
                string Motivo = string.Empty;
                string Texto = string.Empty;

                SolicitacaoDiaria Solicitacao = new SolicitacaoDiaria();
                if (!string.IsNullOrEmpty(upServidorDiaria.IdSolicitacaoDiaria.ToString()))
                {
                    GestorDeSolicitacao GestorDeSolicitacao = new GestorDeSolicitacao();
                    Solicitacao = GestorDeSolicitacao.BuscaSolicitacaoId(int.Parse(upServidorDiaria.IdSolicitacaoDiaria.ToString()));

                    Destino = "<b>Destino: " + Solicitacao.Destino.ToUpper() + "</b><br/>"; // Solicitação RedMine #388
                    Motivo = "<b>Motivo: " + Solicitacao.Motivo.ToUpper() + "</b><br/>";
                }


                upServidorDiaria.DataAtualizacao = DateTime.Now;// Data de Atualização

                if (!(string.IsNullOrEmpty(txtDataPrestacaoContas.Text) || txtDataPrestacaoContas.Text == "__/__/____"))
                    upServidorDiaria.DataPrestacao = DateTime.Parse(txtDataPrestacaoContas.Text);

                GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                LogTransacao novaTransacao = new LogTransacao();

                //Corregedoria
                if (upServidorDiaria.IdTipoPrestouConta == 5)
                {
                    upServidorDiaria.DataEntrada = DateTime.Parse(txtDataEntrada.Text);
                    if (txtDataSaida.Text != "" && txtDataSaida.Text != "__/__/____")
                        upServidorDiaria.DataSaida = DateTime.Parse(txtDataSaida.Text);
                    ServidorDiaria.Atualizar(upServidorDiaria);

                    //Gera log
                    novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                    novaTransacao.Transacao = "Edição";
                    novaTransacao.Tabela = "ServidorDiaria";
                    novaTransacao.Pagina = Request.Url.ToString();
                    novaTransacao.IdDiaria = upServidorDiaria.IdDiaria;
                    novaTransacao.IdServidorDiaria = upServidorDiaria.IdServidorDiaria;
                    novaTransacao.IdServidor = upServidorDiaria.IdServidor;
                    novaTransacao.IdSolicitacao = upServidorDiaria.IdSolicitacaoDiaria == null ? null : upServidorDiaria.IdSolicitacaoDiaria;
                    novaTransacao.Processo = upServidorDiaria.Diaria.Processo.ToString();
                    novaTransacao.Registro = Master.ObterRegistro<ServidorDiaria>(upServidorDiaria);
                    novaTransacao.DataTransacao = DateTime.Now;
                    GestorDeLogTransacao.Inserir(novaTransacao);

                    StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
                    MostrarMensagemDeSucesso("A Data foi foi salva com sucesso.");
                }
                else
                {       // Futuramente melhorar o código, criando um metodo para montar cada e-mail
                    switch (rblStatus.SelectedIndex)
                    {
                        case 1:
                            //Com Pendência
                            PendenciaDiaria itensPendencia = new PendenciaDiaria();
                            GestorDeDiariaPendente PendenciaDiaria = new GestorDeDiariaPendente();

                            if (StatusAtualDaTela != StatusTela.TL_INSERCAO)
                            {
                                if (StatusAtualDaTela == StatusTela.TL_EDICAO)
                                {
                                    //if (string.IsNullOrEmpty(txtDtResposta.Text) || txtDtResposta.Text == "__/__/____")
                                    //    throw new ArgumentException("Informe a Data de Resposta da Pendência.");

                                    itensPendencia = PendenciaDiaria.BuscaPendenciaDiaria(int.Parse(lblIdPendencia.Text));
                                }
                                itensPendencia.DataSolicitacao = DateTime.Parse(txtDtSolicitacao.Text);
                                // Não atualiza a data de Resposta se o campo for null ou em branco  
                                if (!(string.IsNullOrEmpty(txtDtResposta.Text) || txtDtResposta.Text == "__/__/____"))
                                    itensPendencia.DataResposta = DateTime.Parse(txtDtResposta.Text);
                                itensPendencia.Descricao = ddlDescricaoPendencia.SelectedItem.Text.ToUpper();
                                itensPendencia.idTipoPendencia = int.Parse(ddlDescricaoPendencia.SelectedValue);
                                itensPendencia.DataAtualizacao = DateTime.Now;     // Data de Atualização
                                itensPendencia.IdUsuario = Usuario.IdUsuario;

                                if (StatusAtualDaTela == StatusTela.TL_INSERCAO2)
                                {
                                    itensPendencia.IdServidorDiaria = int.Parse(lblIdServidorDiaria.Text);
                                    itensPendencia.Processo = upServidorDiaria.Diaria.Processo;
                                    itensPendencia.DataCriacao = DateTime.Now;         // Data de Criação
                                    PendenciaDiaria.Inserir(itensPendencia);
                                    upServidorDiaria.Status = (int)Status.ComPendencia;
                                    ServidorDiaria.Atualizar(upServidorDiaria);

                                    //Gera log
                                    novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                                    novaTransacao.Transacao = "Edição";
                                    novaTransacao.Tabela = "ServidorDiaria";
                                    novaTransacao.Pagina = Request.Url.ToString();
                                    novaTransacao.IdDiaria = upServidorDiaria.IdDiaria;
                                    novaTransacao.IdServidorDiaria = upServidorDiaria.IdServidorDiaria;
                                    novaTransacao.IdServidor = upServidorDiaria.IdServidor;
                                    novaTransacao.IdSolicitacao = upServidorDiaria.IdSolicitacaoDiaria == null ? null : upServidorDiaria.IdSolicitacaoDiaria;
                                    novaTransacao.Processo = upServidorDiaria.Diaria.Processo.ToString();
                                    novaTransacao.Registro = Master.ObterRegistro<ServidorDiaria>(upServidorDiaria);
                                    novaTransacao.DataTransacao = DateTime.Now;
                                    GestorDeLogTransacao.Inserir(novaTransacao);

                                    StatusAtualDaTela = StatusTela.TL_INSERCAO;

                                    //Enviar Email
                                    Texto = string.Format("Informamos que a Prestação de Contas da viagem abaixo encontra-se com PENDÊNCIA:"
                                               + "<br/><br/>" +
                                               "<b>Servidor: {0}</b>"
                                               + "<br/>" +
                                                "<b>Processo: {1}</b>"
                                               + "<br/>" +
                                               // "<b>Destino: {2}</b>" // Solicitação RedMine #388
                                               //+ "<br/>" +
                                               // "<b>Motivo: {3}</b>"
                                               //+ "<br/>" +
                                               "{2}{3}"
                                               + "<b>Data da Viagem: {4}</b>"
                                               + "<br/>" +
                                               "<b>Pendência: {5}</b>."
                                               + "<br/><br/>" +
                                               "Solicitamos que a pendência acima seja regularizada para que seja liberada nova diária conforme consta no art. 4° e art. 6° §3° da Portaria 101-R de 13/11/2011."
                                               , upServidorDiaria.Servidor.Nome, upServidorDiaria.Diaria.Processo, Destino, Motivo, string.Format("{0:dd/MM/yyyy}",upServidorDiaria.DataViagem.Value), itensPendencia.Descricao);
                                    //Email para Solicitante
                                    if (!string.IsNullOrEmpty(upServidorDiaria.IdSolicitacaoDiaria.ToString()))
                                    {
                                        // Lista com todos usuarios ativos e com perfil de solicitante(5) do setor do usuário da solicitação
                                        var ListaSolicitantesAtivos = GestorDeUsuario.BuscaUsuarioAtivoDepartamento(Solicitacao.Usuario.Departamento,5); // Solicitação RedMine #389

                                        EnviarEmail(upServidorDiaria.Diaria.Processo, upServidorDiaria.Servidor.Nome, null, null, Texto, ListaSolicitantesAtivos);
                                    }

                                    if (string.IsNullOrEmpty(upServidorDiaria.Servidor.Email)) // Verifica se o email no cadastro do Servidor esta null
                                        MostrarMensagemDeAlerta("A Pendência foi salva com sucesso, mas Não foi possivel enviar email pro Servidor, pois o cadastro do Servidor está incompleto.");
                                    else
                                    {
                                        //Email para Servidor
                                        EnviarEmail(upServidorDiaria.Diaria.Processo, upServidorDiaria.Servidor.Nome, upServidorDiaria.Servidor.Email.ToLower(), upServidorDiaria.Servidor.Nome, Texto, null);
                                        MostrarMensagemDeSucesso("A Pendência foi salva com sucesso.");
                                    }
                                    //Email para Usuario
                                    EnviarEmail(upServidorDiaria.Diaria.Processo, upServidorDiaria.Servidor.Nome, Usuario.Email.ToLower(), Usuario.Nome.ToString(), Texto, null);
                                }
                                else
                                {
                                    PendenciaDiaria.Atualizar(itensPendencia);

                                    //Gera log
                                    novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                                    novaTransacao.Transacao = "Edição";
                                    novaTransacao.Tabela = "PendenciaDiaria";
                                    novaTransacao.Pagina = Request.Url.ToString();
                                    novaTransacao.IdPendenciaDiaria = itensPendencia.IdPendenciaDiaria;
                                    novaTransacao.Registro = Master.ObterRegistro<PendenciaDiaria>(itensPendencia);
                                    novaTransacao.DataTransacao = DateTime.Now;
                                    GestorDeLogTransacao.Inserir(novaTransacao);

                                    StatusAtualDaTela = StatusTela.TL_INSERCAO;
                                    MostrarMensagemDeSucesso("A Pendência foi alterada com sucesso.");
                                }
                                listaPendenciaGlobal = PendenciaDiaria.BuscaPorServidorDiaria(int.Parse(lblIdServidorDiaria.Text));
                                BindEmployeeDetails();
                            }
                            else
                            {
                                ServidorDiaria.Atualizar(upServidorDiaria);

                                //Gera log
                                novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                                novaTransacao.Transacao = "Edição";
                                novaTransacao.Tabela = "ServidorDiaria";
                                novaTransacao.Pagina = Request.Url.ToString();
                                novaTransacao.IdDiaria = upServidorDiaria.IdDiaria;
                                novaTransacao.IdServidorDiaria = upServidorDiaria.IdServidorDiaria;
                                novaTransacao.IdServidor = upServidorDiaria.IdServidor;
                                novaTransacao.IdSolicitacao = upServidorDiaria.IdSolicitacaoDiaria == null ? null : upServidorDiaria.IdSolicitacaoDiaria;
                                novaTransacao.Processo = upServidorDiaria.Diaria.Processo.ToString();
                                novaTransacao.Registro = Master.ObterRegistro<ServidorDiaria>(upServidorDiaria);
                                novaTransacao.DataTransacao = DateTime.Now;
                                GestorDeLogTransacao.Inserir(novaTransacao);

                                MostrarMensagemDeSucesso("A Prestação de Conta foi salva com sucesso.");
                            }
                            break;

                        case 2:
                            //Reprovada
                            upServidorDiaria.Status = (int)Status.Reprovada;
                            upServidorDiaria.DataReprovacao = DateTime.Parse(txtDataReprovacao.Text);
                            upServidorDiaria.Observacao = txtObservacao.Text.ToUpper();
                            ServidorDiaria.Atualizar(upServidorDiaria);

                            //Gera log
                            novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                            novaTransacao.Transacao = "Edição";
                            novaTransacao.Tabela = "ServidorDiaria";
                            novaTransacao.Pagina = Request.Url.ToString();
                            novaTransacao.IdDiaria = upServidorDiaria.IdDiaria;
                            novaTransacao.IdServidorDiaria = upServidorDiaria.IdServidorDiaria;
                            novaTransacao.IdServidor = upServidorDiaria.IdServidor;
                            novaTransacao.IdSolicitacao = upServidorDiaria.IdSolicitacaoDiaria == null ? null : upServidorDiaria.IdSolicitacaoDiaria;
                            novaTransacao.Processo = upServidorDiaria.Diaria.Processo.ToString();
                            novaTransacao.Registro = Master.ObterRegistro<ServidorDiaria>(upServidorDiaria);
                            novaTransacao.DataTransacao = DateTime.Now;
                            GestorDeLogTransacao.Inserir(novaTransacao);

                            StatusAtualDaTela = StatusTela.TL_NAVEGACAO;

                            //Enviar Email
                            Texto = string.Format("Informamos que a Prestação de Contas da viagem abaixo foi REPROVADA:"
                                       + "<br/><br/>" +
                                        "<b>Servidor: {0}</b>"
                                       + "<br/>" +
                                        "<b>Processo: {1}</b>"
                                       + "<br/>" +
                                       // "<b>Destino: {2}</b>" // Solicitação RedMine #388
                                       //+ "<br/>" +
                                       // "<b>Motivo: {3}</b>"
                                       //+ "<br/>" +
                                       "{2}{3}"
                                       + "<b>Data da Viagem: {4}</b>"
                                       + "<br/>" +
                                        "<b>Observação: {5}</b>."
                                       + "<br/><br/>" +
                                       "Informamos que o servidor encontra-se vedado a receber novas diárias conforme consta no art. 4° e art. 6° §3° da Portaria 101-R de 13/11/2011. Informamos ainda que está sujeito às penalidade de inscrição em dívida ativa/CADIN conforme §1° do art. 22 e §1° do art. 25 do Decreto 3328-R publicado em 08/07/2013."
                                       , upServidorDiaria.Servidor.Nome, upServidorDiaria.Diaria.Processo, Destino, Motivo, string.Format("{0:dd/MM/yyyy}",upServidorDiaria.DataViagem.Value), upServidorDiaria.Observacao.ToUpper());

                            //Email para Solicitante
                            if (!string.IsNullOrEmpty(upServidorDiaria.IdSolicitacaoDiaria.ToString()))
                            {
                                // Lista com todos usuarios ativos e com perfil de solicitante(5) do setor do usuário da solicitação
                                var ListaSolicitantesAtivos = GestorDeUsuario.BuscaUsuarioAtivoDepartamento(Solicitacao.Usuario.Departamento,5); // Solicitação RedMine #389

                                EnviarEmail(upServidorDiaria.Diaria.Processo, upServidorDiaria.Servidor.Nome, null, null, Texto, ListaSolicitantesAtivos);
                            }

                            if (string.IsNullOrEmpty(upServidorDiaria.Servidor.Email)) // Verifica se o email no cadastro do Servidor esta null
                                MostrarMensagemDeAlerta("A Pendência foi salva com sucesso, mas Não foi possivel enviar email pro Servidor, pois o cadastro do Servidor está incompleto.");
                            else
                            {
                                //Email para Servidor
                                EnviarEmail(upServidorDiaria.Diaria.Processo, upServidorDiaria.Servidor.Nome, upServidorDiaria.Servidor.Email.ToLower(), upServidorDiaria.Servidor.Nome, Texto, null);
                                MostrarMensagemDeSucesso("A Prestação de Conta foi Aprovada com sucesso.");
                            }
                            //Email para Usuario
                            EnviarEmail(upServidorDiaria.Diaria.Processo, upServidorDiaria.Servidor.Nome, Usuario.Email.ToLower(), Usuario.Nome.ToString(), Texto, null);
                            break;

                        default:
                            //Aprovada
                            GestorDeDiariaPendente Pendencia = new GestorDeDiariaPendente();

                            //Verifica se existe Pendência sem data de resposta
                            if (Pendencia.BuscaPorPendenciaSemResposta(int.Parse(lblIdServidorDiaria.Text)) != null)
                                MostrarMensagemDeAlerta("Não é possivel realizar Aprovação, existe Pendência sem Data de Resposta.");
                            else
                            {
                                upServidorDiaria.Status = (int)Status.Aprovada;
                                //upServidorDiaria.IdTipoPrestouConta = 1; // Prestou Conta Sim
                                upServidorDiaria.IdTipoPrestouConta = upServidorDiaria.IdTipoPrestouConta != 6 ? 1 : 6; // Prestou Conta Sim(1) se for != de Sim, com devolução(6) RedMine #317
                                upServidorDiaria.DataAprovacao = DateTime.Parse(txtDataAprovacao.Text);
                                upServidorDiaria.IdTipoBaixa = 1; //Sim
                                ServidorDiaria.Atualizar(upServidorDiaria);

                                //Gera log
                                novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                                novaTransacao.Transacao = "Edição";
                                novaTransacao.Tabela = "ServidorDiaria";
                                novaTransacao.Pagina = Request.Url.ToString();
                                novaTransacao.IdDiaria = upServidorDiaria.IdDiaria;
                                novaTransacao.IdServidorDiaria = upServidorDiaria.IdServidorDiaria;
                                novaTransacao.IdServidor = upServidorDiaria.IdServidor;
                                novaTransacao.IdSolicitacao = upServidorDiaria.IdSolicitacaoDiaria == null ? null : upServidorDiaria.IdSolicitacaoDiaria;
                                novaTransacao.Processo = upServidorDiaria.Diaria.Processo.ToString();
                                novaTransacao.Registro = Master.ObterRegistro<ServidorDiaria>(upServidorDiaria);
                                novaTransacao.DataTransacao = DateTime.Now;
                                GestorDeLogTransacao.Inserir(novaTransacao);

                                StatusAtualDaTela = StatusTela.TL_BUSCA;

                                //Enviar Email
                                Texto = string.Format("Informamos que a Prestação de Contas da viagem abaixo foi APROVADA:"
                                           + "<br/><br/>" +
                                            "<b>Servidor: {0}</b>"
                                           + "<br/>" +
                                            "<b>Processo: {1}</b>"
                                           + "<br/>" +
                                           // "<b>Destino: {2}</b>"  // Solicitação RedMine #388
                                           //+ "<br/>" +
                                           // "<b>Motivo: {3}</b>"
                                           //+ "<br/>" +
                                           "{2}{3}"
                                           + "<b>Data da Viagem: {4}</b>"
                                           , upServidorDiaria.Servidor.Nome, upServidorDiaria.Diaria.Processo, Destino, Motivo, string.Format("{0:dd/MM/yyyy}",upServidorDiaria.DataViagem.Value));

                                //Email para Solicitante
                                if (!string.IsNullOrEmpty(upServidorDiaria.IdSolicitacaoDiaria.ToString()))
                                {
                                    // Lista com todos usuarios ativos e com perfil de solicitante(5) do setor do usuário da solicitação
                                    var ListaSolicitantesAtivos = GestorDeUsuario.BuscaUsuarioAtivoDepartamento(Solicitacao.Usuario.Departamento,5); // Solicitação RedMine #389

                                    EnviarEmail(upServidorDiaria.Diaria.Processo, upServidorDiaria.Servidor.Nome, null, null, Texto, ListaSolicitantesAtivos);
                                }

                                if (string.IsNullOrEmpty(upServidorDiaria.Servidor.Email)) // Verifica se o email no cadastro do Servidor esta null
                                    MostrarMensagemDeAlerta("A Pendência foi salva com sucesso, mas Não foi possivel enviar email pro Servidor, pois o cadastro do Servidor está incompleto.");
                                else
                                {
                                    //Email para Servidor
                                    EnviarEmail(upServidorDiaria.Diaria.Processo, upServidorDiaria.Servidor.Nome, upServidorDiaria.Servidor.Email.ToLower(), upServidorDiaria.Servidor.Nome, Texto, null);
                                    MostrarMensagemDeSucesso("A Prestação de Conta foi Aprovada com sucesso.");
                                }
                                //Email para Usuario
                                EnviarEmail(upServidorDiaria.Diaria.Processo, upServidorDiaria.Servidor.Nome, Usuario.Email.ToLower(), Usuario.Nome.ToString(), Texto, null);
                            }
                            break;
                    }
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                BindEmployeeDetails();
            }
        }

        #endregion
    }
}