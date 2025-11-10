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
    public partial class CadastrarProcessoDiaria : System.Web.UI.Page
    {
        #region Estados

        private void LimparMensagemDeErro()
        {
            //if (_status_atual == StatusTela.ERRO)
            //_status_atual = _status_anterior;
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
                        //Pesquisa de Processo:
                        pnlPesquisa.Visible = true;
                        pnlListaProcesso.Visible = false;
                        pnlCadastroProcesso.Visible = false;
                        pnlCadastroDiaria.Visible = false;
                        pnlListaDiaria.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        //Lista de Processo:
                        pnlPesquisa.Visible = false;
                        pnlListaProcesso.Visible = true;
                        pnlCadastroProcesso.Visible = false;
                        pnlCadastroDiaria.Visible = false;
                        pnlListaDiaria.Visible = false;
                        CarregarTelaDeDiarias();
                        break;
                    case StatusTela.TL_INSERCAO:
                        //Cadastro de Processo:
                        HabilitarEdicaoDiaria(true);
                        pnlPesquisa.Visible = false;
                        pnlListaProcesso.Visible = false;
                        pnlCadastroProcesso.Visible = true;
                        pnlCadastroDiaria.Visible = false;
                        pnlListaDiaria.Visible = false;
                        CarregarTelaInserirEditarDiaria(null);
                        break;
                    case StatusTela.TL_INSERCAO2:
                        //Lista de Servidores Participantes (Diárias):
                        HabilitarEdicaoDiaria(true);
                        pnlPesquisa.Visible = false;
                        pnlListaProcesso.Visible = false;
                        pnlCadastroProcesso.Visible = true;
                        pnlCadastroDiaria.Visible = false;
                        pnlListaDiaria.Visible = true;
                        CarregarTelaDeParticipantes();
                        break;
                    case StatusTela.TL_EDICAO3:
                    case StatusTela.TL_INSERCAO3:
                        //Cadastro de Servidores Participantes (Diárias):
                        HabilitarEdicaoDiaria(false);
                        pnlPesquisa.Visible = false;
                        pnlListaProcesso.Visible = false;
                        pnlCadastroProcesso.Visible = true;
                        pnlCadastroDiaria.Visible = true;
                        pnlListaDiaria.Visible = false;
                        CarregarTelaEditarParticipante();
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

        static List<Diaria> listaProcessoGlobal = new List<Diaria>();

        //static List<ServidorDiaria> listaDiariaGlobal = new List<ServidorDiaria>();

        //static List<SolicitacaoDiaria> listaSolicitacaoGlobal = new List<SolicitacaoDiaria>();


        private List<SolicitacaoDiaria> listaSolicitacaoGlobal
        {
            get
            {
                return (List<SolicitacaoDiaria>)Session["listaSolicitacaoGlobal"];
            }
            set
            {
                Session["listaSolicitacaoGlobal"] = value;
            }
        }

        private List<ServidorDiaria> listaDiariaGlobal
        {
            get
            {
                return (List<ServidorDiaria>)Session["listaDiariaGlobal"];
            }
            set
            {
                Session["listaDiariaGlobal"] = value;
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

            if (!IsPostBack)
            {
                StatusAtualDaTela = StatusTela.TL_BUSCA;
                FiltroDiaria.CarregarCombos();
            }
        }

        #endregion

        #region Tela de Busca de Diária

        void HabilitarEdicaoDiaria(bool value)
        {
            txtDataViagem.Enabled = value;
            txtDataRetorno.Enabled = value;
            txtProcesso.Enabled = value;
            ddlTipoDiaria.Enabled = value;
            ddlGerencia.Enabled = value;
            btnSalvarProcesso.Visible = value;
            if (value)
            {
                lblCadastroProcesso.Text = "Cadastro";
                lblCadastroDiaria.Text = "Cadastro";
            }
            else
            {
                lblCadastroProcesso.Text = "Cadastro do Processo";
                lblCadastroDiaria.Text = "Cadastro da Diária";
            }
        }

        protected void btnPesquisarProcesso_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                FiltroDiaria.ValidarPesquisa();

                //Limpa Grid de Diária
                grdDiarias.SelectedIndex = -1;
                grdDiarias.DataSource = null;
                lblTitulo.Text = "Listagem de Processo - Diárias Solicitadas";
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                FiltroDiaria.CarregarCombos();
            }
        }

        protected void btnInserirNovoProcesso_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            StatusAtualDaTela = StatusTela.TL_INSERCAO;
        }

        void CarregarTelaDeBusca()
        {
            if (StatusAtualDaTela != StatusTela.TL_NAVEGACAO)
            {
                lblTitulo.Text = "Pesquisa de Processo - Diárias Solicitadas";
                FiltroDiaria.LimparCamposTelaBusca(true);
                FiltroDiaria.LimparSelecao(false);

                //Limpa Grid de Diária
                grdDiarias.SelectedIndex = -1;
                grdDiarias.DataSource = null;
            }
            FiltroDiaria.CarregarCombos();
        }

        #endregion

        #region Tela de Listagem de Diária

        #region Paginação

        void CarregarBarraDePaginacaoProcessos(int pg)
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
            rptPagerProcesso.DataSource = tab;
            rptPagerProcesso.DataBind();
        }

        protected void rptPagerProcesso_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int pagina = -1;
            bool atualizar = false;

            LimparMensagemDeErro();
            grdDiarias.SelectedIndex = -1;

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

            grdDiarias.DataSource = listaProcessoGlobal;
            grdDiarias.DataBind();
            CarregarBarraDePaginacaoProcessos(int.Parse(grdDiarias.PageIndex.ToString()));
        }

        #endregion

        #region Excluir

        protected void BoxConfirmarExclusaoProcesso_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                GestorDeProcesso GestorDeProcesso = new GestorDeProcesso();
                Diaria apagaDiaria = GestorDeProcesso.BuscaPorId(int.Parse(lblIdDiaria.Text));

                GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                GestorDeDiariaPendente PendenciaDiaria = new GestorDeDiariaPendente();
                GestorDeSolicitacao Solicitacao = new GestorDeSolicitacao();

                GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                LogTransacao novaTransacao = new LogTransacao();

                foreach (ServidorDiaria item in ServidorDiaria.BuscaPorDiaria(int.Parse(lblIdDiaria.Text))) // Loop para ler as Diárias do processo.
                {
                    try
                    {
                        foreach (PendenciaDiaria itemPend in PendenciaDiaria.BuscaPorServidorDiaria(int.Parse(item.IdServidorDiaria.ToString()))) // Loop para ler as Pendências da Diárias do processo.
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
                        // Para Editar as Solicitações de Diárias registradas.
                        if (!string.IsNullOrEmpty(item.IdSolicitacaoDiaria.ToString()))
                        {
                            SolicitacaoDiaria ServidorSolicitacao = Solicitacao.BuscaSolicitacaoId(int.Parse(item.IdSolicitacaoDiaria.ToString()));

                            // Atualiza a Solicitação passando os campos de Id Diária e Processo para Nulo.
                            ServidorSolicitacao.IdDiaria = null;
                            ServidorSolicitacao.Processo = null;
                            ServidorSolicitacao.DataAtualizacao = DateTime.Now;// Data de Atualização
                            Solicitacao.Atualizar(ServidorSolicitacao);

                            //Gera log
                            novaTransacao = new LogTransacao();
                            novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                            novaTransacao.Transacao = "Edição";
                            novaTransacao.Tabela = "SolicitacaoDiaria";
                            novaTransacao.Pagina = Request.Url.ToString();
                            novaTransacao.IdSolicitacao = ServidorSolicitacao.IdSolicitacao;
                            novaTransacao.Registro = Master.ObterRegistro<SolicitacaoDiaria>(ServidorSolicitacao);
                            novaTransacao.DataTransacao = DateTime.Now;
                            GestorDeLogTransacao.Inserir(novaTransacao);
                        }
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
                        GestorDeLogTransacao.Inserir(novaTransacao);

                        // Exclui a Diária
                        ServidorDiaria.Excluir(item); // Exclui a Diária do processo.
                    }
                    catch
                    {
                        //int shaushajhj = 9;
                    }
                }

                if (apagaDiaria != null)
                {
                    listaProcessoGlobal.Remove(apagaDiaria);
                    GestorDeProcesso.Excluir(apagaDiaria); // Exclui o Processo.

                    //Gera log
                    novaTransacao = new LogTransacao();
                    novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                    novaTransacao.Transacao = "Exclusão";
                    novaTransacao.Tabela = "Diaria";
                    novaTransacao.Pagina = Request.Url.ToString();
                    novaTransacao.IdDiaria = apagaDiaria.IdDiaria;
                    novaTransacao.Processo = apagaDiaria.Processo.ToString();
                    novaTransacao.Registro = Master.ObterRegistro<Diaria>(apagaDiaria);
                    novaTransacao.DataTransacao = DateTime.Now;
                    GestorDeLogTransacao.Inserir(novaTransacao);

                    MostrarMensagemDeSucesso("O Processo foi excluído com sucesso.");
                    grdDiarias.SelectedIndex = -1;
                    grdDiarias.DataSource = null;
                }
                else
                {
                    throw new ArgumentException("O Processo Não pode ser Excluído");
                }
                lblIdDiaria.Text = string.Empty;
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        protected void grdDiarias_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowIndex >= 0)
                {
                    Diaria autorizacao = listaProcessoGlobal[e.Row.RowIndex + (grdDiarias.PageIndex * 5)];
                    if (autorizacao != null)
                    {

                        e.Row.Cells[5].Text = autorizacao.ServidorDiaria.Count.ToString();
                        e.Row.Cells[6].Text = autorizacao.Gerencia.Nome;
                        e.Row.Cells[7].Text = autorizacao.TipoDiaria.Descricao;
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
            lblTitulo.Text = "Listagem de Processo - Diárias Solicitadas";
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        protected void btnExcluirProcesso_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                int codigoDiaria = grdDiarias.SelectedIndex >= 0 ? int.Parse(grdDiarias.DataKeys[grdDiarias.SelectedIndex].Value.ToString()) : -1;

                if (codigoDiaria < 0)
                    throw new ArgumentException("Selecione um Processo.");

                //Abrir uma janela em popup solicitando confirmacao:
                BoxConfirmarExclusaoProcesso.ExibirMensagem("Tem certeza que deseja excluir este Processo?");
                lblIdDiaria.Text = codigoDiaria.ToString();
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                FiltroDiaria.DestacaCPFInvalidoPesquisa();
            }
        }

        protected void btnEditarProcesso_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                int codigoDiaria = grdDiarias.SelectedIndex >= 0 ? int.Parse(grdDiarias.DataKeys[grdDiarias.SelectedIndex].Value.ToString()) : -1;

                if (codigoDiaria < 0)
                    throw new ArgumentException("Selecione um Processo.");

                lblIdDiaria.Text = codigoDiaria.ToString();
                StatusAtualDaTela = StatusTela.TL_INSERCAO2;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                FiltroDiaria.DestacaCPFInvalidoPesquisa();
            }
        }

        private void CarregarTelaDeDiarias()
        {
            List<Diaria> listaDiarias = new List<Diaria>();
            GestorDeProcesso GestorDeProcesso = new GestorDeProcesso();

            switch (FiltroDiaria.rblFiltroSelecionado)
            {
                case 1:
                    //Gerência
                    if (FiltroDiaria.dllGerenciaSelecionado > 0)
                        listaDiarias = GestorDeProcesso.BuscaPorGerencia(FiltroDiaria.IdGerencia);
                    else
                        listaDiarias = GestorDeProcesso.BuscaDiarias();
                    break;
                case 2:
                    //Servidor
                    if (FiltroDiaria.dllServidorSelecionado > 0)
                    {
                        listaDiarias = GestorDeProcesso.BuscaPorServidor(FiltroDiaria.IdServidor).Distinct().OrderBy(p => p.Processo).ToList();
                    }
                    else
                        listaDiarias = GestorDeProcesso.BuscaDiarias();
                    break;
                case 3:
                    //Data Viagem
                    if (FiltroDiaria.DataViagemPesquisa != "" && FiltroDiaria.DataViagemPesquisa != "__/__/____")
                    {
                        listaDiarias = GestorDeProcesso.BuscaPorDatas(DateTime.Parse(FiltroDiaria.DataViagemPesquisa), DateTime.MinValue);
                    }
                    else
                        listaDiarias = GestorDeProcesso.BuscaDiarias();
                    break;
                case 4:
                    //Data Retorno

                    if (FiltroDiaria.DataRetornoPesquisa != "" && FiltroDiaria.DataRetornoPesquisa != "__/__/____")
                    {
                        listaDiarias = GestorDeProcesso.BuscaPorDatas(DateTime.MinValue, DateTime.Parse(FiltroDiaria.DataRetornoPesquisa));
                    }
                    else
                        listaDiarias = GestorDeProcesso.BuscaDiarias();
                    break;
                default:
                    //Processo
                    listaDiarias = GestorDeProcesso.BuscaPorProcesso(FiltroDiaria.Processo);
                    break;
            }
            btnExcluirProcesso.Visible = listaDiarias != null && listaDiarias.Count > 0;
            btnEditarProcesso.Visible = listaDiarias != null && listaDiarias.Count > 0;

            listaProcessoGlobal = listaDiarias;
            grdDiarias.DataSource = listaDiarias;
            grdDiarias.DataBind();
            CarregarBarraDePaginacaoProcessos(int.Parse(grdDiarias.PageIndex.ToString()));
        }

        #endregion

        #region Tela para Editar/Inserir uma Diária

        void LimparCamposEditarInserirDiaria(bool value)
        {
            txtDataViagem.Text = string.Empty;
            txtDataRetorno.Text = string.Empty;
            txtProcesso.Text = string.Empty;

            if (value)
            {
                ddlGerencia.Items.Clear();
                ddlGerencia.Items.Add(new ListItem("SELECIONE UMA GERÊNCIA", "0"));
                ddlGerencia.SelectedIndex = -1;

                ddlTipoDiaria.Items.Clear();
                ddlTipoDiaria.Items.Add(new ListItem("SELECIONE UM TIPO DE DIÁRIA", "0"));
                ddlTipoDiaria.SelectedIndex = -1;
            }
            else
            {
                ddlGerencia.SelectedIndex = -1;
                ddlTipoDiaria.SelectedIndex = -1;
            }
        }

        void CarregarComboTipoDiaria(Diaria diaria)
        {
            GestorDeTipoDiaria GestorDeTipoDiaria = new GestorDeTipoDiaria();
            ddlTipoDiaria.DataSource = GestorDeTipoDiaria.BuscaTipoDiaria();
            ddlTipoDiaria.DataBind();
            if (diaria != null)
                ddlTipoDiaria.SelectedValue = diaria.IdTipoDiaria.ToString();
        }

        void CarregarComboGerencia(Diaria diaria)
        {
            GestorDeGerencia GestorDeGerencia = new GestorDeGerencia();

            ddlGerencia.DataSource = GestorDeGerencia.BuscaGerencia();
            ddlGerencia.DataBind();
            if (diaria != null)
                ddlGerencia.SelectedValue = diaria.IdGerencia.ToString();
        }

        private void ValidaCampos()
        {
            //Validação do Nº de Processo com o Web Service do Sistema SEP.
            webServiceSEP.ConsultarProcessoServiceSoapClient service = new webServiceSEP.ConsultarProcessoServiceSoapClient();

            //alterando para utilizar eDocs
            //var processo = service.ConsultarProcessoPorNumero(int.Parse(txtProcesso.Text));
            //if (processo == null) throw new ArgumentException("Nº do Processo não esta cadastrado no Sistema SEP!");

            //var processo = service.ConsultarProcessoSimplesPorNumero(int.Parse(txtProcesso.Text));
            //retirando para não dar problema durante migração SEP > eDocs
            //if (String.IsNullOrEmpty(processo.NumeroEDocs)) throw new ArgumentException("Nº do Processo não esta cadastrado no Sistema SEP!");

            if (string.IsNullOrEmpty(txtProcesso.Text)) throw new ArgumentException("Favor informar o Nº do Processo.");
            if (txtProcesso.Text.Length < 8) throw new ArgumentException("Quantidade de digitos inválida para o Nº de Processo.");
            if (ddlGerencia.SelectedIndex < 1) throw new ArgumentException("Selecione uma Gerência.");
            if (ddlTipoDiaria.SelectedIndex < 1) throw new ArgumentException("Selecione um Tipo de Diária.");
            if ((txtDataViagem.Text == "") || (txtDataViagem.Text == "__/__/____")) throw new ArgumentException("Favor informar a Data da Viagem.");
            if ((txtDataRetorno.Text == "") || (txtDataRetorno.Text == "__/__/____")) throw new ArgumentException("Favor informar a Data de Retorno.");
            DateTime resultado = DateTime.MinValue;
            if ((!DateTime.TryParse(txtDataViagem.Text, out resultado)) || (!DateTime.TryParse(txtDataRetorno.Text, out resultado))) throw new ArgumentException("Data inválida.");
            if (txtDataViagem.Text != "" && txtDataViagem.Text != "__/__/____" && txtDataRetorno.Text != "" && txtDataRetorno.Text != "__/__/____")
            {
                if (DateTime.Parse(txtDataRetorno.Text) < DateTime.Parse(txtDataViagem.Text)) throw new ArgumentException("A Data de Retorno não deve ser anterior a Data da Viagem.");
            }
        }

        protected void btnSalvarProcesso_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                ValidaCampos();

                if (StatusAtualDaTela == StatusTela.TL_INSERCAO)
                {
                    GestorDeProcesso GestorDeProcesso = new GestorDeProcesso();
                    if (GestorDeProcesso.BuscaPorProcesso(txtProcesso.Text.Trim()).Count == 0) // Verifica se ao cadastrar um processo e o número do mesmo já não está cadastrado.
                    {
                        Diaria novaDiaria = new Diaria();

                        novaDiaria.Processo = txtProcesso.Text.Trim();
                        novaDiaria.DataViagem = DateTime.Parse(txtDataViagem.Text);

                        if (!string.IsNullOrEmpty(txtDataRetorno.Text) && txtDataRetorno.Text != "__/__/____")
                            novaDiaria.DataRetorno = DateTime.Parse(txtDataRetorno.Text);

                        novaDiaria.IdGerencia = int.Parse(ddlGerencia.SelectedValue);
                        novaDiaria.IdTipoDiaria = int.Parse(ddlTipoDiaria.SelectedValue);

                        GestorDeProcesso.Inserir(novaDiaria);
                        lblIdDiaria.Text = novaDiaria.IdDiaria.ToString();
                        StatusAtualDaTela = StatusTela.TL_INSERCAO2;
                        MostrarMensagemDeSucesso("O Processo de diária foi salvo com sucesso.");
                    }
                    else
                    {
                        throw new ArgumentException("Número de Processo já cadastrado.");

                    }
                }
                else
                {
                    GestorDeProcesso GestorDeProcesso = new GestorDeProcesso();
                    Diaria novaDiaria = GestorDeProcesso.BuscaPorId(int.Parse(lblIdDiaria.Text));

                    if ((GestorDeProcesso.BuscaPorProcesso(txtProcesso.Text.Trim()).Count >= 1) && (novaDiaria.Processo != txtProcesso.Text.Trim())) // Verifica se ao atualizar um processo e o número for alterado, se mesmo já não está cadastrado.
                    {
                        throw new ArgumentException("Número de Processo já cadastrado.");
                    }
                    else
                    {
                        novaDiaria.Processo = txtProcesso.Text.Trim();
                        novaDiaria.DataViagem = DateTime.Parse(txtDataViagem.Text);

                        if (!string.IsNullOrEmpty(txtDataRetorno.Text) && txtDataRetorno.Text != "__/__/____")
                            novaDiaria.DataRetorno = DateTime.Parse(txtDataRetorno.Text);

                        novaDiaria.IdGerencia = int.Parse(ddlGerencia.SelectedValue);
                        novaDiaria.IdTipoDiaria = int.Parse(ddlTipoDiaria.SelectedValue);

                        GestorDeProcesso.Atualizar(novaDiaria);

                        //Gera log
                        GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                        LogTransacao novaTransacao = new LogTransacao();
                        novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                        novaTransacao.Transacao = "Edição";
                        novaTransacao.Tabela = "Diaria";
                        novaTransacao.Pagina = Request.Url.ToString();
                        novaTransacao.IdDiaria = novaDiaria.IdDiaria;
                        novaTransacao.Processo = novaDiaria.Processo.ToString();
                        novaTransacao.Registro = Master.ObterRegistro<Diaria>(novaDiaria);
                        novaTransacao.DataTransacao = DateTime.Now;
                        GestorDeLogTransacao.Inserir(novaTransacao);

                        StatusAtualDaTela = StatusTela.TL_INSERCAO2;
                        btnInserirNovoProcesso.Visible = true;
                        MostrarMensagemDeSucesso("O Processo de diária foi alterado com sucesso.");
                    }
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                //CarregarTelaDeParticipantes();
            }
        }

        protected void btnCancelarProcesso_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            btnInserirNovoProcesso.Visible = true;
            lblTitulo.Text = "Listagem de Processo - Diárias Solicitadas";
            StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
        }

        private void CarregarTelaInserirEditarDiaria(Diaria diaria)
        {
            btnInserirNovoProcesso.Visible = false;
            switch (StatusAtualDaTela)
            {
                case StatusTela.TL_INSERCAO:
                    lblTitulo.Text = "Cadastro do Processo - Diárias Solicitadas";
                    txtProcesso.Enabled = true;
                    this.txtProcesso.Focus();
                    LimparCamposEditarInserirDiaria(true);
                    txtDataViagem.Text = diaria != null ? diaria.DataViagem.ToShortDateString() : string.Empty;
                    txtDataRetorno.Text = diaria != null ? diaria.DataRetorno.Value.ToShortDateString() : string.Empty;
                    txtProcesso.Text = diaria != null ? diaria.Processo : string.Empty;
                    CarregarComboTipoDiaria(diaria);
                    CarregarComboGerencia(diaria);
                    break;
                default:
                    lblTitulo.Text = "Edição do Processo - Diárias Solicitadas";
                    txtProcesso.Enabled = false;
                    LimparCamposEditarInserirDiaria(true);
                    txtDataViagem.Text = diaria != null ? diaria.DataViagem.ToShortDateString() : string.Empty;
                    txtDataRetorno.Text = diaria.DataRetorno.HasValue ? diaria.DataRetorno.Value.ToShortDateString() : string.Empty;
                    txtProcesso.Text = diaria != null ? diaria.Processo : string.Empty;
                    CarregarComboTipoDiaria(diaria);
                    CarregarComboGerencia(diaria);
                    break;
            }
        }

        #endregion

        #region Tela de Listagem de Participantes

        #region Paginação

        void CarregarBarraDePaginacaoDiarias(int pg)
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

            if (gvDetails.PageCount < num_fim)
                num_fim = gvDetails.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }
            rptPagerDiaria.DataSource = tab;
            rptPagerDiaria.DataBind();
        }

        protected void rptPagerDiaria_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int pagina = -1;
            bool atualizar = false;

            LimparMensagemDeErro();
            gvDetails.SelectedIndex = -1;

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = gvDetails.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = gvDetails.PageIndex + 1;
                    atualizar = pagina < gvDetails.PageCount;
                    break;
            }

            if (atualizar)
                gvDetails.PageIndex = pagina;

            gvDetails.DataSource = listaDiariaGlobal;
            gvDetails.DataBind();
            CarregarBarraDePaginacaoDiarias(int.Parse(gvDetails.PageIndex.ToString()));
        }

        #endregion

        #region Excluir

        protected void BoxConfirmarExclusaoDiaria_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                GestorDeDiariaPendente DiariaPendente = new GestorDeDiariaPendente();
                GestorDeSolicitacao Solicitacao = new GestorDeSolicitacao();
                Diaria Diaria = new Diaria();

                GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                LogTransacao novaTransacao = new LogTransacao();

                if (cbxExcluirTodos.Checked)
                {
                    foreach (ServidorDiaria item in ServidorDiaria.BuscaPorDiaria(int.Parse(lblIdDiaria.Text))) // Loop para ler as Diárias do processo.
                    {
                        try
                        {
                            foreach (PendenciaDiaria itemPend in DiariaPendente.BuscaPorServidorDiaria(int.Parse(item.IdServidorDiaria.ToString()))) // Loop para ler as Pendências da Diárias do processo.
                            {
                                try
                                {
                                    DiariaPendente.Excluir(itemPend); // Exclui a Pendência da Diária.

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

                            // Para Editar as Solicitações de Diárias registradas.
                            if (!string.IsNullOrEmpty(item.IdSolicitacaoDiaria.ToString()))
                            {
                                SolicitacaoDiaria ServidorSolicitacao = Solicitacao.BuscaSolicitacaoId(int.Parse(item.IdSolicitacaoDiaria.ToString()));

                                // Atualiza a Solicitação passando os campos de Id Diária e Processo para Nulo.
                                ServidorSolicitacao.IdDiaria = null;
                                ServidorSolicitacao.Processo = null;
                                ServidorSolicitacao.DataAtualizacao = DateTime.Now;// Data de Atualização
                                Solicitacao.Atualizar(ServidorSolicitacao);

                                //Gera log
                                novaTransacao = new LogTransacao();
                                novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                                novaTransacao.Transacao = "Edição";
                                novaTransacao.Tabela = "SolicitacaoDiaria";
                                novaTransacao.Pagina = Request.Url.ToString();
                                novaTransacao.IdDiaria = null;
                                novaTransacao.Processo = null;
                                novaTransacao.Registro = Master.ObterRegistro<SolicitacaoDiaria>(ServidorSolicitacao);
                                novaTransacao.DataTransacao = DateTime.Now;
                                GestorDeLogTransacao.Inserir(novaTransacao);
                            }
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
                            GestorDeLogTransacao.Inserir(novaTransacao);

                            // Exclui a Diária
                            ServidorDiaria.Excluir(item); // Exclui a Diária do processo.
                        }
                        catch
                        { }
                    }
                }
                else
                {
                    int codigoServidorDiaria = gvDetails.SelectedIndex >= 0 ? int.Parse(gvDetails.DataKeys[gvDetails.SelectedIndex].Value.ToString()) : -1;

                    foreach (PendenciaDiaria itemPend in DiariaPendente.BuscaPorServidorDiaria(int.Parse(ServidorDiaria.BuscaServidorDiaria(codigoServidorDiaria).IdServidorDiaria.ToString()))) // Loop para ler as Pendências da Diárias do processo.
                    {
                        try
                        {
                            DiariaPendente.Excluir(itemPend); // Exclui a Pendência da Diária.

                            //Gera log
                            novaTransacao = new LogTransacao();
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
                    var idSolicitacao = ServidorDiaria.BuscaServidorDiaria(codigoServidorDiaria);

                    // Para Editar as Solicitações de Diárias registradas.
                    if (!string.IsNullOrEmpty(idSolicitacao.IdSolicitacaoDiaria.ToString()))
                    {
                        SolicitacaoDiaria ServidorSolicitacao = Solicitacao.BuscaSolicitacaoId(int.Parse(idSolicitacao.IdSolicitacaoDiaria.ToString()));

                        // Atualiza a Solicitação passando os campos de Id Diária e Processo para Nulo.
                        ServidorSolicitacao.IdDiaria = null;
                        ServidorSolicitacao.Processo = null;
                        ServidorSolicitacao.DataAtualizacao = DateTime.Now;// Data de Atualização
                        Solicitacao.Atualizar(ServidorSolicitacao);
                    }
                    var item = ServidorDiaria.BuscaServidorDiaria(codigoServidorDiaria);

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
                    GestorDeLogTransacao.Inserir(novaTransacao);

                    ServidorDiaria.Excluir(item); // Exclui a Diária do processo.
                }
                GestorDeProcesso GestorDeProcesso = new GestorDeProcesso();
                Diaria = GestorDeProcesso.BuscaPorId(int.Parse(lblIdDiaria.Text));
                listaDiariaGlobal = Diaria.ServidorDiaria.ToList();

                cbxExcluirTodos.Checked = false;
                StatusAtualDaTela = StatusTela.TL_INSERCAO2;
                MostrarMensagemDeSucesso("Exclusão de Participante(s) efetuada com sucesso.");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        protected void BindEmployeeDetails()
        {
            if (listaDiariaGlobal != null && listaDiariaGlobal.Count > 0)
            {
                gvDetails.DataSource = listaDiariaGlobal;
                gvDetails.DataBind();
            }
            else
            {
                listaDiariaGlobal = new List<ServidorDiaria>();
                listaDiariaGlobal.Add(new ServidorDiaria());
                listaDiariaGlobal[0].IdServidorDiaria = -1;
                gvDetails.DataSource = listaDiariaGlobal;
                gvDetails.DataBind();

                int columncount = gvDetails.Rows[0].Cells.Count;
                gvDetails.Rows[0].Cells.Clear();
                gvDetails.Rows[0].Cells.Add(new TableCell());
                gvDetails.Rows[0].Cells[0].ColumnSpan = columncount;
                gvDetails.Rows[0].Cells[0].Text = "Nenhum Servidor cadastrado";
            }
        }

        protected void gvDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowIndex >= 0)
                {
                    ServidorDiaria autorizacao = listaDiariaGlobal[e.Row.RowIndex + (gvDetails.PageIndex * 10)];
                    e.Row.Cells[2].Text = autorizacao.IdSolicitacaoDiaria.ToString() ?? "";
                    if (autorizacao.Servidor != null)
                    {
                        if (fValidaCpfs(autorizacao.Servidor.CPF) == 1)
                        {
                            e.Row.Cells[3].Text = autorizacao.Servidor.CPF + ' ' + autorizacao.Servidor.Nome;
                        }
                        else
                        {
                            e.Row.BackColor = System.Drawing.Color.Bisque;
                            e.Row.Cells[3].Text = autorizacao.Servidor.CPF + ' ' + autorizacao.Servidor.Nome;
                        }
                        e.Row.Cells[4].Text = autorizacao.TipoPrestouConta.Descricao;
                        e.Row.Cells[5].Text = String.Format("{0:dd/MM/yyyy}", autorizacao.DataViagem);
                        e.Row.Cells[6].Text = String.Format("{0:dd/MM/yyyy}", autorizacao.DataRetorno);
                    }
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void gvDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            Util.FocusControlOnPageLoad(pnlListaDiaria.ClientID, this.Page);
        }

        protected void btnEditarDiaria_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                int codigoServidorDiaria = gvDetails.SelectedIndex >= 0 ? int.Parse(gvDetails.DataKeys[gvDetails.SelectedIndex].Value.ToString()) : -1;

                if (codigoServidorDiaria < 0)
                    throw new ArgumentException("Favor selecionar o Servidor para a edição.");

                GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                ServidorDiaria LocalizaServidor = ServidorDiaria.BuscaServidorDiaria(codigoServidorDiaria);
                lblServidorDiaria.Text = LocalizaServidor.IdServidorDiaria.ToString();

                StatusAtualDaTela = StatusTela.TL_EDICAO3;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                DestacaCPFInvalidoCadadastro();
            }
        }

        protected void btnExcluirDiaria_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                if (cbxExcluirTodos.Checked)
                {
                    BoxConfirmarExclusaoDiaria.ExibirMensagem("Tem certeza que deseja excluir Todas Diárias deste Processo?");
                }
                else
                {
                    int codigoServidorDiaria = gvDetails.SelectedIndex >= 0 ? int.Parse(gvDetails.DataKeys[gvDetails.SelectedIndex].Value.ToString()) : -1;

                    if (codigoServidorDiaria < 0)
                        throw new ArgumentException("Favor selecionar o Servidor.");

                    //Abrir uma janela em popup solicitando confirmacao:
                    BoxConfirmarExclusaoDiaria.ExibirMensagem("Tem certeza que deseja excluir esta Diária?");
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                DestacaCPFInvalidoCadadastro();
            }
        }

        protected void btnNovaDiaria_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                StatusAtualDaTela = StatusTela.TL_INSERCAO3;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaDeParticipantes()
        {
            try
            {
                LimparMensagemDeErro();
                btnSalvarDiaria.Visible = true;
                gvDetails.SelectedIndex = -1;
                gvDetails.PageIndex = 0;

                int codigoDiaria = int.Parse(lblIdDiaria.Text);
                GestorDeProcesso GestorDeProcesso = new GestorDeProcesso();
                Diaria atualizaDiaria = GestorDeProcesso.BuscaPorId(codigoDiaria);
                CarregarTelaInserirEditarDiaria(atualizaDiaria);
                listaDiariaGlobal = atualizaDiaria.ServidorDiaria.ToList();

                cbxExcluirTodos.Visible = listaDiariaGlobal != null && listaDiariaGlobal.Count > 0;
                btnEditarDiaria.Visible = listaDiariaGlobal != null && listaDiariaGlobal.Count > 0;
                btnExcluirDiaria.Visible = listaDiariaGlobal != null && listaDiariaGlobal.Count > 0;
                BindEmployeeDetails();
                CarregarBarraDePaginacaoDiarias(int.Parse(gvDetails.PageIndex.ToString()));
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        #region Tela para Editar/Inserir um Participante

        #region Paginação

        void CarregarBarraDePaginacaoSolicitacao(int pg)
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

            if (grdSolicitacao.PageCount < num_fim)
                num_fim = grdSolicitacao.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }
            rptPagerSolicitacao.DataSource = tab;
            rptPagerSolicitacao.DataBind();
        }

        protected void rptPagerSolicitacao_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int pagina = -1;
            bool atualizar = false;

            LimparMensagemDeErro();
            grdSolicitacao.SelectedIndex = -1;

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = grdSolicitacao.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = grdSolicitacao.PageIndex + 1;
                    atualizar = pagina < grdSolicitacao.PageCount;
                    break;
            }

            if (atualizar)
                grdSolicitacao.PageIndex = pagina;

            grdSolicitacao.DataSource = listaSolicitacaoGlobal;
            grdSolicitacao.DataBind();
            CarregarBarraDePaginacaoSolicitacao(int.Parse(grdSolicitacao.PageIndex.ToString()));
        }

        #endregion

        #region Solicitação de Servidor com Pendência

        void EnviarEmail(string Processo, string Servidor, string EmailDestinatario, string NomeDestinatario, string DescPendencia, string Destino, string Motivo, List<Usuario> ListCC)
        {
            var novoEmail = new Email();

            novoEmail.Processo = Processo.ToString();
            novoEmail.Assunto = string.Format("Sistema de Controle de Diárias - Notificação do Processo: {0}", novoEmail.Processo);
            novoEmail.DataRegistro = DateTime.Now.ToString();
            novoEmail.Servidor = Servidor.ToString();
            novoEmail.EmailDestinatario = EmailDestinatario;
            novoEmail.NomeDestinatario = NomeDestinatario;

            // Criar o corpo e assunto da menssagem
            novoEmail.Descricao = string.Format("Prezado(a)," + "<br/><br/>" +
            "Informamos que existe uma nova solicitação de diária para o(a) servidor(a) <b>{0}</b>, mas consta no Sistema de Controle de Diária que o(a) servidor(a) encontra-se com pendência referente à prestação de conta da diária abaixo."
            + "<br/><br/>" +
            "<b>Processo: {1}</b>"
            + "<br/>" +
             "<b>Destino: {2}</b>"
            + "<br/>" +
             "<b>Motvo: {3}</b>"
            + "<br/>" +
            "<b>Pendência: {4}</b>"
            + "<br/><br/>" +
            "Solicitamos que a pendência acima seja regularizada para que seja liberada nova diária conforme consta no art. 4° e art. 6° §3° da Portaria 101-R de 13/11/2011."
            + "<br/><br/>" +
            "Qualquer duvida entre em contato no e-mail financeiro@sedu.es.gov.br"
            + "<br/><br/>" +
            "Atenciosamente,"
            + "<br/><br/><br/>" +
            "GEOFI/SEDU"
             + "<br/><br/>" +
            "<b>Este email foi enviado automaticamente, não é necessário responder.</b>", novoEmail.Servidor, novoEmail.Processo, Destino, Motivo, DescPendencia);

            List<ListItem> ListaCC = new List<ListItem>();

            //Verifica se a lista é null, se não for carrega para um lista generica
            if (ListCC != null)
                foreach (Usuario item in ListCC)
                    ListaCC.Add(new ListItem() { Value = item.Email.ToLower(), Text = item.Nome.ToString() });

            // Mandar Email para o Servidor e Solicitante
            Util.EnviarEmail(novoEmail, ListaCC, null);
        }

        protected void BoxConfirmarServidor_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                //Vincula a Solicitação com o Processo
                InserirSolicitacaoProcesso(int.Parse(lblIdSolicitacao.Text));

                //Usuário logado no sistema.
                GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();
                var Usuario = GestorDeUsuario.BuscaUsuarioPorNome(Session["login"].ToString());

                //Busca novamente a lista de diárias pendentes do servidor, para evitar o envio de email errado por causa da utilização do sistema em mais de uma aba no browser 
                GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                listaDiariaGlobal = ServidorDiaria.BuscaPorServidorEmAbertoMaisQ15Dias(int.Parse(lblIdServidor.Text)); //(Alterado para 15 Dias conforme RedMine #477)
                lblIdServidor.Text = string.Empty;

                string DescPendencia; //Descrição da Pendência

                if (listaDiariaGlobal[0].Status == 4)
                    DescPendencia = "REPROVADO - " + listaDiariaGlobal[0].Observacao.ToUpper();
                else
                {
                    DescPendencia = "AUSÊNCIA DE PRESTAÇÃO DE CONTAS";

                    PendenciaDiaria Pendencia = new PendenciaDiaria();
                    GestorDeDiariaPendente GestorDePendencia = new GestorDeDiariaPendente();
                    Pendencia = GestorDePendencia.BuscaPorPendenciaPrestacaoContaSemResposta(int.Parse(listaDiariaGlobal[0].IdServidorDiaria.ToString()));

                    //Senão existir pendencia  em alguma diária para este servidor, será lançada nova pendência de "AUSÊNCIA DE PRESTAÇÃO DE CONTAS"
                    if (Pendencia == null)
                    {
                        PendenciaDiaria itensPendencia = new PendenciaDiaria();
                        itensPendencia.IdServidorDiaria = int.Parse(listaDiariaGlobal[0].IdServidorDiaria.ToString());
                        itensPendencia.DataSolicitacao = DateTime.Now;
                        itensPendencia.Descricao = DescPendencia.ToUpper(); //AUSÊNCIA DE PRESTAÇÃO DE CONTAS
                        itensPendencia.idTipoPendencia = 1; //ID AUSÊNCIA DE PRESTAÇÃO DE CONTAS
                        itensPendencia.Processo = listaDiariaGlobal[0].Diaria.Processo;
                        itensPendencia.DataCriacao = DateTime.Now;         // Data de Criação
                        itensPendencia.DataAtualizacao = DateTime.Now;     // Data de Atualização
                        itensPendencia.IdUsuario = Usuario.IdUsuario;

                        ServidorDiaria upServidorDiaria;
                        upServidorDiaria = ServidorDiaria.BuscaServidorDiaria(int.Parse(listaDiariaGlobal[0].IdServidorDiaria.ToString()));
                        upServidorDiaria.DataAtualizacao = DateTime.Now;// Data de Atualização
                        upServidorDiaria.Status = (int)Status.ComPendencia;

                        GestorDePendencia.Inserir(itensPendencia); // Insere Pendência
                        ServidorDiaria.Atualizar(upServidorDiaria); // Atualiza o Status para Com Pendência na tabela de ServidorDiaria
                    }
                }
                string Destino = "Solicitação não é Online";
                string Motivo = "Solicitação não é Online";

                //Se a Pendência for de uma solicitação online obtém-se o Servidor para enviar o email de Notificação
                SolicitacaoDiaria Solicitacao = new SolicitacaoDiaria();
                if (!string.IsNullOrEmpty(listaDiariaGlobal[0].IdSolicitacaoDiaria.ToString()))
                {
                    GestorDeSolicitacao GestorDeSolicitacao = new GestorDeSolicitacao();
                    Solicitacao = GestorDeSolicitacao.BuscaSolicitacaoId(int.Parse(listaDiariaGlobal[0].IdSolicitacaoDiaria.ToString()));

                    Destino = Solicitacao.Destino.ToUpper();
                    Motivo = Solicitacao.Motivo.ToUpper();

                    // Lista com todos usuarios ativos e com perfil de solicitante(5) do setor do usuário da solicitação
                    var ListaSolicitantesAtivos = GestorDeUsuario.BuscaUsuarioAtivoDepartamento(Solicitacao.Usuario.Departamento, 5); // Solicitação RedMine #389

                    //Email para Solicitante
                    EnviarEmail(listaDiariaGlobal[0].Diaria.Processo, listaDiariaGlobal[0].Servidor.Nome, Solicitacao.Usuario.Email.ToLower(), Solicitacao.Usuario.Nome, DescPendencia.ToUpper(), Destino.ToUpper(), Motivo.ToUpper(), ListaSolicitantesAtivos);
                }

                //Email para Servidor
                EnviarEmail(listaDiariaGlobal[0].Diaria.Processo, listaDiariaGlobal[0].Servidor.Nome, listaDiariaGlobal[0].Servidor.Email.ToLower(), listaDiariaGlobal[0].Servidor.Nome, DescPendencia.ToUpper(), Destino.ToUpper(), Motivo.ToUpper(), null);
                //Email para Usuario
                EnviarEmail(listaDiariaGlobal[0].Diaria.Processo, listaDiariaGlobal[0].Servidor.Nome, Usuario.Email.ToLower(), Usuario.Nome.ToString(), DescPendencia.ToUpper(), Destino.ToUpper(), Motivo.ToUpper(), null);

            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        protected void grdSolicitacao_SelectedIndexChanged(object sender, EventArgs e)
        {
            Util.FocusControlOnPageLoad(dvListaSolicitacao.ClientID, this.Page);
        }

        protected void grdSolicitacao_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowIndex >= 0)
                {
                    SolicitacaoDiaria Solicitacao = listaSolicitacaoGlobal[e.Row.RowIndex + (grdSolicitacao.PageIndex * 10)];

                    if (Solicitacao.Servidor != null)
                    {
                        if (fValidaCpfs(Solicitacao.Servidor.CPF) == 1)
                        {
                            e.Row.Cells[2].Text = Solicitacao.Servidor.CPF + ' ' + Solicitacao.Servidor.Nome;
                        }
                        else
                        {
                            e.Row.BackColor = System.Drawing.Color.Bisque;
                            e.Row.Cells[2].Text = Solicitacao.Servidor.CPF + ' ' + Solicitacao.Servidor.Nome;
                        }
                        e.Row.Cells[3].Text = Solicitacao.Destino;
                        e.Row.Cells[4].Text = String.Format("{0:dd/MM/yyyy}", Solicitacao.DataViagem);
                        e.Row.Cells[5].Text = String.Format("{0:dd/MM/yyyy}", Solicitacao.DataChegada);
                    }
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void BindEmployeeSolicitacao()
        {
            if (listaSolicitacaoGlobal != null && listaSolicitacaoGlobal.Count > 0)
            {
                grdSolicitacao.DataSource = listaSolicitacaoGlobal;
                grdSolicitacao.DataBind();
            }
            else
            {
                listaSolicitacaoGlobal = new List<SolicitacaoDiaria>();
                listaSolicitacaoGlobal.Add(new SolicitacaoDiaria());
                listaSolicitacaoGlobal[0].IdSolicitacao = -1;
                grdSolicitacao.DataSource = listaSolicitacaoGlobal;
                grdSolicitacao.DataBind();

                int columncount = gvDetails.Rows[0].Cells.Count;
                grdSolicitacao.Rows[0].Cells.Clear();
                grdSolicitacao.Rows[0].Cells.Add(new TableCell());
                grdSolicitacao.Rows[0].Cells[0].ColumnSpan = columncount;
                grdSolicitacao.Rows[0].Cells[0].Text = "Nenhuma Solicitação cadastrada";
            }
        }

        void LimparCamposEditarInserirParticipante(bool value)
        {
            if (value)
            {
                ddlServidorParticipante.Items.Clear();
                ddlServidorParticipante.Items.Add(new ListItem("SELECIONE UM SERVIDOR", "0"));
                ddlServidorParticipante.SelectedIndex = -1;

                ddlGerenciaParticipante.Items.Clear();
                ddlGerenciaParticipante.Items.Add(new ListItem("SELECIONE UMA GERÊNCIA", "0"));
                ddlGerenciaParticipante.SelectedIndex = -1;

                ddlPrestouContaParticipante.Items.Clear();
                ddlPrestouContaParticipante.Items.Add(new ListItem("SELECIONE UM TIPO DE PRESTAÇÃO DE CONTAS", "0"));
                ddlPrestouContaParticipante.SelectedIndex = -1;
            }
            else
            {
                ddlServidorParticipante.SelectedIndex = -1;
                ddlGerenciaParticipante.SelectedIndex = -1;
                ddlPrestouContaParticipante.SelectedIndex = 2;// Não
            }
            txtCod.Text = string.Empty;
            txtDataViagemServidor.Text = string.Empty;
            txtDataRetornoServidor.Text = string.Empty;
            txtDataViagemServidor.Enabled = true;
            txtDataRetornoServidor.Enabled = true;
        }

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

        void DestacaCPFInvalidoCadadastro()
        {
            for (int i = 1; i < ddlServidorParticipante.Items.Count; i++)
            {
                string dados = ddlServidorParticipante.Items[i].Text;
                if (fValidaCpfs(dados.Substring(0, 14)) == 0)
                    ddlServidorParticipante.Items[i].Attributes.Add("style", "color:red");
                else
                    ddlServidorParticipante.Items[i].Attributes.Add("style", "color:back");
            }
        }

        void CarregarComboGerenciaEditarParticipante(int idGerencia)
        {
            GestorDeGerencia GestorDeGerencia = new GestorDeGerencia();
            foreach (var r in GestorDeGerencia.BuscaGerencia())
                ddlGerenciaParticipante.Items.Add(new ListItem(r.Nome, r.IdGerencia.ToString()));

            //selecionar...
            ListItem itemGerenciaParticipante = ddlGerenciaParticipante.Items.FindByValue(idGerencia.ToString());
            if (itemGerenciaParticipante != null)
                ddlGerenciaParticipante.SelectedIndex = ddlGerenciaParticipante.Items.IndexOf(itemGerenciaParticipante);
        }

        void CarregarComboServidorEditarParticipante(int idServidor)
        {
            GestorDeServidor GestorDeServidor = new GestorDeServidor();
            foreach (var r in GestorDeServidor.BuscaServidor())
                ddlServidorParticipante.Items.Add(new ListItem(string.Format("{0} - {1}", r.CPF, r.Nome), r.IdServidor.ToString()));

            //selecionar...
            ListItem itemServidorParticipante = ddlServidorParticipante.Items.FindByValue(idServidor.ToString());
            if (itemServidorParticipante != null)
                ddlServidorParticipante.SelectedIndex = ddlServidorParticipante.Items.IndexOf(itemServidorParticipante);
        }

        void CarregarComboPrContaEditarParticipante(int IdTipoPrestouConta)
        {
            GestorDeTipoPrestouConta GestorDeTipoPrestouConta = new GestorDeTipoPrestouConta();
            ddlPrestouContaParticipante.DataSource = GestorDeTipoPrestouConta.BuscaTipoPrestouConta();
            ddlPrestouContaParticipante.DataBind();

            //Selecionar...
            ListItem itemPrestouContaParticipante = ddlPrestouContaParticipante.Items.FindByValue(IdTipoPrestouConta.ToString());
            if (itemPrestouContaParticipante != null)
                ddlPrestouContaParticipante.SelectedIndex = ddlPrestouContaParticipante.Items.IndexOf(itemPrestouContaParticipante);
        }

        void ValidarEdicaoParticipante()
        {
            //Os campos abaixo (txtDataViagemServidor e txtDataRetornoServidor) so para Tela de Edição e de Diárias antigas
            if (StatusAtualDaTela == StatusTela.TL_EDICAO3 && string.IsNullOrEmpty(lblIdSolicitacao.Text))
            {
                if ((txtDataViagemServidor.Text == "") || (txtDataViagemServidor.Text == "__/__/____"))
                    throw new ArgumentException("Favor informar a Data da Viagem.");
                if ((txtDataRetornoServidor.Text == "") || (txtDataRetornoServidor.Text == "__/__/____"))
                    throw new ArgumentException("Favor informar a Data de Retorno.");
                if (txtDataViagemServidor.Text != "" && txtDataViagemServidor.Text != "__/__/____" && txtDataRetornoServidor.Text != "" && txtDataRetornoServidor.Text != "__/__/____")
                    if (DateTime.Parse(txtDataRetornoServidor.Text) < DateTime.Parse(txtDataViagemServidor.Text))
                        throw new ArgumentException("A Data de Retorno não deve ser anterior a Data da Viagem.");
            }
            else
            {
                if (rbGerencia.Checked)
                    if (ddlGerenciaParticipante.SelectedItem.Text == "SELECIONE UMA GERÊNCIA")
                        throw new ArgumentException("Favor selecionar uma Gerência");
                    else
                        if (rbServidor.Checked)
                        {
                            if (!((fValidaCpfs(ddlServidorParticipante.SelectedItem.ToString()) == 1) | (ddlServidorParticipante.SelectedIndex == 0)))
                                throw new ArgumentException("Favor alterar o CPF do funcionário, pois o mesmo está errado.");
                            if (ddlServidorParticipante.SelectedItem.Text == "SELECIONE UM SERVIDOR")
                                throw new ArgumentException("Favor selecionar um Servidor");
                        }
                        else
                            if (rbCod.Checked)
                                if (string.IsNullOrEmpty(txtCod.Text))
                                    throw new ArgumentException("Favor informar o Código da Solicitação");
            }

            if (ddlPrestouContaParticipante.SelectedItem.Text == "SELECIONE UM TIPO DE PRESTAÇÃO DE CONTAS")
                throw new ArgumentException("Favor selecionar um Tipo de Prestação de Contas");

            if (StatusAtualDaTela == StatusTela.TL_INSERCAO3) // Se for uma inserção de solicitação.
                if (int.Parse(listaSolicitacaoGlobal[0].IdSolicitacao.ToString()) == -1) // Se a lista de solicitações for vazia
                {
                    listaSolicitacaoGlobal = null;
                    grdSolicitacao.SelectedIndex = -1;
                    grdSolicitacao.PageIndex = 0;
                    BindEmployeeSolicitacao();
                    throw new ArgumentException("Não existe nenhuma Solicitação cadastrada para o Servidor selecionado.");
                }
        }

        bool ValidarJaPrestouConta15d(int codigoServidor)
        {
            try
            {
                GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                listaDiariaGlobal = ServidorDiaria.BuscaPorServidorEmAbertoMaisQ15Dias(codigoServidor); //(Alterado para 15 Dias conforme RedMine #477)

                if (listaDiariaGlobal.Count > 0)
                {
                    string lsProcesso = listaDiariaGlobal[0].Diaria.Processo;
                    if (lsProcesso != "")
                        BoxConfirmarServidor.ExibirMensagem("Existe diária pendente de prestação de contas para este servidor no processo Nº " + lsProcesso + ". Orientamos regularizar a prestação de contas para que ocorra o pagamento desta solicitação. DESEJA CONTINUAR?");
                    return false; // Existe pendência de prestação de contas
                }
                else
                    return true;// Não existe pendência de prestação de contas
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                return true;
            }
        }

        void InserirSolicitacaoProcesso(int codigoSolicitacao)
        {
            try
            {
                int codigoDiaria = int.Parse(lblIdDiaria.Text);
                int prestouConta = int.Parse(ddlPrestouContaParticipante.SelectedValue);

                ServidorDiaria serv_diaria = new ServidorDiaria();
                GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                GestorDeProcesso GestorDeProcesso = new GestorDeProcesso();
                GestorDeSolicitacao Solicitacao = new GestorDeSolicitacao();

                SolicitacaoDiaria buscaSolicitacao = Solicitacao.BuscaSolicitacaoId(codigoSolicitacao);

                //Inserção dos dados da solicitação no Processo
                serv_diaria.IdDiaria = codigoDiaria;
                serv_diaria.IdTipoBaixa = 2; //não
                serv_diaria.Status = prestouConta != 4 ? (int)Status.EmAnalise : (int)Status.Cancelada; // Status Cancelado = 5
                serv_diaria.DataCriacao = DateTime.Now;                 // Data de Criação 
                serv_diaria.IdServidor = buscaSolicitacao.IdServidor;   //codigoServidor;
                serv_diaria.DataViagem = buscaSolicitacao.DataViagem;   // dataViagem; 
                serv_diaria.DataRetorno = buscaSolicitacao.DataChegada; //dataRetorno;
                serv_diaria.IdTipoPrestouConta = prestouConta;
                serv_diaria.IdSolicitacaoDiaria = buscaSolicitacao.IdSolicitacao; // Id da Solicitação
                serv_diaria.DataAtualizacao = DateTime.Now;     // Data de Atualização
                ServidorDiaria.Inserir(serv_diaria);

                //Inserção dos dados do Processo no registro da solicitação
                buscaSolicitacao.DataAtualizacao = DateTime.Now;    // Data de Atualização
                buscaSolicitacao.IdDiaria = codigoDiaria;
                buscaSolicitacao.Processo = GestorDeProcesso.BuscaPorId(codigoDiaria).Processo.ToString();
                Solicitacao.Atualizar(buscaSolicitacao);

                CarregarTelaEditarParticipante();
                MostrarMensagemDeSucesso("A Diária do Servidor foi cadastrada com sucesso.");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        void ValidarConflitoDataDiaria(int codigoServidor, DateTime dataViagem, DateTime dataRetorno)
        {
            GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
            var listaConflito = ServidorDiaria.BuscaServidorConflitoDtDiaria(codigoServidor, int.Parse(lblServidorDiaria.Text), dataViagem, dataRetorno);

            if (listaConflito != null)
            {
                string lsProcesso = listaConflito.Diaria.Processo;
                throw new ArgumentException("Servidor já está cadastrado em uma diária no período. Processo Nº " + lsProcesso);
            }
        }

        void CarregarCamposTela(bool valor)
        {
            divGerencia.Visible = !valor;
            divCod.Visible = !valor;
            divData.Visible = valor;
            dvListaSolicitacao.Visible = !valor;
            ddlGerenciaParticipante.Enabled = valor;
        }

        protected void rbGerencia_CheckedChanged(object sender, EventArgs e)
        {
            //Data Viagem
            LimparMensagemDeErro();
            LimparCamposEditarInserirParticipante(false);
            ddlGerenciaParticipante.Enabled = true;
            ddlServidorParticipante.Enabled = false;
            txtCod.Enabled = false;
            rbServidor.Checked = false;
            rbCod.Checked = false;
            dvListaSolicitacao.Visible = false;
            ddlGerenciaParticipante.Focus();
        }

        protected void rbServidor_CheckedChanged(object sender, EventArgs e)
        {
            //Servidor
            LimparMensagemDeErro();
            LimparCamposEditarInserirParticipante(false);
            ddlGerenciaParticipante.Enabled = false;
            ddlServidorParticipante.Enabled = true;
            txtCod.Enabled = false;
            rbGerencia.Checked = false;
            rbCod.Checked = false;
            dvListaSolicitacao.Visible = false;
            DestacaCPFInvalidoCadadastro();
            ddlServidorParticipante.Focus();
        }

        protected void rbCod_CheckedChanged(object sender, EventArgs e)
        {
            //Código Solicitação
            LimparMensagemDeErro();
            LimparCamposEditarInserirParticipante(false);
            ddlGerenciaParticipante.Enabled = false;
            ddlServidorParticipante.Enabled = false;
            txtCod.Enabled = true;
            rbGerencia.Checked = false;
            rbServidor.Checked = false;
            dvListaSolicitacao.Visible = false;
            DestacaCPFInvalidoCadadastro();
            txtCod.Focus();
        }

        protected void ddlGerenciaParticipante_SelectedIndexChanged(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            GestorDeSolicitacao GestorDeSolicitacao = new GestorDeSolicitacao();
            listaSolicitacaoGlobal = GestorDeSolicitacao.BuscaSolicitacaoSetor(ddlGerenciaParticipante.SelectedItem.ToString());
            grdSolicitacao.SelectedIndex = -1;
            grdSolicitacao.PageIndex = 0;
            BindEmployeeSolicitacao();
            CarregarBarraDePaginacaoSolicitacao(int.Parse(grdSolicitacao.PageIndex.ToString()));
            ddlPrestouContaParticipante.Focus();

            dvListaSolicitacao.Visible = true;
            Util.FocusControlOnPageLoad(dvListaSolicitacao.ClientID, this.Page);
        }

        protected void ddlServidorParticipante_SelectedIndexChanged(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            GestorDeSolicitacao GestorDeSolicitacao = new GestorDeSolicitacao();
            listaSolicitacaoGlobal = GestorDeSolicitacao.BuscaSolicitacaoServidor(int.Parse(ddlServidorParticipante.SelectedValue.ToString()));
            grdSolicitacao.SelectedIndex = -1;
            grdSolicitacao.PageIndex = 0;
            BindEmployeeSolicitacao();
            CarregarBarraDePaginacaoSolicitacao(int.Parse(grdSolicitacao.PageIndex.ToString()));
            ddlPrestouContaParticipante.Focus();

            dvListaSolicitacao.Visible = true;
            Util.FocusControlOnPageLoad(dvListaSolicitacao.ClientID, this.Page);
        }

        protected void txtCod_TextChanged(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            GestorDeSolicitacao GestorDeSolicitacao = new GestorDeSolicitacao();
            if (GestorDeSolicitacao.BuscaSolicitacaoDesvId(int.Parse(txtCod.Text)) != null)
            {
                listaSolicitacaoGlobal = new List<SolicitacaoDiaria>();
                listaSolicitacaoGlobal.Add(GestorDeSolicitacao.BuscaSolicitacaoDesvId(int.Parse(txtCod.Text)));
            }
            else
                listaSolicitacaoGlobal = null;
            grdSolicitacao.SelectedIndex = -1;
            grdSolicitacao.PageIndex = 0;
            BindEmployeeSolicitacao();
            CarregarBarraDePaginacaoSolicitacao(int.Parse(grdSolicitacao.PageIndex.ToString()));
            ddlPrestouContaParticipante.Focus();

            dvListaSolicitacao.Visible = true;
            Util.FocusControlOnPageLoad(dvListaSolicitacao.ClientID, this.Page);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            rbGerencia.Checked = false;
            rbServidor.Checked = false;
            StatusAtualDaTela = StatusTela.TL_INSERCAO2;
        }

        protected void btnSalvarDiaria_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                ValidarEdicaoParticipante();

                if (StatusAtualDaTela == StatusTela.TL_INSERCAO3)
                {
                    //Inserção
                    int codigoSolicitacao = grdSolicitacao.SelectedIndex >= 0 ? int.Parse(grdSolicitacao.DataKeys[grdSolicitacao.SelectedIndex].Value.ToString()) : -1;

                    if (codigoSolicitacao < 0)
                        throw new ArgumentException("Favor selecionar uma Solicitação.");

                    GestorDeSolicitacao Solicitacao = new GestorDeSolicitacao();
                    if (Solicitacao.BuscaSolicitacaoDesvId(codigoSolicitacao) == null) // Verifica se solicitação já foi vinculada
                    {
                        CarregarTelaEditarParticipante();
                        throw new ArgumentException("A Solicitação já foi vinculada.");
                    }

                    SolicitacaoDiaria ServidorSolicitacao = Solicitacao.BuscaSolicitacaoId(codigoSolicitacao);

                    lblIdSolicitacao.Text = codigoSolicitacao.ToString();
                    lblIdServidor.Text = ServidorSolicitacao.IdServidor.ToString();

                    // Valida na inserção de uma nova Diária se o Servidor tem prestação de conta (pedência) para fazer há mais de 15 dias
                    if (ValidarJaPrestouConta15d(ServidorSolicitacao.IdServidor)) //(Alterado para 15 Dias conforme RedMine #477)
                        InserirSolicitacaoProcesso(codigoSolicitacao);
                    else
                        CarregarTelaEditarParticipante();
                }
                else
                {
                    //Edição
                    GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                    ServidorDiaria serv_diaria = ServidorDiaria.BuscaServidorDiaria(int.Parse(lblServidorDiaria.Text));

                    //Campos da Diária do Servidor
                    int codigoServidor = int.Parse(ddlServidorParticipante.SelectedValue);
                    int prestouConta = int.Parse(ddlPrestouContaParticipante.SelectedValue);

                    if (string.IsNullOrEmpty(lblIdSolicitacao.Text)) // Para Editar as Diárias antigas, antes da criação da tela de solicitação.
                    {
                        bool fazer_validacao = true;
                        DateTime dataViagem = DateTime.Parse(txtDataViagemServidor.Text);
                        DateTime dataRetorno = DateTime.Parse(txtDataRetornoServidor.Text);

                        // O campo (fazer_validacao) recebe FALSE se o campos de Servidor e Datas não forem alterados, sendo assim o campo (fazer_validacao) será utilizado 
                        //  para não passar pela validação de conflito de datas.
                        fazer_validacao = (serv_diaria.IdServidor != codigoServidor) || (serv_diaria.DataViagem != dataViagem) || (serv_diaria.DataRetorno != dataRetorno);

                        // Se esses tipos de Prestação de Contas forem alterados
                        if (serv_diaria.Status != 1 && (serv_diaria.IdTipoPrestouConta.Equals(1) || serv_diaria.IdTipoPrestouConta.Equals(5)))
                        {
                            throw new ArgumentException("A alteração Não pode ser realizada, pois o Servidor Participante já Prestou Conta para esta Diária");
                        }
                        serv_diaria.Status = (prestouConta != 4) && (prestouConta != 16) ? (int)Status.EmAnalise : (int)Status.Cancelada; // Status Cancelado = 5 e 16 (Não é a melhor maneira de se implementar verificando um código (5 e 16) que pode ser editado, mas não foi pensado nisso no inicio do projeto.
                        //  Por isso foi desabilitar a tela de cadastro de Tipo de Prestação de Contas, para impedir alterações na tabela de TipoPrestacaoConta). RedMine #396
                        if (serv_diaria.Status == (int)Status.Cancelada) // Status Cancelado = 5 
                            serv_diaria.IdTipoBaixa = 2; // Baixa Não
                        serv_diaria.IdServidor = codigoServidor;
                        serv_diaria.DataViagem = dataViagem;
                        serv_diaria.DataRetorno = dataRetorno;
                        serv_diaria.IdTipoPrestouConta = prestouConta;
                        serv_diaria.DataAtualizacao = DateTime.Now;// Data de Atualização

                        if (fazer_validacao)
                            ValidarConflitoDataDiaria(codigoServidor, serv_diaria.DataViagem ?? DateTime.Now, serv_diaria.DataRetorno ?? DateTime.Now);
                    }
                    else
                    {
                        serv_diaria.Status = (prestouConta != 4) && (prestouConta != 16) ? (int)Status.EmAnalise : (int)Status.Cancelada; // Status Cancelado = 5 e 16 (Não é a melhor maneira de se implementar verificando um código (5 e 16) que pode ser editado, mas não foi pensado nisso no inicio do projeto.
                        //  Por isso foi desabilitar a tela de cadastro de Tipo de Prestação de Contas, para impedir alterações na tabela de TipoPrestacaoConta). RedMine #396
                        if (serv_diaria.Status == (int)Status.Cancelada) // Status Cancelado = 5
                            serv_diaria.IdTipoBaixa = 2; // Baixa Não
                        serv_diaria.IdTipoPrestouConta = prestouConta;
                        serv_diaria.DataAtualizacao = DateTime.Now; // Data de Atualização
                    }
                    ServidorDiaria.Atualizar(serv_diaria);

                    //Busca pendência nesta Diária
                    PendenciaDiaria itensPendencia;
                    GestorDeDiariaPendente GestorDePendencia = new GestorDeDiariaPendente();
                    itensPendencia = GestorDePendencia.BuscaPorPendenciaPrestacaoContaSemResposta(int.Parse(lblServidorDiaria.Text));

                    //Se Tipo Prestou Conta != Não e Cancelado e se existir pendencia de "AUSÊNCIA DE PRESTAÇÃO DE CONTAS" para esta diária, será lançada a Data de Resposta na pendência e atualizado o Status para Em Analise
                    if (prestouConta != 2 && prestouConta != 4 && prestouConta != 16 && itensPendencia != null)
                    {
                        itensPendencia.DataResposta = DateTime.Now;
                        itensPendencia.DataAtualizacao = DateTime.Now;     // Data de Atualização
                        ServidorDiaria upServidorDiaria;
                        upServidorDiaria = ServidorDiaria.BuscaServidorDiaria(int.Parse(lblServidorDiaria.Text));
                        upServidorDiaria.DataAtualizacao = DateTime.Now;   // Data de Atualização
                        upServidorDiaria.Status = (int)Status.EmAnalise;
                        GestorDePendencia.Atualizar(itensPendencia);  // Insere a Data de Resposta na Pendência
                        ServidorDiaria.Atualizar(upServidorDiaria);   // Atualiza o Status para Em Analise na tabela de ServidorDiaria
                    }

                    //Gera log
                    GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                    LogTransacao novaTransacao = new LogTransacao();
                    novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                    novaTransacao.Transacao = "Edição";
                    novaTransacao.Tabela = "ServidorDiaria";
                    novaTransacao.Pagina = Request.Url.ToString();
                    novaTransacao.IdDiaria = serv_diaria.IdDiaria;
                    novaTransacao.IdServidorDiaria = serv_diaria.IdServidorDiaria;
                    novaTransacao.IdServidor = serv_diaria.IdServidor;
                    novaTransacao.IdSolicitacao = serv_diaria.IdSolicitacaoDiaria == null ? null : serv_diaria.IdSolicitacaoDiaria;
                    novaTransacao.Processo = serv_diaria.Diaria.Processo.ToString();
                    novaTransacao.Registro = Master.ObterRegistro<ServidorDiaria>(serv_diaria);
                    novaTransacao.DataTransacao = DateTime.Now;
                    GestorDeLogTransacao.Inserir(novaTransacao);

                    StatusAtualDaTela = StatusTela.TL_INSERCAO2;
                    MostrarMensagemDeSucesso("Servidor Participante alterado com sucesso.");
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                DestacaCPFInvalidoCadadastro();
            }
        }

        private void CarregarTelaEditarParticipante()
        {
            switch (StatusAtualDaTela)
            {
                case StatusTela.TL_INSERCAO3:
                    lblTitulo.Text = "Cadastro de Diária - Diárias Solicitadas";
                    LimparCamposEditarInserirParticipante(true);
                    CarregarCamposTela(false);
                    CarregarComboGerenciaEditarParticipante(0);
                    CarregarComboServidorEditarParticipante(0);
                    DestacaCPFInvalidoCadadastro();
                    CarregarComboPrContaEditarParticipante(0);
                    ddlServidorParticipante.SelectedIndex = 0;
                    ddlPrestouContaParticipante.SelectedIndex = 2; // Prestou Conta: Não
                    rbGerencia.Visible = true;
                    rbGerencia.Checked = false;
                    rbServidor.Visible = true;
                    rbServidor.Checked = false;
                    rbCod.Visible = true;
                    rbCod.Checked = true;
                    ddlGerenciaParticipante.Enabled = false;
                    ddlServidorParticipante.Enabled = false;
                    txtCod.Enabled = true;
                    txtCod.Focus();
                    dvListaSolicitacao.Visible = false;
                    grdSolicitacao.Enabled = true;
                    break;

                case StatusTela.TL_EDICAO3:
                    lblTitulo.Text = "Edição de Diária - Diárias Solicitadas";
                    LimparCamposEditarInserirParticipante(true);
                    GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                    ServidorDiaria LocalizaServidor = ServidorDiaria.BuscaServidorDiaria(int.Parse(lblServidorDiaria.Text));

                    GestorDeGerencia Gerencia = new GestorDeGerencia();
                    CarregarComboGerenciaEditarParticipante(LocalizaServidor.Diaria.IdGerencia); // Gerência do Processo
                    CarregarComboServidorEditarParticipante(LocalizaServidor.IdServidor);
                    CarregarComboPrContaEditarParticipante(LocalizaServidor.IdTipoPrestouConta);
                    rbGerencia.Visible = false;
                    rbServidor.Visible = false;
                    rbCod.Visible = false;
                    ddlServidorParticipante.Enabled = false;
                    txtCod.Enabled = false;
                    lblIdSolicitacao.Text = LocalizaServidor.IdSolicitacaoDiaria.ToString();
                    txtCod.Text = lblIdSolicitacao.Text;

                    //Para Editar as Diárias antigas, antes da criação da tela de solicitação.
                    if (string.IsNullOrEmpty(lblIdSolicitacao.Text))
                    {
                        CarregarCamposTela(true);
                        txtDataViagemServidor.Text = (LocalizaServidor.DataViagem.ToString() ?? txtDataViagem.Text);
                        txtDataRetornoServidor.Text = (LocalizaServidor.DataRetorno.ToString() ?? txtDataRetorno.Text);
                        ddlServidorParticipante.Focus();
                    }
                    else
                    {
                        //Para Editar as Diárias originadas de solicitações so poderá editar o Tipo de Prestação de Contas.
                        CarregarCamposTela(false);
                        ddlPrestouContaParticipante.Focus();
                        GestorDeSolicitacao GestorDeSolicitacao = new GestorDeSolicitacao();
                        var solicitacao = new List<SolicitacaoDiaria>();
                        solicitacao.Add(GestorDeSolicitacao.BuscaSolicitacaoId(LocalizaServidor.IdSolicitacaoDiaria.Value));
                        listaSolicitacaoGlobal = solicitacao;
                        grdSolicitacao.DataSource = listaSolicitacaoGlobal;
                        grdSolicitacao.DataBind(); //Carregar o Grid com a solicitação
                        grdSolicitacao.Enabled = false;
                        CarregarBarraDePaginacaoSolicitacao(int.Parse(grdSolicitacao.PageIndex.ToString()));
                    }
                    Util.FocusControlOnPageLoad(pnlCadastroDiaria.ClientID, this.Page);
                    break;
            }
        }

        #endregion
    }
}