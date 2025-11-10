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
using System.Globalization;

namespace ControleDiarias.View.Controle
{
    /// <summary>
    /// Tela responsável por Cadastrar, Editar e Excluir uma Diária.
    /// Esta Tela é temporaria, será desativada com a implantação da Tela de Solicitação de Diária Online
    /// por isso o código não foi melhorado
    /// </summary>
    public partial class CadastrarDiaria : System.Web.UI.Page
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

        private List<Diaria> listaProcessoGlobal
        {
            get
            {
                var lista = (List<Diaria>)Session["listaProcesso"];
                return lista;
            }
            set
            {
                Session["listaProcesso"] = value;
            }
        }

        //private List<Diaria> listaProcessoGlobal = new List<Diaria>();

        private List<ServidorDiaria> listaDiariaGlobal
        {
            get
            {
                var lista = (List<ServidorDiaria>)Session["listaDiaria"];
                return lista;
            }
            set
            {
                Session["listaDiaria"] = value;
            }
        }

        //private List<ServidorDiaria> listaDiariaGlobal = new List<ServidorDiaria>();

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
            //btnCancelarProcesso.Visible = value;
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
                lblTitulo.Text = "Listagem de Processo";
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
                lblTitulo.Text = "Pesquisa de Processo";
                FiltroDiaria.LimparCamposTelaBusca(true);
                FiltroDiaria.LimparSelecao(false);

                //Limpa Grid de Diária
                grdDiarias.SelectedIndex = -1;
                grdDiarias.DataSource = null;
                listaProcessoGlobal = null;
            }
            FiltroDiaria.CarregarCombos();
            //rblFiltro_SelectedIndexChanged(this, null);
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
                    catch
                    { }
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
            lblTitulo.Text = "Listagem de Processo";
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

                //lblIdDiaria.Text = grdDiarias.DataKeys[grdDiarias.SelectedIndex].Value.ToString();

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
            ddlTipoDiaria.Items[4].Enabled = false; // Não apresentar a opção de tipo de diária Indefinida/Alterar Depois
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
            //var processo = service.ConsultarProcessoSimplesPorString(txtProcesso.Text);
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
                GestorDeProcesso GestorDeProcesso = new GestorDeProcesso();

                if (StatusAtualDaTela == StatusTela.TL_INSERCAO)
                {
                    if (GestorDeProcesso.BuscaPorProcesso(txtProcesso.Text).Count == 0) // Verifica se ao cadastrar um processo e o número do mesmo já não está cadastrado.
                    {
                        Diaria novoProcesso = new Diaria();

                        novoProcesso.Processo = txtProcesso.Text;
                        novoProcesso.DataViagem = DateTime.Parse(txtDataViagem.Text);

                        if (!string.IsNullOrEmpty(txtDataRetorno.Text) && txtDataRetorno.Text != "__/__/____")
                            novoProcesso.DataRetorno = DateTime.Parse(txtDataRetorno.Text);

                        novoProcesso.IdGerencia = int.Parse(ddlGerencia.SelectedValue);
                        novoProcesso.IdTipoDiaria = int.Parse(ddlTipoDiaria.SelectedValue);

                        GestorDeProcesso.Inserir(novoProcesso);
                        lblIdDiaria.Text = novoProcesso.IdDiaria.ToString();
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
                    Diaria atualizarProcesso = GestorDeProcesso.BuscaPorId(int.Parse(lblIdDiaria.Text));

                    if ((GestorDeProcesso.BuscaPorProcesso(txtProcesso.Text).Count >= 1) && (atualizarProcesso.Processo != txtProcesso.Text)) // Verifica se ao atualizar um processo e o número for alterado, se mesmo já não está cadastrado.
                    {
                        throw new ArgumentException("Número de Processo já cadastrado.");
                    }
                    else
                    {
                        atualizarProcesso.Processo = txtProcesso.Text;
                        atualizarProcesso.DataViagem = DateTime.Parse(txtDataViagem.Text);

                        if (!string.IsNullOrEmpty(txtDataRetorno.Text) && txtDataRetorno.Text != "__/__/____")
                            atualizarProcesso.DataRetorno = DateTime.Parse(txtDataRetorno.Text);

                        atualizarProcesso.IdGerencia = int.Parse(ddlGerencia.SelectedValue);
                        atualizarProcesso.IdTipoDiaria = int.Parse(ddlTipoDiaria.SelectedValue);
                        GestorDeProcesso.Atualizar(atualizarProcesso);

                        //Gera log
                        GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                        LogTransacao novaTransacao = new LogTransacao();
                        novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                        novaTransacao.Transacao = "Edição";
                        novaTransacao.Tabela = "Diaria";
                        novaTransacao.Pagina = Request.Url.ToString();
                        novaTransacao.IdDiaria = atualizarProcesso.IdDiaria;
                        novaTransacao.Processo = atualizarProcesso.Processo.ToString();
                        novaTransacao.Registro = Master.ObterRegistro<Diaria>(atualizarProcesso);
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
            lblTitulo.Text = "Listagem de Processo";
            StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
        }

        private void CarregarTelaInserirEditarDiaria(Diaria diaria)
        {
            //LimparMensagemDeErro();
            btnInserirNovoProcesso.Visible = false;
            switch (StatusAtualDaTela)
            {
                case StatusTela.TL_INSERCAO:
                    lblTitulo.Text = "Cadastro do Processo";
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
                    lblTitulo.Text = "Edição do Processo";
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
            gvDetails.SelectedIndex = -1;//LinhaSelecionada =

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
                                novaTransacao.IdDiaria = ServidorSolicitacao.IdDiaria;
                                novaTransacao.Processo = ServidorSolicitacao.Processo.ToString();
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
                    var item = ServidorDiaria.BuscaServidorDiaria(codigoServidorDiaria);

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

                    if (autorizacao.Servidor != null)
                    {
                        if (fValidaCpfs(autorizacao.Servidor.CPF) == 1)
                        {
                            e.Row.Cells[2].Text = autorizacao.Servidor.CPF + ' ' + autorizacao.Servidor.Nome;
                        }
                        else
                        {
                            e.Row.BackColor = System.Drawing.Color.Bisque;
                            e.Row.Cells[2].Text = autorizacao.Servidor.CPF + ' ' + autorizacao.Servidor.Nome;
                        }
                        e.Row.Cells[3].Text = autorizacao.TipoPrestouConta.Descricao;
                        e.Row.Cells[4].Text = String.Format("{0:dd/MM/yyyy}", autorizacao.DataViagem);
                        e.Row.Cells[5].Text = String.Format("{0:dd/MM/yyyy}", autorizacao.DataRetorno);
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
            btnSalvarDiaria.Visible = true;
            gvDetails.SelectedIndex = -1;
            gvDetails.PageIndex = 0;
            listaDiariaGlobal = null;
            LimparMensagemDeErro();
            try
            {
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

        #region Solicitação de Servidor com Pendência

        void EnviarEmail(string Processo, string Servidor, string EmailDestinatario, string NomeDestinatario, string DescPendencia)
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
            "<b>Pendência: {2}</b>."
            + "<br/><br/>" +
            "Solicitamos que a pendência acima seja regularizada para que seja liberada nova diária conforme consta no art. 4° e art. 6° §3° da Portaria 101-R de 13/11/2011."
            + "<br/><br/>" +
            "Qualquer duvida entre em contato no e-mail financeiro@sedu.es.gov.br"
            + "<br/><br/>" +
            "Atenciosamente,"
            + "<br/><br/><br/>" +
            "GEOFI/SEDU"
            + "<br/><br/>" +
            "<b>Este email foi enviado automaticamente, não é necessário responder.</b>", novoEmail.Servidor, novoEmail.Processo, DescPendencia);

            // Mandar Email para o Servidor, Solicitante e Usuário
            Util.EnviarEmail(novoEmail, null, null); // Solicitação RedMine #389
        }

        protected void BoxConfirmarServidor_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                InserirDiariaEmProcesso(int.Parse(lblIdServidor.Text)); // Insere a diária no processo apos aceite na msg de Pendência

                //Busca novamente a lista de diárias pendentes do servidor, para evitar o envio de email errado por causa da utilização do sistema em mais de uma aba no browser 
                GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                listaDiariaGlobal = ServidorDiaria.BuscaPorServidorEmAbertoMaisQ15Dias(int.Parse(lblIdServidor.Text)); // Busca dados do Servidor com Pendência (Alterado para 15 Dias conforme RedMine #477)

                //Usuário logado no sistema.
                GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();
                var Usuario = GestorDeUsuario.BuscaUsuarioPorNome(Session["login"].ToString());

                string DescPendencia; //Descrição da Pendência

                if (listaDiariaGlobal[0].Status == 4)
                    DescPendencia = "REPROVADO - " + listaDiariaGlobal[0].Observacao.ToUpper();
                else
                {
                    DescPendencia = "AUSÊNCIA DE PRESTAÇÃO DE CONTAS";

                    PendenciaDiaria Pendencia = new PendenciaDiaria();
                    GestorDeDiariaPendente GestorDePendencia = new GestorDeDiariaPendente();
                    Pendencia = GestorDePendencia.BuscaPorPendenciaPrestacaoContaSemResposta(int.Parse(listaDiariaGlobal[0].IdServidorDiaria.ToString()));

                    //Senão existir pendencia em alguma diária para este servidor, será lançada nova pendência de "AUSÊNCIA DE PRESTAÇÃO DE CONTAS"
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
                if (string.IsNullOrEmpty(listaDiariaGlobal[0].Servidor.Email)) // Verifica se o email no cadastro do Servidor esta null
                    MostrarMensagemDeAlerta("Servidor Participante cadastrado com sucesso, mas Não foi possivel enviar email pro Servidor, pois o cadastro do Servidor está incompleto.");
                else
                    //Email para Servidor
                    EnviarEmail(listaDiariaGlobal[0].Diaria.Processo, listaDiariaGlobal[0].Servidor.Nome, listaDiariaGlobal[0].Servidor.Email.ToLower(), listaDiariaGlobal[0].Servidor.Nome, DescPendencia.ToUpper());

                //Email para Usuario
                EnviarEmail(listaDiariaGlobal[0].Diaria.Processo, listaDiariaGlobal[0].Servidor.Nome, Usuario.Email.ToLower(), Usuario.Nome.ToString(), DescPendencia.ToUpper());
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        void LimparCamposEditarInserirParticipante(bool value)
        {
            if (value)
            {
                ddlServidorParticipante.Items.Clear();
                ddlServidorParticipante.Items.Add(new ListItem("SELECIONE UM SERVIDOR", "0"));
                ddlServidorParticipante.SelectedIndex = -1;

                ddlPrestouContaParticipante.Items.Clear();
                ddlPrestouContaParticipante.Items.Add(new ListItem("SELECIONE UM TIPO DE PRESTAÇÃO DE CONTAS", "0"));
                ddlPrestouContaParticipante.SelectedIndex = -1;
            }
            else
            {
                ddlServidorParticipante.SelectedIndex = -1;
                ddlPrestouContaParticipante.SelectedIndex = -1;
            }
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
            if (!((fValidaCpfs(ddlServidorParticipante.SelectedItem.ToString()) == 1) | (ddlServidorParticipante.SelectedIndex == 0)))
                throw new ArgumentException("Favor alterar o CPF do funcionário, pois o mesmo está errado.");
            if (ddlServidorParticipante.SelectedItem.Text == "SELECIONE UM SERVIDOR")
                throw new ArgumentException("Favor selecionar um Servidor Participante");
            if (ddlPrestouContaParticipante.SelectedItem.Text == "SELECIONE UM TIPO DE PRESTAÇÃO DE CONTAS")
                throw new ArgumentException("Favor selecionar um Tipo de Prestação de Contas");
            if ((txtDataViagemServidor.Text == "") || (txtDataViagemServidor.Text == "__/__/____"))
                throw new ArgumentException("Favor informar a Data da Viagem.");
            if ((txtDataRetornoServidor.Text == "") || (txtDataRetornoServidor.Text == "__/__/____"))
                throw new ArgumentException("Favor informar a Data de Retorno.");
            DateTime resultado = DateTime.MinValue;
            if ((!DateTime.TryParse(txtDataViagemServidor.Text, out resultado)) || (!DateTime.TryParse(txtDataRetornoServidor.Text, out resultado)))
                throw new ArgumentException("Data inválida.");    
            if (txtDataViagemServidor.Text != "" && txtDataViagemServidor.Text != "__/__/____" && txtDataRetornoServidor.Text != "" && txtDataRetornoServidor.Text != "__/__/____")
            {
                if (DateTime.Parse(txtDataRetornoServidor.Text) < DateTime.Parse(txtDataViagemServidor.Text))
                    throw new ArgumentException("A Data de Retorno não deve ser anterior a Data da Viagem.");
            }

            /* --------------------- Validação do Decreto Nº 3328-R, DE 17 DE JUNHO DE 2013 ---------------------
                          Art. 10. A concessão de diárias por servidor não extrapolará o período máximo
                          de 15 dias consecutivos e fica limitada ao máximo de 15 diárias(dias) por mês.          */

            DateTime DataSaida = DateTime.Parse(txtDataViagemServidor.Text);
            DateTime DataChegada = DateTime.Parse(txtDataRetornoServidor.Text);
            TimeSpan Periodo;
            Periodo = DataChegada.Subtract(DataSaida);

            if (Periodo.Days + 1 > 15)
                throw new ArgumentException("O Período da Viagem informado é superior a 15 dias consecutivos.");

            int idsolicitacao = 0;

            GestorDeDiaria diaria = new GestorDeDiaria();

            CultureInfo culture = new CultureInfo("pt-BR");
            DateTimeFormatInfo dtfi = culture.DateTimeFormat;
            string mes = culture.TextInfo.ToTitleCase(dtfi.GetMonthName(DataSaida.Month));

            int qtdDiaria = diaria.BuscaQtdDiariaMesServidor(int.Parse(ddlServidorParticipante.SelectedValue), DataSaida.Month, DataSaida.Year, int.Parse(lblServidorDiaria.Text), idsolicitacao);
            if (qtdDiaria + int.Parse(Periodo.Days.ToString()) > 15)
                throw new ArgumentException("O Servidor já possui o número máximo de 15 Diárias/Solicitações no Mês de " + mes + " para o Período da Viagem.");

            if (DataSaida.Month != DataChegada.Month)
            {
                qtdDiaria = diaria.BuscaQtdDiariaMesServidor(int.Parse(ddlServidorParticipante.SelectedValue), DataChegada.Month, DataChegada.Year, int.Parse(lblServidorDiaria.Text), idsolicitacao);
                if (qtdDiaria + int.Parse(Periodo.Days.ToString()) > 15)
                    throw new ArgumentException("O Servidor já possui o número máximo de 15 Diárias/Solicitações no Mês de" + mes + " para o Período da Viagem.");
            }

            int qtd = 16 - Periodo.Days + 1;
            int i = 0;

            // Verifica a Data de Saida
            while (++i <= qtd)
            {
                if (diaria.BuscaDiariaPorDataViagem(int.Parse(ddlServidorParticipante.SelectedValue), DataSaida.AddDays(-i), idsolicitacao))
                {
                    i = 0;
                    break;
                }
            }
            if (i > 0)
                throw new ArgumentException("O Período da Viagem informado é superior a 15 Diárias/Solicitações consecutivas.");

            i = 0;
            // Verifica a Data de Chegada
            while (++i <= qtd)
            {
                if (diaria.BuscaDiariaPorDataChegada(int.Parse(ddlServidorParticipante.SelectedValue), DataChegada.AddDays(i), idsolicitacao))
                {
                    i = 0;
                    break;
                }
            }

            if (i > 0)
                throw new ArgumentException("O Período da Viagem informado é superior a 15 Diárias/Solicitações consecutivas.");
        }

        bool ValidarJaPrestouConta15d(int codigoServidor) //(Alterado para 15 Dias conforme RedMine #477)
        {
            try
            {
                GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                listaDiariaGlobal = ServidorDiaria.BuscaPorServidorEmAbertoMaisQ15Dias(codigoServidor);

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

        void InserirDiariaEmProcesso(int codigoServidor)
        {
            try
            {
                int codigoDiaria = int.Parse(lblIdDiaria.Text);
                DateTime dataViagem = DateTime.Parse(txtDataViagemServidor.Text);
                DateTime dataRetorno = DateTime.Parse(txtDataRetornoServidor.Text);
                int prestouConta = int.Parse(ddlPrestouContaParticipante.SelectedValue);

                ServidorDiaria serv_diaria = null;
                GestorDeDiaria ServidorDiaria = new GestorDeDiaria();

                if (StatusAtualDaTela == StatusTela.TL_INSERCAO3)
                {
                    //Inserção
                    serv_diaria = new ServidorDiaria();
                    serv_diaria.IdDiaria = codigoDiaria;
                    serv_diaria.IdTipoBaixa = 2;//não
                    serv_diaria.Status = (prestouConta != 4) && (prestouConta != 16) ? (int)Status.EmAnalise : (int)Status.Cancelada; // Status Cancelado = 5 e 16 (Não é a melhor maneira de se implementar verificando um código (5 e 16) que pode ser editado, mas não foi pensado nisso no inicio do projeto.
                                                                                                                                                                                               // Por isso foi desabilitar a tela de cadastro de Tipo de Prestação de Contas, para impedir alterações na tabela de TipoPrestacaoConta). RedMine #396
                    serv_diaria.DataCriacao = DateTime.Now;     // Data de Criação
                }
                else
                {
                    //Edição
                    serv_diaria = ServidorDiaria.BuscaServidorDiaria(int.Parse(lblServidorDiaria.Text));
                }

                // Se esses tipos de Prestação de Contas forem alterados apagam-se os registros de Prestação de Conta
                if (serv_diaria.Status != 1 && (serv_diaria.IdTipoPrestouConta.Equals(1) || serv_diaria.IdTipoPrestouConta.Equals(5)))
                {
                    throw new ArgumentException("A alteração Não pode ser realizada, pois o Servidor Participante já Prestou Conta para esta Diária");
                }
                serv_diaria.Status = (prestouConta != 4) && (prestouConta != 16) ? (int)Status.EmAnalise : (int)Status.Cancelada; // Status Cancelado = 5 e 16 (Não é a melhor maneira de se implementar verificando um código (5 e 16) que pode ser editado, mas não foi pensado nisso no inicio do projeto.
                                                                                                                                                                                           // Por isso foi desabilitar a tela de cadastro de Tipo de Prestação de Contas, para impedir alterações na tabela de TipoPrestacaoConta). RedMine #396
                if (serv_diaria.Status == (int)Status.Cancelada) // Status Cancelado = 5
                    serv_diaria.IdTipoBaixa = 2; // Baixa Não
                serv_diaria.IdServidor = codigoServidor;
                serv_diaria.DataViagem = dataViagem;
                serv_diaria.DataRetorno = dataRetorno;
                serv_diaria.IdTipoPrestouConta = prestouConta;
                serv_diaria.DataAtualizacao = DateTime.Now;// Data de Atualização

                if (StatusAtualDaTela == StatusTela.TL_INSERCAO3)
                {
                    ServidorDiaria.Inserir(serv_diaria);
                    CarregarTelaEditarParticipante();
                    MostrarMensagemDeSucesso("Servidor Participante cadastrado com sucesso.");
                }
                else
                {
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
            }
        }

        protected void ddlServidorParticipante_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblParticipante.Text = ddlServidorParticipante.SelectedValue.ToString();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            StatusAtualDaTela = StatusTela.TL_INSERCAO2;
        }

        protected void btnSalvarDiaria_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                ValidarEdicaoParticipante();

                ServidorDiaria serv_diaria = null;
                GestorDeDiaria ServidorDiaria = new GestorDeDiaria();

                int codigoServidor = int.Parse(ddlServidorParticipante.SelectedValue);
                DateTime dataViagem = DateTime.Parse(txtDataViagemServidor.Text);
                DateTime dataRetorno = DateTime.Parse(txtDataRetornoServidor.Text);
                bool fazer_validacao;

                if (StatusAtualDaTela == StatusTela.TL_INSERCAO3)
                {
                    fazer_validacao = true;
                }
                else
                {
                    serv_diaria = ServidorDiaria.BuscaServidorDiaria(int.Parse(lblServidorDiaria.Text));
                    fazer_validacao = (serv_diaria.IdServidor != codigoServidor) || (serv_diaria.DataViagem != dataViagem) || (serv_diaria.DataRetorno != dataRetorno);
                    // O campo (fazer_validacao) recebe FALSE se o campos de Servidor e Datas não forem alterados, sendo assim o campo (fazer_validacao) será utilizado 
                    //  para não passar pela validação de conflito de datas.
                }

                if (fazer_validacao)
                    ValidarConflitoDataDiaria(codigoServidor, dataViagem, dataRetorno);

                lblIdServidor.Text = ddlServidorParticipante.SelectedValue;

                if (StatusAtualDaTela == StatusTela.TL_INSERCAO3)
                {
                    if (ValidarJaPrestouConta15d(int.Parse(lblIdServidor.Text)))   // Valida na Inserção de uma nova Diária se o Servidor tem prestação de conta para fazer há mais de 15 dias (Alterado para 15 Dias conforme RedMine #477)
                        InserirDiariaEmProcesso(int.Parse(lblIdServidor.Text));
                }
                else
                    InserirDiariaEmProcesso(int.Parse(lblIdServidor.Text));
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeAlerta(erro.Message);
                DestacaCPFInvalidoCadadastro();
            }
        }

        private void CarregarTelaEditarParticipante()
        {
            switch (StatusAtualDaTela)
            {
                case StatusTela.TL_INSERCAO3:
                    lblTitulo.Text = "Cadastro de Diária";
                    LimparCamposEditarInserirParticipante(true);
                    CarregarComboServidorEditarParticipante(0);
                    DestacaCPFInvalidoCadadastro();
                    CarregarComboPrContaEditarParticipante(0);
                    txtDataViagemServidor.Text = txtDataViagem.Text;
                    txtDataRetornoServidor.Text = txtDataRetorno.Text;
                    ddlServidorParticipante.SelectedIndex = 0;
                    ddlPrestouContaParticipante.SelectedIndex = 2;
                    break;

                case StatusTela.TL_EDICAO3:
                    lblTitulo.Text = "Edição de Diária";
                    LimparCamposEditarInserirParticipante(true);
                    int codigoServidorDiaria = int.Parse(lblServidorDiaria.Text);
                    GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                    ServidorDiaria LocalizaServidor = ServidorDiaria.BuscaServidorDiaria(codigoServidorDiaria);
                    CarregarComboServidorEditarParticipante(LocalizaServidor.IdServidor);
                    DestacaCPFInvalidoCadadastro();
                    CarregarComboPrContaEditarParticipante(LocalizaServidor.IdTipoPrestouConta);
                    txtDataViagemServidor.Text = (LocalizaServidor.DataViagem.ToString() ?? txtDataViagem.Text);
                    txtDataRetornoServidor.Text = (LocalizaServidor.DataRetorno.ToString() ?? txtDataRetorno.Text);
                    ddlServidorParticipante.Focus();
                    Util.FocusControlOnPageLoad(pnlCadastroDiaria.ClientID, this.Page);
                    break;
            }
            this.ddlServidorParticipante.Focus();
        }

        #endregion
    }
}