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
    /// Tela responsável por Cadastrar, Editar e Excluir um Tipo de Pendência.
    /// </summary>
    public partial class CadastrarTipoPendencia : System.Web.UI.Page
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
                        //Pesquisa de Tipo de Pendência:
                        pnlPesquisa.Visible = true;
                        pnlListagem.Visible = false;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        //Lista de Tipo de Pendência:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = true;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeListagem();
                        break;
                    case StatusTela.TL_INSERCAO:
                    case StatusTela.TL_EDICAO:
                        //Cadastro e Edição de Tipo de Pendência:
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

        private List<TipoPendencia> listaTipoPendenciaGlobal
        {
            get
            {
                return (List<TipoPendencia>)Session["listaTipoPendenciaGlobal"];
            }
            set
            {
                Session["listaTipoPendenciaGlobal"] = value;
            }
        }

        //static List<TipoPendencia> listaTipoPendenciaGlobal = new List<TipoPendencia>();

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

        #region Tela de Busca do Tipo de Pendência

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
                //Limpa Grid de Tipo de Pendência
                grdTipoPendencia.SelectedIndex = -1;
                grdTipoPendencia.PageIndex = 0;
                lblTitulo.Text = "Listagem do Tipo de Pendência";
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
            lblTitulo.Text = "Tipo de Pendência";
        }

        #endregion

        #region Tela de Listagem do Tipo de Pendência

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

            if (grdTipoPendencia.PageCount < num_fim)
                num_fim = grdTipoPendencia.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }

            //for (int i = 0; i < grdTipoPendencia.PageCount; i++)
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
            grdTipoPendencia.SelectedIndex = -1;//LinhaSelecionada =

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = grdTipoPendencia.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = grdTipoPendencia.PageIndex + 1;
                    atualizar = pagina < grdTipoPendencia.PageCount;
                    break;
            }

            if (atualizar)
                grdTipoPendencia.PageIndex = pagina;

            grdTipoPendencia.DataSource = listaTipoPendenciaGlobal;
            grdTipoPendencia.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdTipoPendencia.PageIndex.ToString()));
        }

        #endregion

        #region Excluir

        protected void BoxConfirmarExclusao_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            GestorDeDiariaPendente GestorDeDiariaPendente = new GestorDeDiariaPendente();

            try
            {
                List<PendenciaDiaria> listaProcesso = new List<PendenciaDiaria>();
                listaProcesso = GestorDeDiariaPendente.BuscaPorTipoPendencia(int.Parse(lblIdTipoPendencia.Text));

                if (listaProcesso.Count > 0)
                    throw new ArgumentException("O Tipo de Pendência Não pode ser Excluído, pois tem registro em uma Prestação de Contas");

                GestorDeTipoPendencia GestorDeTipoPendencia = new GestorDeTipoPendencia();
                TipoPendencia apagaTipoPendencia = GestorDeTipoPendencia.BuscaTipoPendencia(int.Parse(lblIdTipoPendencia.Text));

                if (apagaTipoPendencia != null)
                {
                    listaTipoPendenciaGlobal.Remove(apagaTipoPendencia);
                    GestorDeTipoPendencia.Excluir(apagaTipoPendencia);
                    MostrarMensagemDeSucesso("O Tipo de Pendência foi excluído com sucesso.");
                }
                else
                {
                    throw new ArgumentException("O Tipo de Pendência Não pode ser Excluído");
                }
                lblIdTipoPendencia.Text = string.Empty;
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
            lblIdTipoPendencia.Text = string.Empty;
            txtNomePesquisa.Text = string.Empty;
            btnInserir.Visible = true;
        }

        private void LimparPesquisa()
        {
            txtNomePesquisa.Text = string.Empty;

            grdTipoPendencia.SelectedIndex = -1;
            grdTipoPendencia.DataSource = null;
            grdTipoPendencia.DataBind();
            listaTipoPendenciaGlobal = null;
        }

        private void ValidarPesquisa()
        {
            int codigoPendencia = grdTipoPendencia.SelectedIndex >= 0 ? int.Parse(grdTipoPendencia.DataKeys[grdTipoPendencia.SelectedIndex].Value.ToString()) : -1;

            if (codigoPendencia < 0)
                throw new ArgumentException("Selecione um Tipo de Pendência.");
        }

        protected void grdTipoPendencia_SelectedIndexChanged(object sender, EventArgs e)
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

                GestorDeTipoPendencia GestorDeTipoPendencia = new GestorDeTipoPendencia();
                TipoPendencia atualizaTipoPendencia = new TipoPendencia();
                atualizaTipoPendencia = GestorDeTipoPendencia.BuscaTipoPendencia(int.Parse(grdTipoPendencia.DataKeys[grdTipoPendencia.SelectedIndex].Value.ToString()));
                lblIdTipoPendencia.Text = atualizaTipoPendencia.IdTipoPendencia.ToString();
                txtDescricaoTipoPendencia.Text = atualizaTipoPendencia.Descricao.ToUpper();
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
                lblIdTipoPendencia.Text = grdTipoPendencia.DataKeys[grdTipoPendencia.SelectedIndex].Value.ToString();

                //Abrir uma janela em popup solicitando confirmacao:
                BoxConfirmarExclusao.ExibirMensagem("Você tem certeza que deseja excluir este Tipo de Pendência?");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaDeListagem()
        {
            List<TipoPendencia> listaTipoPendencia = new List<TipoPendencia>();
            GestorDeTipoPendencia GestorDeTipoPendencia = new GestorDeTipoPendencia();
            if (txtNomePesquisa.Text != "")
            {
                //Filtro por Descrição do Tipo de Pendência
                listaTipoPendencia = GestorDeTipoPendencia.BuscaTipoPendencia(txtNomePesquisa.Text);
            }
            else
            {
                //Todos os Tipos de Pendências
                listaTipoPendencia = GestorDeTipoPendencia.BuscaTipoPendencia();
            }
            //Ativar os botões de edição e exclusão se houver registros.
            btnExcluir.Visible = listaTipoPendencia != null && listaTipoPendencia.Count > 0;
            btnEditar.Visible = listaTipoPendencia != null && listaTipoPendencia.Count > 0;

            listaTipoPendenciaGlobal = null;
            listaTipoPendenciaGlobal = listaTipoPendencia;
            grdTipoPendencia.DataSource = null;

            //Exibe a listagem
            grdTipoPendencia.DataSource = listaTipoPendencia;
            grdTipoPendencia.PageIndex = 0;
            grdTipoPendencia.SelectedIndex = -1;
            grdTipoPendencia.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdTipoPendencia.PageIndex.ToString()));
        }

        #endregion

        #region Tela para Cadastrar/Editar um Tipo de Pendência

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
                    lblTitulo.Text = "Listagem de Tipo de Pendência";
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
                if (string.IsNullOrEmpty(txtDescricaoTipoPendencia.Text))
                    throw new ArgumentException("Informe a Descrição do Tipo de Pendência.");

                TipoPendencia novaTipoPendencia;
                GestorDeTipoPendencia GestorDeTipoPendencia = new GestorDeTipoPendencia();
                switch (StatusAtualDaTela)
                {
                    case StatusTela.TL_INSERCAO:
                        if (GestorDeTipoPendencia.BuscaTipoPendencia(txtDescricaoTipoPendencia.Text.ToUpper()).Count != 0)
                            throw new ArgumentException("A Descrição do Tipo de Pendência já existe.");

                        novaTipoPendencia = new TipoPendencia();
                        novaTipoPendencia.Descricao = txtDescricaoTipoPendencia.Text.ToUpper();
                        GestorDeTipoPendencia.Inserir(novaTipoPendencia);
                        txtNomePesquisa.Text = string.Empty; // Limpa campo do Filtro na busca
                        break;
                    case StatusTela.TL_EDICAO:
                        novaTipoPendencia = GestorDeTipoPendencia.BuscaTipoPendencia(int.Parse(lblIdTipoPendencia.Text));
                        novaTipoPendencia.Descricao = txtDescricaoTipoPendencia.Text.ToUpper();
                        GestorDeTipoPendencia.Atualizar(novaTipoPendencia);
                        break;
                }
                lblTitulo.Text = "Listagem do Tipo de Pendência";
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
                    lblTitulo.Text = "Cadastro do Tipo de Pendência";
                    break;
                case StatusTela.TL_EDICAO:
                    lblTitulo.Text = "Edição de Tipo de Pendência";
                    break;
            }
            this.txtDescricaoTipoPendencia.Focus();
            btnInserir.Visible = false;
        }

        #endregion
    }
}