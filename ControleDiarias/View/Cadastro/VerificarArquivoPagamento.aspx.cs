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
using ControleDiarias.webServiceSEP;

namespace ControleDiarias.View.Cadastro
{

    /// <summary>
    /// Tela responsável por Cadastrar, Editar e Excluir um Usuário.
    /// </summary>
    public partial class VerificarArquivoPagamento : Page
    {

        private void LimparMensagemDeErro()
        {
            if (this._status_atual == StatusTela.ERRO)
                this._status_atual = this._status_anterior;
            if (this._status_atual == StatusTela.SUCESSO)
                return;
            Master.CleanMensagemHtml();
        }

        private void MostrarMensagemDeSucesso(string mensagem_sucesso)
        {
            this._status_anterior = this._status_atual;
            this._status_atual = StatusTela.SUCESSO;
            Master.ShowMensagemHtml(mensagem_sucesso);
        }

        private void MostrarMensagemDeErro(string mensagem_erro)
        {
            this._status_anterior = this._status_atual;
            this._status_atual = StatusTela.ERRO;
            Master.ShowMensagemHtml(mensagem_erro, TipoMensagem.msgErro);
        }

        private void MostrarMensagemDeAlerta(string mensagem_alerta)
        {
            this._status_anterior = this._status_atual;
            this._status_atual = StatusTela.ERRO;
            Master.ShowMensagemHtml(mensagem_alerta, TipoMensagem.msgAlerta);
        }

        public StatusTela StatusAtualDaTela
        {
            get => this._status_atual;
            set
            {
                switch (this._status_atual = value)
                {
                    case StatusTela.TL_BUSCA:
                        this.pnlPesquisa.Visible = true;
                        this.pnlListagem.Visible = false;
                        this.pnlCadastro.Visible = false;
                        this.CarregarTelaDeBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        this.pnlPesquisa.Visible = false;
                        this.pnlListagem.Visible = true;
                        this.pnlCadastro.Visible = false;
                        this.CarregarTelaDeListagem();
                        break;
                    case StatusTela.TL_EDICAO:
                    case StatusTela.TL_INSERCAO:
                        this.pnlPesquisa.Visible = false;
                        this.pnlListagem.Visible = false;
                        this.pnlCadastro.Visible = true;
                        this.CarregarTelaCadastrarEditar();
                        break;
                }
            }
        }

        private StatusTela _status_atual
        {
            get => this.ViewState[nameof(_status_atual)] != null ? (StatusTela)this.ViewState[nameof(_status_atual)] : StatusTela.TL_INDEFINIDA;
            set => this.ViewState[nameof(_status_atual)] = (object)value;
        }

        private StatusTela _status_anterior
        {
            get => this.ViewState[nameof(_status_anterior)] != null ? (StatusTela)this.ViewState[nameof(_status_anterior)] : StatusTela.TL_INDEFINIDA;
            set => this.ViewState[nameof(_status_anterior)] = (object)value;
        }

        private List<Pagamento> listaPagamentoGlobal
        {
            get => (List<Pagamento>)this.Session[nameof(listaPagamentoGlobal)];
            set => this.Session[nameof(listaPagamentoGlobal)] = (object)value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if ((string)this.Session["nomeUsuario"] == null)
            {
                this.Session["nomeUsuario"] = (object)"Usuário";
                this.Response.Redirect("~/Login.aspx");
            }
            if (!Master.LeuTodasNoticias)
                this.Response.Redirect("~/Default.aspx");
            if (this.IsPostBack)
                return;
            this.StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        private void CarregarComboTipoProblema()
        {
            this.ddlTipoProblema.Items.Clear();
            this.ddlTipoProblema.Items.Add(new ListItem("Em Duplicidade", "EM_DUPLICIDADE"));
            this.ddlTipoProblema.Items.Add(new ListItem("Sem Solicitação", "SEM_SOLICITACAO"));
            this.ddlTipoProblema.Items.Add(new ListItem("Arq.Pag. Processo SIGEFES", "PROCESSO_SIGEFES"));
            this.ddlTipoProblema.SelectedIndex = 0;
        }

        private void CarregarComboAno()
        {
            int year = DateTime.Now.Year;
            this.ddlAnoEmissao.Items.Clear();
            this.ddlAnoEmissao.Items.Add(new ListItem("Todos", "-1"));
            for (int index = 0; index < 3; ++index)
            {
                int num = year - index;
                this.ddlAnoEmissao.Items.Add(new ListItem(num.ToString(), num.ToString()));
            }
            this.ddlAnoEmissao.SelectedIndex = 0;
        }

        private void CarregarTelaDeBusca()
        {
            this.LimparMensagemDeErro();
            this.CarregarComboTipoProblema();
            this.CarregarComboAno();
        }

        protected void btnBuscar_Click(object sender, EventArgs e) => this.StatusAtualDaTela = StatusTela.TL_NAVEGACAO;

        private void CarregarBarraDePaginacao(int pg)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
            dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
            int num1 = 10;
            int num2 = pg / 10;
            if (pg > 9)
            {
                num2 *= 10;
                num1 = num2 + 10;
            }
            if (this.grdPagamento.PageCount < num1)
                num1 = this.grdPagamento.PageCount;
            for (; num2 < num1; ++num2)
                dataTable.Rows.Add((object)(num2 + 1).ToString(), (object)num2.ToString());
            this.rptPagerPagamento.DataSource = (object)dataTable;
            this.rptPagerPagamento.DataBind();
        }

        protected void rptPagerPagamento_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int result = -1;
            bool flag = false;
            this.LimparMensagemDeErro();
            this.grdPagamento.SelectedIndex = -1;
            switch (e.CommandName.ToLower())
            {
                case "prior":
                    result = this.grdPagamento.PageIndex - 1;
                    flag = result >= 0;
                    break;
                case "select":
                    flag = int.TryParse(e.CommandArgument.ToString(), out result);
                    break;
                case "next":
                    result = this.grdPagamento.PageIndex + 1;
                    flag = result < this.grdPagamento.PageCount;
                    break;
            }
            if (flag)
                this.grdPagamento.PageIndex = result;
            this.grdPagamento.DataSource = (object)this.listaPagamentoGlobal;
            this.grdPagamento.DataBind();
            this.CarregarBarraDePaginacao(int.Parse(this.grdPagamento.PageIndex.ToString()));
        }

        private void LimparCadastro()
        {
            this.lblIdPagamento.Text = string.Empty;
            this.txtIdSolicitacao.Text = string.Empty;
            this.txtProcesso.Text = string.Empty;
            this.txtCPF.Text = string.Empty;
            this.txtFavorecido.Text = string.Empty;
            this.txtEmpenho.Text = string.Empty;
            this.txtOB.Text = string.Empty;
            this.txtValor.Text = string.Empty;
            this.txtData.Text = string.Empty;
        }

        private void ValidarPesquisa()
        {
            if ((this.grdPagamento.SelectedIndex >= 0 ? int.Parse(this.grdPagamento.DataKeys[this.grdPagamento.SelectedIndex].Value.ToString()) : -1) < 0)
                throw new ArgumentException("Selecione um Registro.");
        }

        protected void grdPagamento_SelectedIndexChanged(object sender, EventArgs e) => this.LimparMensagemDeErro();

        protected void grdPagamento_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowIndex < 0)
                    return;
                Pagamento pagamento = this.listaPagamentoGlobal[e.Row.RowIndex + this.grdPagamento.PageIndex * 10];
            }
            catch (Exception ex)
            {
                this.MostrarMensagemDeErro(ex.Message);
            }
        }

        private void CarregaGrid()
        {
            try
            {
                if (this.listaPagamentoGlobal.Count<Pagamento>() > 0)
                {
                    this.grdPagamento.DataSource = (object)this.listaPagamentoGlobal;
                    this.grdPagamento.DataBind();
                }
                else
                {
                    this.grdPagamento.DataSource = (object)null;
                    this.grdPagamento.DataBind();
                }
            }
            catch (Exception ex)
            {
                this.MostrarMensagemDeErro(ex.Message);
            }
        }

        protected void btnEditar_Click(object sender, EventArgs e)
        {
            this.LimparMensagemDeErro();
            try
            {
                this.ValidarPesquisa();
                GestorDePagamento gestorDePagamento = new GestorDePagamento();
                this.lblIdPagamento.Text = this.grdPagamento.DataKeys[this.grdPagamento.SelectedIndex].Value.ToString();
                int IdPagamento = int.Parse(this.lblIdPagamento.Text);
                Pagamento pagamento = gestorDePagamento.BuscaPagamentoIdPagamento(IdPagamento);
                this.txtIdSolicitacao.Text = pagamento.IdSolicitacao.ToString();
                this.txtProcesso.Text = pagamento.Processo;
                this.txtCPF.Text = string.Format("{0:000\\.000\\.000\\-00}", (object)long.Parse(pagamento.CPF.ToString()));
                this.txtFavorecido.Text = pagamento.Favorecido;
                this.txtEmpenho.Text = pagamento.NumeroEmpenho;
                this.txtOB.Text = pagamento.NumeroOB;
                this.txtOBSNota.Text = pagamento.OBSNota;
                this.txtValor.Text = string.Format("{0:C}", (object)float.Parse(pagamento.Valor.ToString()));
                this.txtData.Text = pagamento.DataEmissao.Date.ToString();
                this._status_anterior = this.StatusAtualDaTela;
                this.StatusAtualDaTela = StatusTela.TL_EDICAO;
            }
            catch (Exception ex)
            {
                this.MostrarMensagemDeErro(ex.Message);
            }
        }

        protected void btnCorrigirNSigefes_Click(object sender, EventArgs e)
        {
            GestorDePagamento gestorDePagamento = new GestorDePagamento();
            int num = 0;
            foreach (Pagamento pagamento in this.listaPagamentoGlobal)
            {
                ProcessoHistorico processoHistorico = new ConsultarProcessoServiceSoapClient().ConsultarProcessoSimplesPorString(pagamento.Processo);
                if (!string.IsNullOrEmpty(processoHistorico.Situacao) && processoHistorico.Situacao.Contains("E-Docs"))
                {
                    Pagamento atualizaRegistro = gestorDePagamento.BuscaPagamentoIdPagamento(pagamento.IdPagamento);
                    if (atualizaRegistro != null)
                    {
                        atualizaRegistro.Processo = processoHistorico.NumeroEDocs;
                        gestorDePagamento.Atualizar(atualizaRegistro);
                        ++num;
                    }
                }
            }
            this.txtTotalRegNSigefes.Text += string.Format(" - {0:00} atualizados com Nº E-Docs", (object)num);
        }

        protected void btnRetPesquisa_Click(object sender, EventArgs e) => this.StatusAtualDaTela = StatusTela.TL_BUSCA;

        private void CarregarTelaDeListagem()
        {
            GestorDePagamento gestorDePagamento = new GestorDePagamento();
            this.btnEditar.Visible = false;
            this.grdPagamento.SelectedIndex = -1;
            this.grdPagamento.PageIndex = 0;
            List<Pagamento> pagamentoList = new List<Pagamento>();
            int ano_filtro = int.Parse(this.ddlAnoEmissao.SelectedValue);
            switch (this.ddlTipoProblema.SelectedValue.ToString())
            {
                case "EM_DUPLICIDADE":
                    pagamentoList = ano_filtro <= 0 ? gestorDePagamento.BuscaPagamentoIdSolicitacaoDuplicado(0) : gestorDePagamento.BuscaPagamentoIdSolicitacaoDuplicado(0).Where<Pagamento>((System.Func<Pagamento, bool>)(r => r.DataEmissao.Year == ano_filtro)).ToList<Pagamento>();
                    break;
                case "SEM_SOLICITACAO":
                    pagamentoList = ano_filtro <= 0 ? gestorDePagamento.BuscaPagamentoSemSolicitacao() : gestorDePagamento.BuscaPagamentoSemSolicitacao().Where<Pagamento>((System.Func<Pagamento, bool>)(r => r.DataEmissao.Year == ano_filtro)).ToList<Pagamento>();
                    break;
                case "PROCESSO_SIGEFES":
                    List<Pagamento> source = ano_filtro <= 0 ? gestorDePagamento.BuscaPagamentoProcessoSigefes() : gestorDePagamento.BuscaPagamentoProcessoSigefes().Where<Pagamento>((System.Func<Pagamento, bool>)(r => r.DataEmissao.Year == ano_filtro)).ToList<Pagamento>();
                    this.pnlListagem.Visible = false;
                    this.pnlCorrigirNSigest.Visible = true;
                    this.txtTotalRegNSigefes.Text = string.Format("Foram identificados {0:00} registros.", (object)source.Count<Pagamento>());
                    this.listaPagamentoGlobal = (List<Pagamento>)null;
                    this.listaPagamentoGlobal = source;
                    return;
            }
            this.btnEditar.Visible = pagamentoList != null && pagamentoList.Count > 0;
            this.listaPagamentoGlobal = (List<Pagamento>)null;
            this.listaPagamentoGlobal = pagamentoList;
            this.grdPagamento.DataSource = (object)null;
            this.grdPagamento.DataSource = (object)pagamentoList;
            this.grdPagamento.PageIndex = 0;
            this.grdPagamento.SelectedIndex = -1;
            this.grdPagamento.DataBind();
            this.CarregarBarraDePaginacao(int.Parse(this.grdPagamento.PageIndex.ToString()));
        }

        private void ValidaCampos()
        {
            if (string.IsNullOrEmpty(this.txtIdSolicitacao.Text))
                throw new ArgumentException("Informe o Código da Solicitação.");
            if (string.IsNullOrEmpty(this.txtOBSNota.Text))
                throw new ArgumentException("Informe a Observação da Nota.");
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            switch (this._status_anterior)
            {
                case StatusTela.TL_NAVEGACAO:
                case StatusTela.TL_EDICAO:
                    this.lblTitulo.Text = "Registros do Arquivo Pagamento com Código da Solicitação Duplicado";
                    this.StatusAtualDaTela = StatusTela.TL_BUSCA;
                    break;
            }
            this.LimparMensagemDeErro();
            this.LimparCadastro();
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            this.LimparMensagemDeErro();
            try
            {
                GestorDePagamento gestorDePagamento = new GestorDePagamento();
                this.ValidaCampos();
                if (this.ddlTipoProblema.SelectedValue.ToString() == "EM_DUPLICIDADE")
                {
                    if (this.StatusAtualDaTela == StatusTela.TL_EDICAO)
                    {
                        List<Pagamento> pagamentoList = gestorDePagamento.BuscaPagamentoIdSolicitacaoDuplicado(int.Parse(this.grdPagamento.DataKeys[this.grdPagamento.SelectedIndex].Value.ToString()));
                        pagamentoList[0].IdSolicitacao = int.Parse(this.txtIdSolicitacao.Text);
                        pagamentoList[0].OBSNota = this.txtOBSNota.Text;
                        pagamentoList[0].DataCriacao = DateTime.Now;
                        gestorDePagamento.Atualizar(pagamentoList[0]);
                    }
                    this.lblTitulo.Text = "Registros do Arquivo Pagamento Com Código da Solicitação Duplicado";
                }
                else
                {
                    if (this.StatusAtualDaTela == StatusTela.TL_EDICAO)
                    {
                        Pagamento atualizaRegistro = gestorDePagamento.BuscaPagamentoIdPagamento(int.Parse(this.grdPagamento.DataKeys[this.grdPagamento.SelectedIndex].Value.ToString()));
                        atualizaRegistro.IdSolicitacao = int.Parse(this.txtIdSolicitacao.Text);
                        atualizaRegistro.OBSNota = this.txtOBSNota.Text;
                        atualizaRegistro.DataCriacao = DateTime.Now;
                        gestorDePagamento.Atualizar(atualizaRegistro);
                    }
                    this.lblTitulo.Text = "Registros do Arquivo Pagamento Sem Código da Solicitação";
                }
                this.MostrarMensagemDeSucesso("O Registro de Pagamento foi salvo com sucesso.");
                this.LimparCadastro();
                this.StatusAtualDaTela = StatusTela.TL_BUSCA;
            }
            catch (Exception ex)
            {
                this.MostrarMensagemDeErro(ex.Message);
            }
        }

        private void CarregarTelaCadastrarEditar()
        {
            this.LimparMensagemDeErro();
            if (this.StatusAtualDaTela != StatusTela.TL_EDICAO)
                return;
            this.lblTitulo.Text = "Corrigir Registro";
            this.txtIdSolicitacao.Focus();
        }

        //public Site1 Master => (Site1)base.Master;

        //public Site1 Master => (Site1) base.Master;
    }
}