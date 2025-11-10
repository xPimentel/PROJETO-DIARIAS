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
    /// Tela responsável por Cadastrar, Editar e Excluir um Tipo de Prestação de Conta.
    /// </summary>
    public partial class CadastrarTipoPrestouConta : System.Web.UI.Page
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
                        //Pesquisa do Tipo de Prestação de Contas:
                        pnlPesquisa.Visible = true;
                        pnlListagem.Visible = false;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        //Lista do Tipo de Prestação de Contas:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = true;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeListagem();
                        break;
                    case StatusTela.TL_INSERCAO:
                    case StatusTela.TL_EDICAO:
                        //Cadastro e Edição do Tipo de Prestação de Conta:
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

        private List<TipoPrestouConta> listaTipoPrestouContaGlobal
        {
            get
            {
                return (List<TipoPrestouConta>)Session["listaTipoPrestouContaGlobal"];
            }
            set
            {
                Session["listaTipoPrestouContaGlobal"] = value;
            }
        }

        //static List<TipoPrestouConta> listaTipoPrestouContaGlobal = new List<TipoPrestouConta>();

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

        #region Tela de Busca de Tipo de Prestação de Conta

        private void LimparPesquisa()
        {
            txtNomePesquisa.Text = string.Empty;

            grdTipoPrestouConta.SelectedIndex = -1;
            grdTipoPrestouConta.DataSource = null;
            grdTipoPrestouConta.DataBind();
            listaTipoPrestouContaGlobal = null;
        }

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
                //Limpa Grid de Tipo de Prestação de Contas
                grdTipoPrestouConta.SelectedIndex = -1;
                grdTipoPrestouConta.PageIndex = 0;
                lblTitulo.Text = "Listagem do Tipo de Prestação de Conta";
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
            lblTitulo.Text = "Tipo de Prestação de Conta";
        }

        #endregion

        #region Tela de Listagem do Tipo de Prestação de Conta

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

            if (grdTipoPrestouConta.PageCount < num_fim)
                num_fim = grdTipoPrestouConta.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }

            //for (int i = 0; i < grdTipoPrestouConta.PageCount; i++)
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
            grdTipoPrestouConta.SelectedIndex = -1;//LinhaSelecionada =

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = grdTipoPrestouConta.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = grdTipoPrestouConta.PageIndex + 1;
                    atualizar = pagina < grdTipoPrestouConta.PageCount;
                    break;
            }

            if (atualizar)
                grdTipoPrestouConta.PageIndex = pagina;
            grdTipoPrestouConta.DataSource = listaTipoPrestouContaGlobal;
            grdTipoPrestouConta.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdTipoPrestouConta.PageIndex.ToString()));
        }

        #endregion

        #region Excluir

        protected void BoxConfirmarExclusao_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            GestorDeDiaria GestorDeDiaria = new GestorDeDiaria();

            try
            {
                GestorDeTipoPrestouConta GestorDeTipoPrestouConta = new GestorDeTipoPrestouConta();
                TipoPrestouConta apagaTipoPrestouConta = GestorDeTipoPrestouConta.BuscaTipoPrestouConta(int.Parse(lblIdTipoPrestouConta.Text));

                if (GestorDeDiaria.BuscaPrestacaoConta(int.Parse(lblIdTipoPrestouConta.Text)) != null)
                    throw new ArgumentException("O Tipo de Prestação de Conta Não pode ser Excluído, pois tem registro em uma Diária.");

                if (apagaTipoPrestouConta != null)
                {
                    listaTipoPrestouContaGlobal.Remove(apagaTipoPrestouConta);
                    GestorDeTipoPrestouConta.Excluir(apagaTipoPrestouConta);
                    MostrarMensagemDeSucesso("Tipo de Prestação de Conta excluída com sucesso.");
                }
                else
                {
                    throw new ArgumentException("O Tipo de Prestação de Conta Não pode ser Excluída");
                }
                lblIdTipoPrestouConta.Text = string.Empty;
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
            lblIdTipoPrestouConta.Text = string.Empty;
            txtNomeTipoPrestouConta.Text = string.Empty;
            btnInserir.Visible = true;
        }

        private void ValidarPesquisa()
        {
            int codigoDiaria = grdTipoPrestouConta.SelectedIndex >= 0 ? int.Parse(grdTipoPrestouConta.DataKeys[grdTipoPrestouConta.SelectedIndex].Value.ToString()) : -1;

            if (codigoDiaria < 0)
                throw new ArgumentException("Selecione um Tipo de Prestação de Conta.");
        }

        protected void grdTipoPrestouConta_SelectedIndexChanged(object sender, EventArgs e)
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
                GestorDeTipoPrestouConta GestorDeTipoPrestouConta = new GestorDeTipoPrestouConta();
                TipoPrestouConta atualizaTipoPrestouConta = new TipoPrestouConta();
                atualizaTipoPrestouConta = GestorDeTipoPrestouConta.BuscaTipoPrestouConta(int.Parse(grdTipoPrestouConta.DataKeys[grdTipoPrestouConta.SelectedIndex].Value.ToString()));
                lblIdTipoPrestouConta.Text = atualizaTipoPrestouConta.IdTipoPrestouConta.ToString();
                txtNomeTipoPrestouConta.Text = atualizaTipoPrestouConta.Descricao;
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
                lblIdTipoPrestouConta.Text = grdTipoPrestouConta.DataKeys[grdTipoPrestouConta.SelectedIndex].Value.ToString();

                //Abrir uma janela em popup solicitando confirmacao:
                BoxConfirmarExclusao.ExibirMensagem("Você tem certeza que deseja excluir este Tipo de Prestação?");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaDeListagem()
        {
            List<TipoPrestouConta> listaTipoPrestouConta = new List<TipoPrestouConta>();
            GestorDeTipoPrestouConta GestorDeTipoPrestouConta = new GestorDeTipoPrestouConta();
            if (txtNomePesquisa.Text != "")
            {
                //Filtro por Nome do Tipo de Prestação de Conta
                listaTipoPrestouConta = GestorDeTipoPrestouConta.BuscaTipoPrestouConta(txtNomePesquisa.Text);
            }
            else
            {
                //Todos os Tipo de Prestação de Conta
                listaTipoPrestouConta = GestorDeTipoPrestouConta.BuscaTipoPrestouConta();
            }
            //Ativar os botões de edição e exclusão se houver registros.
            btnExcluir.Visible = listaTipoPrestouConta != null && listaTipoPrestouConta.Count > 0;
            btnEditar.Visible = listaTipoPrestouConta != null && listaTipoPrestouConta.Count > 0;

            listaTipoPrestouContaGlobal = null;
            listaTipoPrestouContaGlobal = listaTipoPrestouConta;
            grdTipoPrestouConta.DataSource = null;

            //Exibe a listagem
            grdTipoPrestouConta.DataSource = listaTipoPrestouConta;
            grdTipoPrestouConta.PageIndex = 0;
            grdTipoPrestouConta.SelectedIndex = -1;
            grdTipoPrestouConta.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdTipoPrestouConta.PageIndex.ToString()));
        }

        #endregion

        #region Tela para Cadastrar/Editar um Tipo de Prestação de Conta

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
                    lblTitulo.Text = "Listagem do Tipo de Prestação de Conta";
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
                if (string.IsNullOrEmpty(txtNomeTipoPrestouConta.Text))
                    throw new ArgumentException("Informe o Nome do Tipo de Prestação de Conta.");

                TipoPrestouConta novaTipoPrestouConta;
                GestorDeTipoPrestouConta GestorDeTipoPrestouConta = new GestorDeTipoPrestouConta();
                switch (StatusAtualDaTela)
                {
                    case StatusTela.TL_INSERCAO:
                        if (GestorDeTipoPrestouConta.BuscaTipoPrestouContaEsp(txtNomeTipoPrestouConta.Text).Count != 0)
                            throw new ArgumentException("A Descrição do Tipo de Prestação de Conta já existe.");

                        novaTipoPrestouConta = new TipoPrestouConta();
                        novaTipoPrestouConta.Descricao = txtNomeTipoPrestouConta.Text.ToString();
                        GestorDeTipoPrestouConta.Inserir(novaTipoPrestouConta);
                        txtNomePesquisa.Text = string.Empty; // Limpa campo do Filtro na busca
                        break;
                    case StatusTela.TL_EDICAO:
                        novaTipoPrestouConta = GestorDeTipoPrestouConta.BuscaTipoPrestouConta(int.Parse(lblIdTipoPrestouConta.Text));
                        novaTipoPrestouConta.Descricao = txtNomeTipoPrestouConta.Text.ToString();
                        GestorDeTipoPrestouConta.Atualizar(novaTipoPrestouConta);
                        break;
                }
                lblTitulo.Text = "Listagem do Tipo de Prestação de Conta";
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
                    lblTitulo.Text = "Cadastro do Tipo de Prestação de Conta";
                    break;
                case StatusTela.TL_EDICAO:
                    lblTitulo.Text = "Edição do Tipo de Prestação de Conta";
                    break;
            }
            this.txtNomeTipoPrestouConta.Focus();
            btnInserir.Visible = false;
        }

        #endregion
    }
}