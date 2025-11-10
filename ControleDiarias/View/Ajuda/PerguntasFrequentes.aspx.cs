using ControleDiarias.Aplicacao;
using ControleDiarias.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ControleDiarias.View.Ajuda
{
    public partial class PerguntasFrequentes : System.Web.UI.Page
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
                        //Pesquisa FAQ:
                        pnlPesquisa.Visible = true;
                        pnlListagem.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        //Lista de Gerências:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = true;
                        CarregarTelaDeListagem();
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

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            //Verifica se a sessão expirou
            if ((string)Session["nomeUsuario"] == null)
            {
                Session["nomeUsuario"] = "Usuário";
                Response.Redirect("~/Login.aspx");
            }

            if (!IsPostBack)
            {
                StatusAtualDaTela = StatusTela.TL_BUSCA;
            }
        }

        #region Tela de Busca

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
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
            }
            catch (Exception erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void LimparPesquisa()
        {
            txtTextoPesquisa.Text = string.Empty;
            CarregarComboTipoFaq(ddlCategoria);
            ddlCategoria.Items.Insert(0, new ListItem("Todas", "0"));
            ddlCategoria.SelectedIndex = 0;
        }

        void CarregarComboTipoFaq(DropDownList ddlTipo)
        {
            ddlTipo.Items.Clear();

            var gestor = new GestorDeTipoFaq();

            foreach (var item in gestor.ListarTipoFaq().OrderBy(r => r.Descricao))
            {
                ddlTipo.Items.Add(new ListItem(item.Descricao, item.IdTipoFaq.ToString()));
            }
        }

        private void CarregarTelaDeBusca()
        {
            LimparMensagemDeErro();
            LimparPesquisa();
            txtTextoPesquisa.Focus();
        }

        #endregion

        #region Tela de Listagem

        private void MostrarFaqsDaCategoriaSelecionada(int categoria_id)
        {
            var gestor = new GestorDeTipoFaq();
            var categorias = gestor.ListarTipoFaq();

            parentRepeater.DataSource =
                (categoria_id > 0) ? categorias.Where(p => p.IdTipoFaq == categoria_id) : categorias;
            parentRepeater.DataBind();
        }

        protected List<Faq> ListaFAQFromCategoria(object categoria)
        {
            var gstFaq = new GestorDeFaq();
            int categoria_id = ((TipoFaq)categoria).IdTipoFaq;

            return gstFaq.BuscaFaqCategoria(categoria_id);
        }

        private void CarregarTelaDeListagem()
        {
            MostrarFaqsDaCategoriaSelecionada(Convert.ToInt32(ddlCategoria.SelectedValue));
        }

        #endregion

        protected void btnRetPesquisa_Click(object sender, EventArgs e)
        {
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }
    }
}