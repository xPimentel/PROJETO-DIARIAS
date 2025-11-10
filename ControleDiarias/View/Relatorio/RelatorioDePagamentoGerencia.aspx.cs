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
    public partial class RelatorioDePagamentoGerencia : System.Web.UI.Page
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

        private List<RelatorioPagamento> listaPagamentoGlobal
        {
            get
            {
                return (List<RelatorioPagamento>)Session["listaPagamentoGlobal"];
            }
            set
            {
                Session["listaPagamentoGlobal"] = value;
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
                //Usuário logado no sistema com permissão de Solicitação de Diária.
                GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();
                var Usuario = GestorDeUsuario.BuscaUsuarioPorNome(Session["login"].ToString());
                lblTipoAcesso.Text = Usuario.IdTipoAcesso.ToString(); // Id do TipoAcesso 
                lblDepartamento.Text = Usuario.Departamento.ToString(); // Departamento/Setor do Usuário

                //Verifica se o cadastro do usuário esta incompleto, faltando o Departamento (AD incompleto, corrigir cadastro no AD) 
                if (string.IsNullOrEmpty(lblDepartamento.Text))
                    throw new ArgumentException("O Cadastro do usuário esta incompleto (sem o Departamento). Favor solicitar a GEOFI alteração no cadastro do usuário na GTI/SEDU.");

                //Se usuario for do tipo de acesso administrador/pagamento irá aparecer o filtro por Gerência
                //if (int.Parse(lblTipoAcesso.Text) == 1 | int.Parse(lblTipoAcesso.Text) == 2)
                //    FiltroRelatorio.VisibleGerencia(true);
                //else
                //    FiltroRelatorio.VisibleGerencia(false);


                //Não irá aparecer os filtro por Status e Tipo de Prestação de Contaos
                FiltroRelatorio.VisibleProcesso(false);
                FiltroRelatorio.VisibleStatus(false);
                FiltroRelatorio.VisibleServidor(false);
                FiltroRelatorio.VisibleTipoPrestacao(false);
                FiltroRelatorio.TituloFiltroPeriodo("Período do Pagamento");

                FiltroRelatorio.CarregarCombos();
                ReportViewer1.LocalReport.Dispose();
                ReportViewer1.LocalReport.Refresh();
                pnlRelatorio.Visible = false;
                listaPagamentoGlobal = null;
            }
        }

        #endregion

        #region Tela do Relatório de Pagamento

        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                FiltroRelatorio.ValidarPesquisa();

                //Se usuario for do tipo de acesso administrador/pagamento irá aparecer o filtro por Gerência      
                //if (int.Parse(lblTipoAcesso.Text) == 1 | int.Parse(lblTipoAcesso.Text) == 2)
                    if (FiltroRelatorio.IdGerencia > 0)
                        lblDepartamento.Text = FiltroRelatorio.Gerencia;
                    else
                        lblDepartamento.Text = null; // Todas Gerências

                DateTime dt_inicial;
                DateTime dt_final;
                if (!string.IsNullOrEmpty(FiltroRelatorio.DataInicial) && FiltroRelatorio.DataInicial != "__/__/____")
                {
                    dt_inicial = DateTime.Parse(FiltroRelatorio.DataInicial);
                }
                else
                {
                    dt_inicial = DateTime.MinValue;
                }
                if (!string.IsNullOrEmpty(FiltroRelatorio.DataFinal) && FiltroRelatorio.DataFinal != "__/__/____")
                {
                    dt_final = DateTime.Parse(FiltroRelatorio.DataFinal);
                }
                else
                {
                    dt_final = DateTime.MinValue;
                }
                GestorDeRelatorioPagamento GestorDeRelatorioPagamento = new GestorDeRelatorioPagamento();

                listaPagamentoGlobal = GestorDeRelatorioPagamento.BuscaRelatorioPagamentoEstat(FiltroRelatorio.IdServidor, FiltroRelatorio.Processo, lblDepartamento.Text, FiltroRelatorio.IdTpDiaria, dt_inicial, dt_final);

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
                if (listaPagamentoGlobal.Count > 0)
                {
                    pnlRelatorio.Visible = true;
                    ReportParameter[] parameters = new ReportParameter[3];
                    if (FiltroRelatorio.DataInicial != "" && FiltroRelatorio.DataInicial != "__/__/____")
                        parameters[0] = new ReportParameter("DataInicial", FiltroRelatorio.DataInicial);
                    else
                    {
                        parameters[0] = new ReportParameter("DataInicial", DateTime.MinValue.ToShortDateString());
                    }
                    if (FiltroRelatorio.DataFinal != "" && FiltroRelatorio.DataFinal != "__/__/____")
                        parameters[1] = new ReportParameter("DataFinal", FiltroRelatorio.DataFinal);
                    else
                    {
                        parameters[1] = new ReportParameter("DataFinal", DateTime.MaxValue.ToShortDateString());
                    }
                    //Se usuario for do tipo de acesso administrador/pagamento fará o filtro por Gerência
                    //if (int.Parse(lblTipoAcesso.Text) == 1 | int.Parse(lblTipoAcesso.Text) == 2)
                    //{
                        if (FiltroRelatorio.IdGerencia > 0)
                            parameters[2] = new ReportParameter("Gerencia", FiltroRelatorio.Gerencia.ToString());
                        else
                        {
                            parameters[2] = new ReportParameter("Gerencia", "Todas");
                        }
                    //}
                    //else
                    //{
                    //    parameters[2] = new ReportParameter("Gerencia", lblDepartamento.Text);
                    //}

                    this.ReportViewer1.LocalReport.SetParameters(parameters);
                    ReportDataSource dataSource = new ReportDataSource("dsPagamento", listaPagamentoGlobal);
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