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
    /// Tela responsável por Cadastrar, Editar e Excluir uma Gerência.
    /// </summary>
    public partial class CadastrarGerencia : System.Web.UI.Page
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
                        //Pesquisa de Gerências:
                        pnlPesquisa.Visible = true;
                        pnlListagem.Visible = false;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        //Lista de Gerências:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = true;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeListagem();
                        break;
                    case StatusTela.TL_INSERCAO:
                    case StatusTela.TL_EDICAO:
                        //Cadastro e Edição de Gerência:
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

        private List<Gerencia> listaGerenciaGlobal
        {
            get
            {
                return (List<Gerencia>)Session["listaGerenciaGlobal"];
            }
            set
            {
                Session["listaGerenciaGlobal"] = value;
            }
        }

        //static List<Gerencia> listaGerenciaGlobal = new List<Gerencia>();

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

        #region Tela de Busca de Gerência

        protected void btnInserir_Click(object sender, EventArgs e)
        {
            _status_anterior = StatusAtualDaTela;
            StatusAtualDaTela = StatusTela.TL_INSERCAO;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                //Limpa Grid de Gerências
                grdGerencia.SelectedIndex = -1;
                grdGerencia.PageIndex = 0;
                lblTitulo.Text = "Listagem de Gerências";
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
            lblTitulo.Text = "Gerência";
        }

        #endregion

        #region Tela de Listagem de Gerência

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

            if (grdGerencia.PageCount < num_fim)
                num_fim = grdGerencia.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }

            //for (int i = 0; i < grdGerencia.PageCount; i++)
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
            grdGerencia.SelectedIndex = -1;//LinhaSelecionada =

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = grdGerencia.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = grdGerencia.PageIndex + 1;
                    atualizar = pagina < grdGerencia.PageCount;
                    break;
            }

            if (atualizar)
                grdGerencia.PageIndex = pagina;

            grdGerencia.DataSource = listaGerenciaGlobal;
            grdGerencia.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdGerencia.PageIndex.ToString()));
        }

        #endregion

        #region Excluir

        protected void BoxConfirmarExclusao_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();

            try
            {
                List<Diaria> listaProcesso = new List<Diaria>();
                GestorDeProcesso GestorDeProcesso = new GestorDeProcesso();
                listaProcesso = GestorDeProcesso.BuscaPorGerencia(int.Parse(lblIdGerencia.Text));

                if (listaProcesso.Count > 0)
                    throw new ArgumentException("A Gerência Não pode ser Excluída, pois tem registro em um Processo de Diária");
                
                GestorDeGerencia GestorDeGerencia = new GestorDeGerencia();
                Gerencia apagaGerencia = GestorDeGerencia.BuscaGerencia(int.Parse(lblIdGerencia.Text));

                if (apagaGerencia != null)
                {
                    listaGerenciaGlobal.Remove(apagaGerencia);
                    GestorDeGerencia.Excluir(apagaGerencia);
                    MostrarMensagemDeSucesso("Gerência excluída com sucesso."); 
                }
                else
                {
                    throw new ArgumentException("A Gerência Não pode ser Excluída");
                }
                lblIdGerencia.Text = string.Empty;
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
            lblIdGerencia.Text = string.Empty;
            txtNomeGerencia.Text = string.Empty;
            btnInserir.Visible = true;
        }

        private void LimparPesquisa()
        {
            txtNomePesquisa.Text = string.Empty;

            grdGerencia.SelectedIndex = -1;
            grdGerencia.DataSource = null;
            grdGerencia.DataBind();
            listaGerenciaGlobal = null;
        }

        private void ValidarPesquisa()
        {
            int codigoDiaria = grdGerencia.SelectedIndex >= 0 ? int.Parse(grdGerencia.DataKeys[grdGerencia.SelectedIndex].Value.ToString()) : -1;

            if (codigoDiaria < 0)
                throw new ArgumentException("Selecione uma Gerência.");
        }

        protected void grdGerencia_SelectedIndexChanged(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
        }

        protected void btnRetPesquisa_Click(object sender, EventArgs e)
        {
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        protected void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                ValidarPesquisa();
                GestorDeGerencia GestorDeGerencia = new GestorDeGerencia();
                Gerencia atualizaGerencia = new Gerencia();
                atualizaGerencia = GestorDeGerencia.BuscaGerencia(int.Parse(grdGerencia.DataKeys[grdGerencia.SelectedIndex].Value.ToString()));
                lblIdGerencia.Text = atualizaGerencia.IdGerencia.ToString();
                txtNomeGerencia.Text = atualizaGerencia.Nome;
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
            try
            {
                LimparMensagemDeErro();
                ValidarPesquisa();
                lblIdGerencia.Text = grdGerencia.DataKeys[grdGerencia.SelectedIndex].Value.ToString();

                //Abrir uma janela em popup solicitando confirmacao:
                BoxConfirmarExclusao.ExibirMensagem("Você tem certeza que deseja excluir esta Gerência?");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaDeListagem()
        {
            List<Gerencia> listaGerencia = new List<Gerencia>();
            GestorDeGerencia GestorDeGerencia = new GestorDeGerencia();

            if (txtNomePesquisa.Text != "")
            {
                //Filtro por Nome da Gerência
                listaGerencia = GestorDeGerencia.BuscaGerencia(txtNomePesquisa.Text);
            }
            else
            {
                //Todas as Gerências
                listaGerencia = GestorDeGerencia.BuscaGerencia();
            }
            //Ativar os botões de edição e exclusão se houver registros.
            //btnExcluir.Visible = listaGerencia != null && listaGerencia.Count > 0;
            //btnEditar.Visible = listaGerencia != null && listaGerencia.Count > 0;

            //Foi desabilitado o acesso do botão Editar e Excluir
            btnExcluir.Visible = false;
            btnEditar.Visible = false;

            listaGerenciaGlobal = null;
            listaGerenciaGlobal = listaGerencia;
            grdGerencia.DataSource = null;

            //Exibe a listagem
            grdGerencia.DataSource = listaGerencia;
            grdGerencia.PageIndex = 0;
            grdGerencia.SelectedIndex = -1;
            grdGerencia.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdGerencia.PageIndex.ToString()));
        }

        #endregion

        #region Tela para Cadastrar/Editar uma Gerência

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
                    lblTitulo.Text = "Listagem de Gerências";
                    StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
                    break;
            }
            LimparCadastro();
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                GestorDeGerencia GestorDeGerencia = new GestorDeGerencia();

                if (string.IsNullOrEmpty(txtNomeGerencia.Text))
                    throw new ArgumentException("Informe o Nome da Gerência.");

                Gerencia novaGerencia;

                switch (StatusAtualDaTela)
                {
                    case StatusTela.TL_INSERCAO:
                        if (GestorDeGerencia.BuscaGerencia(txtNomeGerencia.Text.ToUpper()).Count != 0)
                            throw new ArgumentException("O Nome da Gerência já existe.");
                        novaGerencia = new Gerencia();
                        novaGerencia.Nome = txtNomeGerencia.Text.ToUpper();
                        GestorDeGerencia.Inserir(novaGerencia); 
                        txtNomePesquisa.Text = string.Empty; // Limpa campo do Filtro na busca
                        break; 
                    case StatusTela.TL_EDICAO:
                        novaGerencia = GestorDeGerencia.BuscaGerencia(int.Parse(lblIdGerencia.Text));
                        novaGerencia.Nome = txtNomeGerencia.Text.ToUpper();
                        GestorDeGerencia.Atualizar(novaGerencia);
                        break;
                }
                lblTitulo.Text = "Listagem de Gerências";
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
                    lblTitulo.Text = "Cadastro de Gerência";
                    break;
                case StatusTela.TL_EDICAO:
                    lblTitulo.Text = "Edição de Gerência";
                    break;
            }
            this.txtNomeGerencia.Focus();
            btnInserir.Visible = false;
        }

        #endregion
    }
}