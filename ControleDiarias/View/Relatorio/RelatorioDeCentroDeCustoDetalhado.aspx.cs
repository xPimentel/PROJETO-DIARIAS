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
    public partial class RelatorioDeCentroDeCustoDetalhado : System.Web.UI.Page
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

        private List<vw_Relatorio_CentroCusto_Detalhado> listaCentroCusto
        {
            get
            {
                return (List<vw_Relatorio_CentroCusto_Detalhado>)Session["listaCentroCusto"];
            }
            set
            {
                Session["listaCentroCusto"] = value;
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

                FiltroRelatorioCentroCustoDetalhado.CarregarCombos();
                ReportViewer1.LocalReport.Dispose();
                ReportViewer1.LocalReport.Refresh();
                pnlRelatorio.Visible = false;
                listaCentroCusto = null;
            }
        }

        #endregion

        #region Tela do Relatório

        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                FiltroRelatorioCentroCustoDetalhado.ValidarPesquisa();

                DateTime dt_viagem_inicial;
                DateTime dt_viagem_final;
                int id_centro_custo = -1;
                int ck_escola_viva = 1;

                if (!string.IsNullOrEmpty(FiltroRelatorioCentroCustoDetalhado.DataInicial) && FiltroRelatorioCentroCustoDetalhado.DataInicial != "__/__/____")
                {
                    dt_viagem_inicial = DateTime.Parse(FiltroRelatorioCentroCustoDetalhado.DataInicial);
                }
                else
                {
                    dt_viagem_inicial = DateTime.MinValue;
                }
                if (!string.IsNullOrEmpty(FiltroRelatorioCentroCustoDetalhado.DataFinal) && FiltroRelatorioCentroCustoDetalhado.DataFinal != "__/__/____")
                {
                    dt_viagem_final = DateTime.Parse(FiltroRelatorioCentroCustoDetalhado.DataFinal);
                }
                else
                {
                    dt_viagem_final = DateTime.MinValue;
                }
                if (!string.IsNullOrEmpty(FiltroRelatorioCentroCustoDetalhado.idCentroCusto))
                    id_centro_custo = int.Parse(FiltroRelatorioCentroCustoDetalhado.idCentroCusto);
                if (!string.IsNullOrEmpty(FiltroRelatorioCentroCustoDetalhado.ckEscolaViva))
                    ck_escola_viva = int.Parse(FiltroRelatorioCentroCustoDetalhado.ckEscolaViva);

                var id_servidor = FiltroRelatorioCentroCustoDetalhado.IdServidor;

                GestorDeRelatorioCentroCusto GestorDeRelatorioCentroCusto = new GestorDeRelatorioCentroCusto();

                listaCentroCusto = GestorDeRelatorioCentroCusto.BuscaRelatorioCentroCustoDetalhado(dt_viagem_inicial, dt_viagem_final, id_centro_custo, ck_escola_viva, id_servidor);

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
                if (listaCentroCusto.Count > 0)
                {
                    pnlRelatorio.Visible = true;
                    ReportParameter[] parameters = new ReportParameter[3];
                    if (FiltroRelatorioCentroCustoDetalhado.DataInicial != "" && FiltroRelatorioCentroCustoDetalhado.DataInicial != "__/__/____")
                        parameters[0] = new ReportParameter("DataInicial", FiltroRelatorioCentroCustoDetalhado.DataInicial);
                    else
                    {
                        parameters[0] = new ReportParameter("DataInicial", DateTime.MinValue.ToShortDateString());
                    }
                    if (FiltroRelatorioCentroCustoDetalhado.DataFinal != "" && FiltroRelatorioCentroCustoDetalhado.DataFinal != "__/__/____")
                        parameters[1] = new ReportParameter("DataFinal", FiltroRelatorioCentroCustoDetalhado.DataFinal);
                    else
                    {
                        parameters[1] = new ReportParameter("DataFinal", DateTime.MaxValue.ToShortDateString());
                    }
                    if (!string.IsNullOrEmpty(FiltroRelatorioCentroCustoDetalhado.idCentroCusto))
                        parameters[2] = new ReportParameter("idCentroCusto", FiltroRelatorioCentroCustoDetalhado.idCentroCusto);
                    else
                        parameters[2] = new ReportParameter("idCentroCusto", "");

                    this.ReportViewer1.LocalReport.SetParameters(parameters);
                    ReportDataSource dataSource = new ReportDataSource("dsCentroCusto", listaCentroCusto);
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