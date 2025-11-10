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
using ControleDiarias.View.Cadastro;
using System.Globalization;
using System.Text;

namespace ControleDiarias.View.Controle
{
    /// <summary>
    /// Tela responsável por Consultar um Processo no Sistema Eletrônico de Protocolo - SEP.
    /// </summary>
    public partial class ConsultaProcessoSepWeb : System.Web.UI.Page
    {
        #region Estados

        private void LimparMensagemDeErro()
        {
            Master.CleanMensagemHtml();
        }

        private void MostrarMensagemDeSucesso(string mensagem_sucesso)
        {
            Master.ShowMensagemHtml(mensagem_sucesso, TipoMensagem.msgOK);
        }

        private void MostrarMensagemDeErro(string mensagem_erro)
        {
            Master.ShowMensagemHtml(mensagem_erro, TipoMensagem.msgErro);
        }

        private void MostrarMensagemDeAlerta(string mensagem_alerta)
        {
            Master.ShowMensagemHtml(mensagem_alerta, TipoMensagem.msgAlerta);
        }

        //public StatusTela StatusAtualDaTela
        //{
        //    get
        //    {
        //        return _status_atual;
        //    }

        //    set
        //    {
        //        switch (_status_atual = value)
        //        {
        //            case StatusTela.TL_BUSCA:
        //                //Pesquisa de Processo:
        //                pnlPesquisa.Visible = true;
        //                pnlListaProcesso.Visible = false;
        //                pnlCadastroProcesso.Visible = false;
        //                pnlCadastroDiaria.Visible = false;
        //                pnlListaDiaria.Visible = false;
        //                CarregarTelaDeBusca();
        //                break;
        //            case StatusTela.TL_NAVEGACAO:
        //                //Lista de Processo:
        //                pnlPesquisa.Visible = false;
        //                pnlListaProcesso.Visible = true;
        //                pnlCadastroProcesso.Visible = false;
        //                pnlCadastroDiaria.Visible = false;
        //                pnlListaDiaria.Visible = false;
        //                CarregarTelaDeDiarias();
        //                break;
        //            case StatusTela.TL_INSERCAO:
        //                //Cadastro de Processo:
        //                HabilitarEdicaoDiaria(true);
        //                pnlPesquisa.Visible = false;
        //                pnlListaProcesso.Visible = false;
        //                pnlCadastroProcesso.Visible = true;
        //                pnlCadastroDiaria.Visible = false;
        //                pnlListaDiaria.Visible = false;
        //                CarregarTelaInserirEditarDiaria(null);
        //                break;
        //            case StatusTela.TL_INSERCAO2:
        //                //Lista de Servidores Participantes (Diárias):
        //                HabilitarEdicaoDiaria(true);
        //                pnlPesquisa.Visible = false;
        //                pnlListaProcesso.Visible = false;
        //                pnlCadastroProcesso.Visible = true;
        //                pnlCadastroDiaria.Visible = false;
        //                pnlListaDiaria.Visible = true;
        //                CarregarTelaDeParticipantes();
        //                break;
        //            case StatusTela.TL_EDICAO3:
        //            case StatusTela.TL_INSERCAO3:
        //                //Cadastro de Servidores Participantes (Diárias):
        //                HabilitarEdicaoDiaria(false);
        //                pnlPesquisa.Visible = false;
        //                pnlListaProcesso.Visible = false;
        //                pnlCadastroProcesso.Visible = true;
        //                pnlCadastroDiaria.Visible = true;
        //                pnlListaDiaria.Visible = false;
        //                CarregarTelaEditarParticipante();
        //                break;
        //        }
        //    }
        //}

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

            if (!IsPostBack)
            {
                LimparBusca();
            }

        }

        #endregion

        #region Tela de Busca de Diária

        void LimparBusca()
        {
            txtProcesso.Text = string.Empty;
        }

        private void ValidaCampos()
        {
            if (string.IsNullOrEmpty(txtProcesso.Text)) throw new ArgumentException("Favor informar o Nº do Processo.");
            if (txtProcesso.Text.Length < 8) throw new ArgumentException("Quantidade de digitos inválida para o Nº de Processo.");
        }

        protected void btnPesquisarProcesso_Click(object sender, EventArgs e)
        {
            try
            {
                ValidaCampos();

                int tela_height = 440;// 700;
                int tela_width = 800; // 760;

                StringBuilder sbPDF = new System.Text.StringBuilder();
                sbPDF.Append(string.Format("var Mtop = (screen.height/2)-({0}/2);", tela_height));
                sbPDF.Append(string.Format("var Mleft = (screen.width/2)-({0}/2);", tela_width));
                sbPDF.Append(string.Format("window.open( 'http://www.protocolo.es.gov.br/consultarprocessoweb.aspx?txtNumeroProcesso=" + txtProcesso.Text + "', null, 'height={0}, width={1},", tela_height, tela_width));
                sbPDF.Append(" status=yes, toolbar=no, scrollbars=yes, menubar=no, location=no, top=\'+Mtop+\', left=\'+Mleft+\'' );");
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "winOpen", sbPDF.ToString(), true);
                LimparBusca();
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion
    }
}