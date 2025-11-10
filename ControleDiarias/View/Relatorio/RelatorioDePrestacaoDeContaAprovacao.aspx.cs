using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using System.Data;
using System.Reflection;
using ControleDiarias.Dominio;
using ControleDiarias.Aplicacao;

namespace ControleDiarias.View.Relatorio
{
    public partial class RelatorioDePrestacaoDeContaAprovacao : System.Web.UI.Page
    {
        #region Estados

        private void LimparMensagemDeErro()
        {
            if (_status_atual == StatusTela.ERRO)
                _status_atual = _status_anterior;
            //if (_status_atual != StatusTela.SUCESSO)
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
            //_status_anterior = _status_atual;
            _status_atual = StatusTela.ERRO;
            Master.ShowMensagemHtml(mensagem_erro, TipoMensagem.msgErro);
        }

        private void MostrarMensagemDeAlerta(string mensagem_alerta)
        {
            _status_anterior = _status_atual;
            _status_atual = StatusTela.ERRO;
            Master.ShowMensagemHtml(mensagem_alerta, TipoMensagem.msgAlerta);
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

        private List<vw_Relatorio_Prestacao_Conta_Aprovacao> listaDemandasGlobal
        {
            get
            {
                return (List<vw_Relatorio_Prestacao_Conta_Aprovacao>)Session["listaDemandasGlobal"];
            }
            set
            {
                Session["listaDemandasGlobal"] = value;
            }
        }

        //static List<vw_Relatorio_Prestacao_Conta_Aprovacao> listaDemandasGlobal = new List<vw_Relatorio_Prestacao_Conta_Aprovacao>();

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
                //Não irá aparecer os filtro por Status e Tipo de Prestação de Contaos
                FiltroRelatorioPrestacaoContaAprovacao.VisibleTipoDiaria(false);
                FiltroRelatorioPrestacaoContaAprovacao.VisibleTipoPrestacao(false);

                FiltroRelatorioPrestacaoContaAprovacao.CarregarCombos();
                ReportViewer1.LocalReport.Dispose();
                ReportViewer1.LocalReport.Refresh();
                pnlRelatorio.Visible = false;
                listaDemandasGlobal = null;
            }
        }

        #endregion

        #region Tela do Relatório de Prestação de Conta

        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                FiltroRelatorioPrestacaoContaAprovacao.ValidarPesquisa();

                DateTime dt_viagem_inicial;
                DateTime dt_viagem_final;
                if (!string.IsNullOrEmpty(FiltroRelatorioPrestacaoContaAprovacao.DataInicial) && FiltroRelatorioPrestacaoContaAprovacao.DataInicial != "__/__/____")
                {
                    dt_viagem_inicial = DateTime.Parse(FiltroRelatorioPrestacaoContaAprovacao.DataInicial);
                }
                else
                {
                    dt_viagem_inicial = DateTime.MinValue;
                }
                if (!string.IsNullOrEmpty(FiltroRelatorioPrestacaoContaAprovacao.DataFinal) && FiltroRelatorioPrestacaoContaAprovacao.DataFinal != "__/__/____")
                {
                    dt_viagem_final = DateTime.Parse(FiltroRelatorioPrestacaoContaAprovacao.DataFinal);
                }
                else
                {
                    dt_viagem_final = DateTime.MinValue;
                }

                listaDemandasGlobal = GestorDeRelatorioPrestacaoContaAprovacao.BuscaRelatorioPrestacaoContaAprovacao(dt_viagem_inicial, dt_viagem_final, FiltroRelatorioPrestacaoContaAprovacao.Processo.ToString(),FiltroRelatorioPrestacaoContaAprovacao.IdGerencia, FiltroRelatorioPrestacaoContaAprovacao.IdServidor, FiltroRelatorioPrestacaoContaAprovacao.IdTpStatus);

                CarregarRelatorio();
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarRelatorio()
        {
            try
            {
                if (listaDemandasGlobal.Count > 0)
                {
                    pnlRelatorio.Visible = true;
                    ReportParameter[] parameters = new ReportParameter[2];
                    if (FiltroRelatorioPrestacaoContaAprovacao.DataInicial != "" && FiltroRelatorioPrestacaoContaAprovacao.DataInicial != "__/__/____")
                        parameters[0] = new ReportParameter("DataInicial", FiltroRelatorioPrestacaoContaAprovacao.DataInicial);
                    else
                    {
                        parameters[0] = new ReportParameter("DataInicial", DateTime.MinValue.ToShortDateString());
                    }
                    if (FiltroRelatorioPrestacaoContaAprovacao.DataFinal != "" && FiltroRelatorioPrestacaoContaAprovacao.DataFinal != "__/__/____")
                        parameters[1] = new ReportParameter("DataFinal", FiltroRelatorioPrestacaoContaAprovacao.DataFinal);
                    else
                    {
                        parameters[1] = new ReportParameter("DataFinal", DateTime.MaxValue.ToShortDateString());
                    }
                    this.ReportViewer1.LocalReport.SetParameters(parameters);
                    ReportDataSource dataSource = new ReportDataSource("ds_PrestacaoContaAprovacao", listaDemandasGlobal);
                    ReportViewer1.LocalReport.DataSources.Clear();
                    ReportViewer1.LocalReport.DataSources.Add(dataSource);
                    ReportViewer1.LocalReport.Refresh();
                }
                else
                {
                    pnlRelatorio.Visible = false;
                    throw new ArgumentException("Nenhum registro encontrado.");
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion
    }
}