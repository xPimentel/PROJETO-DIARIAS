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

namespace ControleDiarias.View.Solicitacao
{

    /// <summary>
    /// Tela responsável por Restaurar Solicitação de Diária Excluída.
    /// </summary>
    public partial class RestaurarSolicitacao : System.Web.UI.Page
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
                        //Pesquisa de Solicitação:
                        pnlPesquisa.Visible = true;
                        pnlListagem.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        //Lista de Solicitação:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = true;
                        CarregarTelaDeListagem();
                        break;
                    case StatusTela.TL_INSERCAO:
                        //Restaura Solicitação:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = false;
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

        private LogTransacao SolicitacaoExcluida
        {
            get
            {
                return (LogTransacao)Session["SolicitacaoExcluida"];
            }
            set
            {
                Session["SolicitacaoExcluida"] = value;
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
            }
        }

        #endregion

        #region Tela de Busca de Gerência

        private void ValidarPesquisa()
        {
            if (txtPesquisa.Text == "")
                throw new ArgumentException("Informe o Número da Solicitação de Diária Excluída.");
        }

        private void LimparPesquisa()
        {
            this.txtPesquisa.Text = string.Empty;
            this.txtUsuario.Text = string.Empty;
            this.txtData.Text = string.Empty;
            this.txtNum.Text = string.Empty;
            this.txtNomeServidor.Text = string.Empty;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                ValidarPesquisa();
                lblTitulo.Text = "Solicitação de Diária Excluída";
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
            LimparPesquisa();
            this.txtPesquisa.Focus();
            lblTitulo.Text = "Restaurar Solicitação";
        }

        #endregion

        #region Tela de Listagem de Solicitações

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimparPesquisa();
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        private void CarregarTelaDeListagem()
        {
            try
            {
                LogTransacao Solicitacao = new LogTransacao();
                GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                Solicitacao = GestorDeLogTransacao.BuscaSolicitacaoExcluida(int.Parse(txtPesquisa.Text));

                if (Solicitacao != null)
                {
                    GestorDeServidor GestorDeServidor = new GestorDeServidor();
                    GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();

                    this.txtUsuario.Text = GestorDeUsuario.BuscaUsuario(Solicitacao.IdUsuarioLogado).Nome;
                    this.txtData.Text = Solicitacao.DataTransacao.ToString();
                    this.txtNum.Text = Solicitacao.IdSolicitacao.ToString();
                    this.txtNomeServidor.Text = GestorDeServidor.BuscaServidor(int.Parse(Solicitacao.IdServidor.ToString())).Nome;

                    SolicitacaoExcluida = Solicitacao;
                }
                else
                {
                    StatusAtualDaTela = StatusTela.TL_BUSCA;
                    throw new ArgumentException("Não Existe Solicitação de Diária Excluída com esse Número.");
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        #region Tela de Insert de Solicitações

        protected void btnInserir_Click(object sender, EventArgs e)
        {
            try
            {
                GestorDeSolicitacao Solicitacao = new GestorDeSolicitacao();
                if (Solicitacao.RestaurarSolicitacao(SolicitacaoExcluida) > 0)
                {
                    GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                    var LogTransacao = GestorDeLogTransacao.BuscaPorId(SolicitacaoExcluida.IdTransacao);
                    GestorDeLogTransacao.Excluir(LogTransacao); // Exclui o registro da tabela de log
                    StatusAtualDaTela = StatusTela.TL_BUSCA;
                    MostrarMensagemDeSucesso("Solicitação de Diária restaurada com sucesso.");
                }
                else
                    throw new ArgumentException("Solicitação de Diária não pode ser restaurada.");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion
    }
}