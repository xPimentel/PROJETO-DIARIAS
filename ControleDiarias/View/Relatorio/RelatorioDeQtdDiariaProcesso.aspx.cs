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
    public partial class RelatorioDeQtdDiariaProcesso : System.Web.UI.Page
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

        private List<vw_Relatorio_Prestacao_Conta> listaDemandasGlobal
        {
            get
            {
                return (List<vw_Relatorio_Prestacao_Conta>)Session["listaDemandasGlobal"];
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
                FiltroRelatorioQtdDiariaProcesso.VisibleTipoDiaria(false);
                FiltroRelatorioQtdDiariaProcesso.VisibleTipoPrestacao(false);
                FiltroRelatorioQtdDiariaProcesso.VisibleProcesso(false);
                FiltroRelatorioQtdDiariaProcesso.VisibleServidor(false);

                FiltroRelatorioQtdDiariaProcesso.CarregarCombos();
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
                FiltroRelatorioQtdDiariaProcesso.ValidarPesquisa();

                DateTime dt_viagem_inicial;
                DateTime dt_viagem_final;
                if (!string.IsNullOrEmpty(FiltroRelatorioQtdDiariaProcesso.DataInicial) && FiltroRelatorioQtdDiariaProcesso.DataInicial != "__/__/____")
                {
                    dt_viagem_inicial = DateTime.Parse(FiltroRelatorioQtdDiariaProcesso.DataInicial);
                }
                else
                {
                    dt_viagem_inicial = DateTime.MinValue;
                }
                if (!string.IsNullOrEmpty(FiltroRelatorioQtdDiariaProcesso.DataFinal) && FiltroRelatorioQtdDiariaProcesso.DataFinal != "__/__/____")
                {
                    dt_viagem_final = DateTime.Parse(FiltroRelatorioQtdDiariaProcesso.DataFinal);
                }
                else
                {
                    dt_viagem_final = DateTime.MinValue;
                }

                listaDemandasGlobal = GestorDeRelatorioPrestacaoConta.BuscaRelatorioQtdDiariaProcesso(dt_viagem_inicial, dt_viagem_final, FiltroRelatorioQtdDiariaProcesso.IdGerencia, FiltroRelatorioQtdDiariaProcesso.IdTpStatus);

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
                    ReportParameter[] parameters = new ReportParameter[3];
                    if (FiltroRelatorioQtdDiariaProcesso.DataInicial != "" && FiltroRelatorioQtdDiariaProcesso.DataInicial != "__/__/____")
                        parameters[0] = new ReportParameter("DataInicial", FiltroRelatorioQtdDiariaProcesso.DataInicial);
                    else
                    {
                        parameters[0] = new ReportParameter("DataInicial", DateTime.MinValue.ToShortDateString());
                    }
                    if (FiltroRelatorioQtdDiariaProcesso.DataFinal != "" && FiltroRelatorioQtdDiariaProcesso.DataFinal != "__/__/____")
                        parameters[1] = new ReportParameter("DataFinal", FiltroRelatorioQtdDiariaProcesso.DataFinal);
                    else
                    {
                        parameters[1] = new ReportParameter("DataFinal", DateTime.MaxValue.ToShortDateString());
                    }
                    if (FiltroRelatorioQtdDiariaProcesso.IdTpStatus > 0)
                        parameters[2] = new ReportParameter("Status", FiltroRelatorioQtdDiariaProcesso.Status.ToString());
                    else
                        parameters[2] = new ReportParameter("Status", "Todos");

                    this.ReportViewer1.LocalReport.SetParameters(parameters);
                    ReportDataSource dataSource = new ReportDataSource("ds_QtdDiariaProcesso", listaDemandasGlobal);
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