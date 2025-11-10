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

namespace ControleDiarias.View.Cadastro
{

    /// <summary>
    /// Tela responsável por Cadastrar, Editar e Excluir um Tipo de Baixa.
    /// </summary>
    public partial class CadastrarTipoBaixa : System.Web.UI.Page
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
                        //Pesquisa de Tipo de Baixas:
                        pnlPesquisa.Visible = true;
                        pnlListagem.Visible = false;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        //Lista de Tipo de Baixas:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = true;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeListagem();
                        break;
                    case StatusTela.TL_INSERCAO:
                    case StatusTela.TL_EDICAO:
                        //Cadastro e Edição de Tipo de Baixa:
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

        private List<TipoBaixa> listaTipoBaixaGlobal
        {
            get
            {
                return (List<TipoBaixa>)Session["listaTipoBaixaGlobal"];
            }
            set
            {
                Session["listaTipoBaixaGlobal"] = value;
            }
        }

        //static List<TipoBaixa> listaTipoBaixaGlobal = new List<TipoBaixa>();

        #endregion

        #region PageLoad

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                StatusAtualDaTela = StatusTela.TL_BUSCA;
            }

            ////Verifica se leu todas as noticias
            //if (!Master.LeuTodasNoticias)
            //{
            //    Response.Redirect("~/Default.aspx");
            //}

            if ((string)Session["nomeUsuario"] == null)
            {
                Session["nomeUsuario"] = "Usuário";
                Response.Redirect("~/Login.aspx");
            }
        }

        #endregion

        #region Tela de Busca de Tipo de Baixa

        protected void btnInserir_Click(object sender, EventArgs e)
        {
            _status_anterior = StatusAtualDaTela;
            StatusAtualDaTela = StatusTela.TL_INSERCAO;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                //Limpa Grid de Tipo de Baixas
                grdTipoBaixa.SelectedIndex = -1;
                grdTipoBaixa.PageIndex = 0;
                lblTitulo.Text = "Listagem de Tipo de Baixa";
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
            this.txtNomePesquisa.Focus();
            lblTitulo.Text = "Tipo de Baixa";
        }

        #endregion

        #region Tela de Listagem de Tipo de Baixa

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

            if (grdTipoBaixa.PageCount < num_fim)
                num_fim = grdTipoBaixa.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }

            //for (int i = 0; i < grdTipoBaixa.PageCount; i++)
            //{
            //    tab.Rows.Add(new object[] { (i + 1).ToString(), i.ToString() });
            //}

            rptPager.DataSource = tab;
            rptPager.DataBind();
        }

        protected void rptPager_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int pagina = -1;
            bool atualizar = false;

            LimparMensagemDeErro();
            grdTipoBaixa.SelectedIndex = -1;//LinhaSelecionada =

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = grdTipoBaixa.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = grdTipoBaixa.PageIndex + 1;
                    atualizar = pagina < grdTipoBaixa.PageCount;
                    break;
            }

            if (atualizar)
                grdTipoBaixa.PageIndex = pagina;
            grdTipoBaixa.DataSource = listaTipoBaixaGlobal;
            grdTipoBaixa.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdTipoBaixa.PageIndex.ToString()));
        }

        #endregion

        #region Excluir

        protected void BoxConfirmarExclusao_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            GestorDeDiaria GestorDeDiaria = new GestorDeDiaria();

            try
            {
                GestorDeTipoBaixa GestorDeTipoBaixa = new GestorDeTipoBaixa();
                TipoBaixa apagaTipoBaixa = GestorDeTipoBaixa.BuscaTipoBaixa(int.Parse(lblIdTipoBaixa.Text));

                if (GestorDeDiaria.BuscaBaixa(int.Parse(lblIdTipoBaixa.Text)) != null)
                    throw new ArgumentException("O Tipo de Baixa Não pode ser Excluído, pois tem registro em uma Diária.");

                if (apagaTipoBaixa != null)
                {
                    listaTipoBaixaGlobal.Remove(apagaTipoBaixa);
                    GestorDeTipoBaixa.Excluir(apagaTipoBaixa);
                    MostrarMensagemDeSucesso("Tipo de Baixa excluída com sucesso.");
                }
                else
                {
                    throw new ArgumentException("A Tipo de Baixa Não pode ser Excluída");
                }
                lblIdTipoBaixa.Text = string.Empty;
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
            lblIdTipoBaixa.Text = string.Empty;
            txtNomeTipoBaixa.Text = string.Empty;
            btnInserir.Visible = true;
        }

        private void LimparPesquisa()
        {
            txtNomePesquisa.Text = string.Empty;

            grdTipoBaixa.SelectedIndex = -1;
            grdTipoBaixa.DataSource = null;
            grdTipoBaixa.DataBind();
            listaTipoBaixaGlobal = null;
        }

        private void ValidarPesquisa()
        {
            int codigoDiaria = grdTipoBaixa.SelectedIndex >= 0 ? int.Parse(grdTipoBaixa.DataKeys[grdTipoBaixa.SelectedIndex].Value.ToString()) : -1;

            if (codigoDiaria < 0)
                throw new ArgumentException("Selecione um Tipo de Baixa.");
        }

        protected void grdTipoBaixa_SelectedIndexChanged(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
        }

        protected void btnRetPesquisa_Click(object sender, EventArgs e)
        {
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        protected void btnEditar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                ValidarPesquisa();
                GestorDeTipoBaixa GestorDeTipoBaixa = new GestorDeTipoBaixa();
                TipoBaixa atualizaTipoBaixa = new TipoBaixa();
                atualizaTipoBaixa = GestorDeTipoBaixa.BuscaTipoBaixa(int.Parse(grdTipoBaixa.DataKeys[grdTipoBaixa.SelectedIndex].Value.ToString()));
                lblIdTipoBaixa.Text = atualizaTipoBaixa.IdTipoBaixa.ToString();
                txtNomeTipoBaixa.Text = atualizaTipoBaixa.Descricao;
                _status_anterior = StatusAtualDaTela;
                StatusAtualDaTela = StatusTela.TL_EDICAO;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                ValidarPesquisa();
                lblIdTipoBaixa.Text = grdTipoBaixa.DataKeys[grdTipoBaixa.SelectedIndex].Value.ToString();

                //Abrir uma janela em popup solicitando confirmacao:
                BoxConfirmarExclusao.ExibirMensagem("Você tem certeza que deseja excluir este Tipo de Baixa?");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaDeListagem()
        {
            List<TipoBaixa> listaTipoBaixa = new List<TipoBaixa>();
            GestorDeTipoBaixa GestorDeTipoBaixa = new GestorDeTipoBaixa();

            if (txtNomePesquisa.Text != "")
            {
                //Filtro por Nome do Tipo de Baixa
                listaTipoBaixa = GestorDeTipoBaixa.BuscaTipoBaixa(txtNomePesquisa.Text);
            }
            else
            {
                //Todos os Tipo de Baixa
                listaTipoBaixa = GestorDeTipoBaixa.BuscaTipoBaixa();
            }
            //Ativar os botões de edição e exclusão se houver registros.
            btnExcluir.Visible = listaTipoBaixa != null && listaTipoBaixa.Count > 0;
            btnEditar.Visible = listaTipoBaixa != null && listaTipoBaixa.Count > 0;

            listaTipoBaixaGlobal = null;
            listaTipoBaixaGlobal = listaTipoBaixa;
            grdTipoBaixa.DataSource = null;

            //Exibe a listagem
            grdTipoBaixa.DataSource = listaTipoBaixa;
            grdTipoBaixa.PageIndex = 0;
            grdTipoBaixa.SelectedIndex = -1;
            grdTipoBaixa.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdTipoBaixa.PageIndex.ToString()));
        }

        #endregion

        #region Tela para Cadastrar/Editar um Tipo de Baixa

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
                    lblTitulo.Text = "Listagem do Tipo de Baixa";
                    StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
                    break;
            }
            LimparCadastro();
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                if (string.IsNullOrEmpty(txtNomeTipoBaixa.Text))
                    throw new ArgumentException("Informe o Nome do Tipo de Baixa.");

                TipoBaixa novaTipoBaixa;
                GestorDeTipoBaixa GestorDeTipoBaixa = new GestorDeTipoBaixa();
                switch (StatusAtualDaTela)
                {
                    case StatusTela.TL_INSERCAO:
                        if (GestorDeTipoBaixa.BuscaTipoBaixaEsp(txtNomeTipoBaixa.Text.ToUpper()).Count != 0)
                            throw new ArgumentException("A Descrição do Tipo de Baixa já existe.");

                        novaTipoBaixa = new TipoBaixa();
                        novaTipoBaixa.Descricao = txtNomeTipoBaixa.Text.ToString();
                        GestorDeTipoBaixa.Inserir(novaTipoBaixa);
                        break;
                    case StatusTela.TL_EDICAO:
                        novaTipoBaixa = GestorDeTipoBaixa.BuscaTipoBaixa(int.Parse(lblIdTipoBaixa.Text));
                        novaTipoBaixa.Descricao = txtNomeTipoBaixa.Text.ToString();
                        GestorDeTipoBaixa.Atualizar(novaTipoBaixa);
                        break;
                }
                lblTitulo.Text = "Listagem do Tipo de Baixa";
                MostrarMensagemDeSucesso("O seu registro foi salvo com sucesso.");
                LimparCadastro();
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaCadastrarEditar()
        {
            LimparMensagemDeErro();
            switch (StatusAtualDaTela)
            {
                case StatusTela.TL_INSERCAO:
                    lblTitulo.Text = "Cadastro do Tipo de Baixa";
                    break;
                case StatusTela.TL_EDICAO:
                    lblTitulo.Text = "Edição do Tipo de Baixa";
                    break;
            }
            this.txtNomeTipoBaixa.Focus();
            btnInserir.Visible = false;
        }

        #endregion
    }
}