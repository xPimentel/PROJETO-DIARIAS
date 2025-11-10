using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ControleDiarias.Aplicacao;
using ControleDiarias.View.Cadastro;

namespace ControleDiarias.UserControl
{
    public partial class wucFiltroDiaria : System.Web.UI.UserControl
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            ddlGerenciaPesquisa.Enabled = false;
            txtDataViagemPesquisa.Enabled = false;
            txtDataRetornoPesquisa.Enabled = false;
            ddlServidorPesquisa.Enabled = false;
            rbProcesso.Checked = true;
            txtProcessoPesquisa.Enabled = true;
            txtProcessoPesquisa.Focus();
        }

        #region Carga nos Combobox

        public int fValidaCpfs(string CPF)
        {
            try
            {
                CPF = CPF.Substring(0, 14);
                if (!Validacoes.ValidaCPF(CPF))
                {
                    return 0;
                }
                return 1;
            }
            catch (ArgumentException erro)
            {
                throw new ArgumentException(erro.Message);
                return 0;
            }
        }

        public void DestacaCPFInvalidoPesquisa()
        {
            for (int i = 1; i < ddlServidorPesquisa.Items.Count; i++)
            {
                string dados = ddlServidorPesquisa.Items[i].Text;
                if (fValidaCpfs(dados.Substring(0, 14)) == 0)
                    ddlServidorPesquisa.Items[i].Attributes.Add("style", "color:red");
                else
                    ddlServidorPesquisa.Items[i].Attributes.Add("style", "color:back");
            }
        }

        public void ValidarPesquisa()
        {
            if (!((fValidaCpfs(ddlServidorPesquisa.SelectedItem.ToString()) == 1) | (ddlServidorPesquisa.SelectedIndex == 0)))
                throw new ArgumentException("Favor alterar o CPF do funcionário, pois o mesmo está errado.");
        }

        public void LimparSelecao(bool value)
        {
            rbGerencia.Checked = value;
            rbServidor.Checked = value;
            rbDTViagem.Checked = value;
            rbDTRetorno.Checked = value;
        }

        public void LimparCamposTelaBusca(bool value)
        {
            txtProcessoPesquisa.Text = string.Empty;
            txtDataViagemPesquisa.Text = string.Empty;
            txtDataRetornoPesquisa.Text = string.Empty;

            if (value)
            {
                ddlGerenciaPesquisa.Items.Clear();
                ddlGerenciaPesquisa.Items.Add(new ListItem("SELECIONE UMA GERÊNCIA", "0"));
                ddlGerenciaPesquisa.SelectedIndex = -1;

                ddlServidorPesquisa.Items.Clear();
                ddlServidorPesquisa.Items.Add(new ListItem("SELECIONE UM SERVIDOR", "0"));
                ddlServidorPesquisa.SelectedIndex = -1;
            }
            else
            {
                ddlGerenciaPesquisa.SelectedIndex = -1;
                ddlServidorPesquisa.SelectedIndex = -1;
            }
        }

        void CarregarComboGerencia()
        {
            GestorDeGerencia GestorDeGerencia = new GestorDeGerencia();

            ddlGerenciaPesquisa.DataSource = GestorDeGerencia.BuscaGerencia();
            ddlGerenciaPesquisa.DataBind();
        }

        void CarregarComboServidor()
        {
            GestorDeServidor GestorDeServidor = new GestorDeServidor();
            foreach (var r in GestorDeServidor.BuscaServidor())
                ddlServidorPesquisa.Items.Add(new ListItem(string.Format("{0} - {1}", r.CPF, r.Nome), r.IdServidor.ToString()));
            DestacaCPFInvalidoPesquisa();
        }

        protected void rbProcesso_CheckedChanged(object sender, EventArgs e)
        {
            //Processo
            LimparCamposTelaBusca(false);
            ddlGerenciaPesquisa.Enabled = false;
            txtProcessoPesquisa.Enabled = true;
            txtDataViagemPesquisa.Enabled = false;
            txtDataRetornoPesquisa.Enabled = false;
            ddlServidorPesquisa.Enabled = false;
            rbGerencia.Checked = false;
            rbServidor.Checked = false;
            rbDTViagem.Checked = false;
            rbDTRetorno.Checked = false;
            txtProcessoPesquisa.Focus();
        }

        protected void rbGerencia_CheckedChanged(object sender, EventArgs e)
        {
            //Gerência
            LimparCamposTelaBusca(false);
            ddlGerenciaPesquisa.Enabled = true;
            txtProcessoPesquisa.Enabled = false;
            txtDataViagemPesquisa.Enabled = false;
            txtDataRetornoPesquisa.Enabled = false;
            ddlServidorPesquisa.Enabled = false;
            rbProcesso.Checked = false;
            rbServidor.Checked = false;
            rbDTViagem.Checked = false;
            rbDTRetorno.Checked = false;
            ddlGerenciaPesquisa.Focus();
        }

        protected void rbServidor_CheckedChanged(object sender, EventArgs e)
        {
            //Servidor
            LimparCamposTelaBusca(false);
            ddlGerenciaPesquisa.Enabled = false;
            txtProcessoPesquisa.Enabled = false;
            txtDataViagemPesquisa.Enabled = false;
            txtDataRetornoPesquisa.Enabled = false;
            ddlServidorPesquisa.Enabled = true;
            rbProcesso.Checked = false;
            rbGerencia.Checked = false;
            rbDTViagem.Checked = false;
            rbDTRetorno.Checked = false;
            ddlServidorPesquisa.Focus();
        }

        protected void rbDTViagem_CheckedChanged(object sender, EventArgs e)
        {
            //Data Viagem
            LimparCamposTelaBusca(false);
            ddlGerenciaPesquisa.Enabled = false;
            txtProcessoPesquisa.Enabled = false;
            txtDataViagemPesquisa.Enabled = true;
            txtDataRetornoPesquisa.Enabled = false;
            ddlServidorPesquisa.Enabled = false;
            rbProcesso.Checked = false;
            rbGerencia.Checked = false;
            rbServidor.Checked = false;
            rbDTRetorno.Checked = false;
            txtDataViagemPesquisa.Focus();
        }

        protected void rbDTRetorno_CheckedChanged(object sender, EventArgs e)
        {
            //Data Retorno
            LimparCamposTelaBusca(false);
            ddlGerenciaPesquisa.Enabled = false;
            txtProcessoPesquisa.Enabled = false;
            txtDataViagemPesquisa.Enabled = false;
            txtDataRetornoPesquisa.Enabled = true;
            ddlServidorPesquisa.Enabled = false;
            rbProcesso.Checked = false;
            rbGerencia.Checked = false;
            rbServidor.Checked = false;
            rbDTViagem.Checked = false;
            txtDataRetornoPesquisa.Focus();
        }

        //protected void rblFiltro_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    switch (rblFiltro.SelectedIndex)
        //    {
        //        case 1:
        //            //Gerência
        //            ddlGerenciaPesquisa.Enabled = true;
        //            txtProcessoPesquisa.Enabled = false;
        //            txtDataViagemPesquisa.Enabled = false;
        //            txtDataRetornoPesquisa.Enabled = false;
        //            ddlServidorPesquisa.Enabled = false;
        //            ddlGerenciaPesquisa.Focus();
        //            break;
        //        case 2:
        //            //Servidor
        //            ddlGerenciaPesquisa.Enabled = false;
        //            txtProcessoPesquisa.Enabled = false;
        //            txtDataViagemPesquisa.Enabled = false;
        //            txtDataRetornoPesquisa.Enabled = false;
        //            ddlServidorPesquisa.Enabled = true;
        //            ddlServidorPesquisa.Focus();
        //            //DestacaCPFInvalidoPesquisa(); // Retirar este comando assim que todos os CPFs estiverem OK
        //            break;
        //        case 3:
        //            //Data Viagem
        //            ddlGerenciaPesquisa.Enabled = false;
        //            txtProcessoPesquisa.Enabled = false;
        //            txtDataViagemPesquisa.Enabled = true;
        //            txtDataRetornoPesquisa.Enabled = false;
        //            ddlServidorPesquisa.Enabled = false;
        //            txtDataViagemPesquisa.Focus();
        //            break;
        //        case 4:
        //            //Data Retorno
        //            ddlGerenciaPesquisa.Enabled = false;
        //            txtProcessoPesquisa.Enabled = false;
        //            txtDataViagemPesquisa.Enabled = false;
        //            txtDataRetornoPesquisa.Enabled = true;
        //            ddlServidorPesquisa.Enabled = false;
        //            txtDataRetornoPesquisa.Focus();
        //            break;
        //        default:
        //            //Processo
        //            ddlGerenciaPesquisa.Enabled = false;
        //            txtProcessoPesquisa.Enabled = true;
        //            txtDataViagemPesquisa.Enabled = false;
        //            txtDataRetornoPesquisa.Enabled = false;
        //            ddlServidorPesquisa.Enabled = false;
        //            rblFiltro.SelectedIndex = 0;
        //            txtProcessoPesquisa.Focus();
        //            break;
        //    }
        //}

        public void CarregarCombos()
        {
            CarregarComboGerencia();
            CarregarComboServidor();
        }

        #endregion

        #region Retorno

        public string Processo
        {
            get { return txtProcessoPesquisa.Text; }
        }

        public int IdGerencia
        {
            get { return Convert.ToInt32(ddlGerenciaPesquisa.SelectedValue); }
        }

        public int IdServidor
        {
            get { return Convert.ToInt32(ddlServidorPesquisa.SelectedValue); }
        }

        public int rblFiltroSelecionado
        {
            get
            {
                return
                    rbGerencia.Checked ? 1 :
                    rbServidor.Checked ? 2 :
                    rbDTViagem.Checked ? 3 :
                    rbDTRetorno.Checked ? 4 :
                    0; // Processo
            }
        }

        public int dllGerenciaSelecionado
        {
            get { return Convert.ToInt32(ddlGerenciaPesquisa.SelectedIndex); }
        }

        public int dllServidorSelecionado
        {
            get { return Convert.ToInt32(ddlServidorPesquisa.SelectedIndex); }
        }

        public string DataViagemPesquisa
        {
            get { return txtDataViagemPesquisa.Text; }
        }

        public string DataRetornoPesquisa
        {
            get { return txtDataRetornoPesquisa.Text; }
        }

        #endregion
    }
}