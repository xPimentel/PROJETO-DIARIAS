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
    /// Tela responsável por Cadastrar, Editar e Excluir um Tipo de Diária.
    /// </summary>
    public partial class CadastrarTipoDiaria : System.Web.UI.Page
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
                        //Pesquisa de Tipo de Diárias:
                        pnlPesquisa.Visible = true;
                        pnlListagem.Visible = false;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        //Lista de Tipo de Diárias:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = true;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeListagem();
                        break;
                    case StatusTela.TL_INSERCAO:
                    case StatusTela.TL_EDICAO:
                        //Cadastro e Edição de Tipo de Diária:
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

        private List<TipoDiaria> listaTipoDiariaGlobal
        {
            get
            {
                return (List<TipoDiaria>)Session["listaTipoDiariaGlobal"];
            }
            set
            {
                Session["listaTipoDiariaGlobal"] = value;
            }
        }

        //static List<TipoDiaria> listaTipoDiariaGlobal = new List<TipoDiaria>();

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

        #region Tela de Busca do Tipo de Diária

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
                //Limpa Grid de Tipo de Diárias
                grdTipoDiaria.SelectedIndex = -1;
                grdTipoDiaria.PageIndex = 0;
                lblTitulo.Text = "Listagem do Tipo de Diária";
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
            lblTitulo.Text = "Tipo de Diária";
        }

        #endregion

        #region Tela de Listagem do Tipo de Diária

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

            if (grdTipoDiaria.PageCount < num_fim)
                num_fim = grdTipoDiaria.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }

            //for (int i = 0; i < grdTipoDiaria.PageCount; i++)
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
            grdTipoDiaria.SelectedIndex = -1;//LinhaSelecionada =

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = grdTipoDiaria.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = grdTipoDiaria.PageIndex + 1;
                    atualizar = pagina < grdTipoDiaria.PageCount;
                    break;
            }

            if (atualizar)
                grdTipoDiaria.PageIndex = pagina;

            grdTipoDiaria.DataSource = listaTipoDiariaGlobal;
            grdTipoDiaria.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdTipoDiaria.PageIndex.ToString()));
        }

        #endregion

        #region Excluir

        protected void BoxConfirmarExclusao_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            GestorDeProcesso GestorDeProcesso = new GestorDeProcesso();

            try
            {
                List<Diaria> listaProcesso = new List<Diaria>();
                listaProcesso = GestorDeProcesso.BuscaPorTipoDiaria(int.Parse(lblIdTipoDiaria.Text));

                if (listaProcesso.Count > 0)
                    throw new ArgumentException("O Tipo de Diária Não pode ser Excluído, pois tem registro em um Processo de Diária");

                GestorDeTipoDiaria GestorDeTipoDiaria = new GestorDeTipoDiaria();
                TipoDiaria apagaTipoDiaria = GestorDeTipoDiaria.BuscaTipoDiaria(int.Parse(lblIdTipoDiaria.Text));

                if (apagaTipoDiaria != null)
                {
                    listaTipoDiariaGlobal.Remove(apagaTipoDiaria);
                    GestorDeTipoDiaria.Excluir(apagaTipoDiaria);
                    MostrarMensagemDeSucesso("O Tipo de Diária foi excluído com sucesso.");
                }
                else
                {
                    throw new ArgumentException("O Tipo de Diária Não pode ser Excluída");
                }
                lblIdTipoDiaria.Text = string.Empty;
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
            lblIdTipoDiaria.Text = string.Empty;
            txtNomeTipoDiaria.Text = string.Empty;
            btnInserir.Visible = true;
        }

        private void LimparPesquisa()
        {
            txtNomePesquisa.Text = string.Empty;

            grdTipoDiaria.SelectedIndex = -1;
            grdTipoDiaria.DataSource = null;
            grdTipoDiaria.DataBind();
            listaTipoDiariaGlobal = null;
        }

        private void ValidarPesquisa()
        {
            int codigoDiaria = grdTipoDiaria.SelectedIndex >= 0 ? int.Parse(grdTipoDiaria.DataKeys[grdTipoDiaria.SelectedIndex].Value.ToString()) : -1;

            if (codigoDiaria < 0)
                throw new ArgumentException("Selecione um Tipo de Diária.");
        }

        protected void grdTipoDiaria_SelectedIndexChanged(object sender, EventArgs e)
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

                GestorDeTipoDiaria GestorDeTipoDiaria = new GestorDeTipoDiaria();
                TipoDiaria atualizaTipoDiaria = new TipoDiaria();
                atualizaTipoDiaria = GestorDeTipoDiaria.BuscaTipoDiaria(int.Parse(grdTipoDiaria.DataKeys[grdTipoDiaria.SelectedIndex].Value.ToString()));
                lblIdTipoDiaria.Text = atualizaTipoDiaria.IdTipoDiaria.ToString();
                txtNomeTipoDiaria.Text = atualizaTipoDiaria.Descricao;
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
                lblIdTipoDiaria.Text = grdTipoDiaria.DataKeys[grdTipoDiaria.SelectedIndex].Value.ToString();

                //Abrir uma janela em popup solicitando confirmacao:
                BoxConfirmarExclusao.ExibirMensagem("Você tem certeza que deseja excluir este Tipo de Diária?");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaDeListagem()
        {
            List<TipoDiaria> listaTipoDiaria = new List<TipoDiaria>();
            GestorDeTipoDiaria GestorDeTipoDiaria = new GestorDeTipoDiaria();
            if (txtNomePesquisa.Text != "")
            {
                //Filtro por Descrição do Tipo de Diária
                listaTipoDiaria = GestorDeTipoDiaria.BuscaTipoDiaria(txtNomePesquisa.Text);
            }
            else
            {
                //Todos os Tipos de Diárias
                listaTipoDiaria = GestorDeTipoDiaria.BuscaTipoDiaria();
            }
            //Ativar os botões de edição e exclusão se houver registros.
            btnExcluir.Visible = listaTipoDiaria != null && listaTipoDiaria.Count > 0;
            btnEditar.Visible = listaTipoDiaria != null && listaTipoDiaria.Count > 0;

            listaTipoDiariaGlobal = null;
            listaTipoDiariaGlobal = listaTipoDiaria;
            grdTipoDiaria.DataSource = null;

            //Exibe a listagem
            grdTipoDiaria.DataSource = listaTipoDiaria;
            grdTipoDiaria.PageIndex = 0;
            grdTipoDiaria.SelectedIndex = -1;
            grdTipoDiaria.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdTipoDiaria.PageIndex.ToString()));
        }

        #endregion

        #region Tela para Cadastrar/Editar um Tipo de Diária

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
                    lblTitulo.Text = "Listagem de Tipo de Diária";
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
                if (string.IsNullOrEmpty(txtNomeTipoDiaria.Text))
                    throw new ArgumentException("Informe a Descrição do Tipo de Diária.");

                TipoDiaria novaTipoDiaria;
                GestorDeTipoDiaria GestorDeTipoDiaria = new GestorDeTipoDiaria();
                switch (StatusAtualDaTela)
                {
                    case StatusTela.TL_INSERCAO:
                        if (GestorDeTipoDiaria.BuscaTipoDiariaEsp(txtNomeTipoDiaria.Text.ToUpper()).Count != 0)
                            throw new ArgumentException("A Descrição do Tipo de Diária já existe.");

                        novaTipoDiaria = new TipoDiaria();
                        novaTipoDiaria.Descricao = txtNomeTipoDiaria.Text.ToString();
                        GestorDeTipoDiaria.Inserir(novaTipoDiaria);
                        txtNomePesquisa.Text = string.Empty; // Limpa campo do Filtro na busca
                        break;
                    case StatusTela.TL_EDICAO:
                        novaTipoDiaria = GestorDeTipoDiaria.BuscaTipoDiaria(int.Parse(lblIdTipoDiaria.Text));
                        novaTipoDiaria.Descricao = txtNomeTipoDiaria.Text.ToString();
                        GestorDeTipoDiaria.Atualizar(novaTipoDiaria);
                        break;
                }
                lblTitulo.Text = "Listagem do Tipo de Diária";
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
                    lblTitulo.Text = "Cadastro do Tipo de Diária";
                    break;
                case StatusTela.TL_EDICAO:
                    lblTitulo.Text = "Edição de Tipo de Diária";
                    break;
            }
            this.txtNomeTipoDiaria.Focus();
            btnInserir.Visible = false;
        }

        #endregion
    }
}