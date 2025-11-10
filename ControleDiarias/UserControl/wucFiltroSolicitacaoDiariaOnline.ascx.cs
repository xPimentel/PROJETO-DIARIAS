using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ControleDiarias.Aplicacao;
using ControleDiarias.View.Cadastro;
using ControleDiarias.Dominio;

namespace ControleDiarias.UserControl
{
    public partial class wucFiltroSolicitacaoDiariaOnline : System.Web.UI.UserControl
    {

        public event EventHandler TextoAlter;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.txtBusca.Attributes.Add("autocomplete", "off");
            ddlOpcao.Focus();
        }

        private int VerificarChecked
        {
            get
            {
                return ViewState["VerificarChecked"] == null ? 0 : (int)ViewState["VerificarChecked"];
            }
            set
            {
                ViewState["VerificarChecked"] = value;
            }
        }

        private List<ListaItem> ListaResultado
        {
            get
            {
                return (List<ListaItem>)Session["ListaResultado"];
            }
            set
            {
                Session["ListaResultado"] = value;
            }
        }

        #region Carga nos Combobox

        protected void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = (RadioButton)sender;

            if (rb.ID == "rbPeriodoDefinido")
            {
                rbPeriodoCustomisado.Checked = false;
                txtDataPesquisaInicio.Enabled = false;
                txtDataPesquisaFim.Enabled = false;
                ddlPeriodoSimples.Enabled = true;
            }
            else
            {
                rbPeriodoDefinido.Checked = false;
                txtDataPesquisaInicio.Enabled = true;
                txtDataPesquisaFim.Enabled = true;
                ddlPeriodoSimples.Enabled = false;
            }
        }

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
            for (int i = 1; i < lbxItens.Items.Count; i++)
            {
                string dados = lbxItens.Items[i].Text;
                if (fValidaCpfs(dados.Substring(0, 14)) == 0)
                    lbxItens.Items[i].Attributes.Add("style", "color:red");
                else
                    lbxItens.Items[i].Attributes.Add("style", "color:back");
            }
        }

        public void ValidarPesquisa()
        {
            if (ddlOpcao.SelectedItem.Text == "SELECIONE UMA OPÇÃO")
                throw new ArgumentException("Favor selecionar uma opção");

            if (VerificarChecked == 0 && txtBusca.Text != string.Empty)
            {
                txtBusca.Text = string.Empty;
                pnlListagem.Visible = false;
                throw new ArgumentException("Favor selecionar um servidor.");
            }

            //    if (txtBusca.Text.Length < 11)
            //    {
            //        pnlListagem.Visible = false;
            //        throw new ArgumentException("Favor alterar o CPF do funcionário, pois o mesmo está errado.");
            //    }

            //    if (!(fValidaCpfs(txtBusca.Text) == 1))
            //    {
            //        pnlListagem.Visible = false;
            //        throw new ArgumentException("Favor alterar o CPF do funcionário, pois o mesmo está errado.");
            //    }

            if (rbPeriodoCustomisado.Checked)
            {
                if (string.IsNullOrEmpty(txtDataPesquisaInicio.Text) || txtDataPesquisaInicio.Text == "__/__/____")
                    throw new ArgumentException("Favor informar a data inicial do período desejado.");
                if (string.IsNullOrEmpty(txtDataPesquisaFim.Text) || txtDataPesquisaFim.Text == "__/__/____")
                    throw new ArgumentException("Favor informar a data final do período desejado.");
                DateTime resultado = DateTime.MinValue;
                if ((!DateTime.TryParse(txtDataPesquisaInicio.Text, out resultado)) || (!DateTime.TryParse(txtDataPesquisaFim.Text, out resultado)))
                    throw new ArgumentException("Data inválida.");    
            }
        }

        public void LimparSelecao(bool value)
        {
            //rbOpcao.Checked = !value;
            //rbCPFServidor.Checked = value;
            //rbDTViagem.Checked = value;
            //rbDTRetorno.Checked = value;
            //txtBusca.Enabled = false;
        }

        public void LimparCamposTelaBusca(bool value)
        {
            txtDataPesquisaInicio.Text = string.Empty;
            txtDataPesquisaFim.Text = string.Empty;
            txtBusca.Text = string.Empty;

            if (value)
            {

                ddlOpcao.Items.Clear();
                ddlOpcao.Items.Add(new ListItem("SELECIONE UMA OPÇÃO", "0"));
                ddlOpcao.SelectedIndex = -1;

                lbxItens.Items.Clear();
                lbxItens.Items.Add(new ListItem("SELECIONE UM SERVIDOR POR CPF", "0"));
                lbxItens.SelectedIndex = -1;
            }
            else
            {
                lbxItens.SelectedIndex = -1;
                ddlOpcao.SelectedIndex = -1;
            }
        }

        protected void txtBusca_TextChanged(object sender, EventArgs e)
        {
            //Disparar o evento indicando mudancao na data selecionada:
            if (TextoAlter != null)
                TextoAlter(this, EventArgs.Empty);

            var res = ListaResultado.Where(r => r.Nome.Contains(txtBusca.Text.ToUpper())).ToList();
            lbxItens.DataSource = res;
            lbxItens.DataValueField = "IdServidor";
            lbxItens.DataBind();
            pnlListagem.Visible = true;
            DestacaCPFInvalidoPesquisa();
            lbxItens.Focus();
        }

        protected void lbxItens_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtBusca.Text = lbxItens.SelectedItem.ToString().ToUpper();
            pnlListagem.Visible = false;
            VerificarChecked = int.Parse(lbxItens.SelectedValue.ToString());
            txtBusca.Enabled = true;
            txtBusca.Focus();
        }

        public void CarregarComboOpcao()
        {
            ddlOpcao.Items.Clear();
            ddlOpcao.Items.Add(new ListItem("SELECIONE UMA OPÇÃO", "0"));
            //ddlOpcao.Items.Add(new ListItem("TODAS", "1"));
            ddlOpcao.Items.Add(new ListItem("EM ABERTO", "1"));
            ddlOpcao.Items.Add(new ListItem("COM PROCESSO VINCULADO", "2"));
            ddlOpcao.SelectedIndex = -1;

            ddlOpcao.Enabled = true;
        }

        public void CarregarComboServidor()
        {
            GestorDeServidor GestorDeServidor = new GestorDeServidor();
            ListaResultado = new List<ListaItem>();
            int i = 0;

            foreach (var r in GestorDeServidor.BuscaServidor())
                ListaResultado.Add(new ListaItem() { Id = ++i, Nome = string.Format("{0} - {1}", r.CPF, r.Nome), IdServidor = int.Parse(r.IdServidor.ToString()) });

            pnlListagem.Visible = false;
            VerificarChecked = 0;
        }

        public void CarregarCombos()
        {
            LimparSelecao(false);
            CarregarComboServidor();
            CarregarComboOpcao();
        }

        #endregion

        #region Retorno

        public int IdServidor
        {
            get { return Convert.ToInt32(string.IsNullOrEmpty(lbxItens.SelectedValue) ? "0" : lbxItens.SelectedValue); }
        }

        public int Opcao
        {
            get { return Convert.ToInt32(ddlOpcao.SelectedValue); }
        }

        public int dllOpcao
        {
            get { return Convert.ToInt32(ddlOpcao.SelectedIndex); }
        }

        public int dllCPFServidorSelecionado
        {
            get { return Convert.ToInt32(VerificarChecked); }
        }

        public string DataInicial
        {
            get
            {
                if (rbPeriodoDefinido.Checked)
                {
                    DateTime data;

                    switch (ddlPeriodoSimples.SelectedValue)
                    {
                        case "1":
                            //Hoje:
                            return string.Format("{0:dd/MM/yyyy}", DateTime.Now);
                        case "2":
                            //Esta semana
                            data = DateTime.Now.AddDays(-(int)DateTime.Now.DayOfWeek);
                            return string.Format("{0:dd/MM/yyyy}", data);
                        case "3":
                            //Semana passada
                            data = DateTime.Now.AddDays(-((int)DateTime.Now.DayOfWeek + 7));
                            return string.Format("{0:dd/MM/yyyy}", data);
                        case "4":
                            //Este mês
                            data = DateTime.Now;
                            return string.Format("{0:00}/{1:00}/{2:0000}", 1, data.Month, data.Year);
                        case "5":
                            //Mês passado
                            data = DateTime.Now.AddMonths(-1);
                            return string.Format("{0:00}/{1:00}/{2:0000}", 1, data.Month, data.Year);
                        case "6":
                            //Últimos três meses
                            data = DateTime.Now.AddMonths(-3);
                            return string.Format("{0:dd/MM/yyyy}", data);
                        default:
                            //Todos:
                            return string.Format("{0:dd/MM/yyyy}", "01/01/0001");
                    }
                }
                return txtDataPesquisaInicio.Text;
            }
        }

        public string DataFinal
        {
            get
            {
                if (rbPeriodoDefinido.Checked)
                {
                    DateTime data;

                    switch (ddlPeriodoSimples.SelectedValue)
                    {
                        case "1":
                            //Hoje:
                            return string.Format("{0:dd/MM/yyyy}", DateTime.Now);
                        case "2":
                            //Esta semana
                            data = DateTime.Now.AddDays(-(int)DateTime.Now.DayOfWeek);
                            return string.Format("{0:dd/MM/yyyy}", data.AddDays(6));
                        case "3":
                            //Semana passada
                            data = DateTime.Now.AddDays(-((int)DateTime.Now.DayOfWeek + 7));
                            return string.Format("{0:dd/MM/yyyy}", data.AddDays(6));
                        case "4":
                            //Este mês
                            data = DateTime.Now;
                            return string.Format("{0:00}/{1:00}/{2:0000}", DateTime.DaysInMonth(data.Year, data.Month), data.Month, data.Year);
                        case "5":
                            //Mês passado
                            data = DateTime.Now.AddMonths(-1);
                            return string.Format("{0:00}/{1:00}/{2:0000}", DateTime.DaysInMonth(data.Year, data.Month), data.Month, data.Year);
                        case "6":
                            //Últimos três meses
                            return string.Format("{0:dd/MM/yyyy}", DateTime.Now);
                        default:
                            //Todos:
                            return string.Format("{0:dd/MM/yyyy}", "31/12/9999");
                    }
                }
                return txtDataPesquisaFim.Text;
            }
        }

        #endregion
    }
}