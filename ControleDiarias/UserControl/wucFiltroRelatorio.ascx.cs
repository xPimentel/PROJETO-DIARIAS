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
    public partial class wucFiltroRelatorio : System.Web.UI.UserControl
    {
        public event EventHandler TextoAlter;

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

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        #region Carga nos Combobox

        public void VisibleProcesso(bool value)
        {
            FiltroProcesso.Visible = value;
        }

        public void VisibleGerencia(bool value)
        {
            FiltroGerencia.Visible = value;
        }

        public void VisibleServidor(bool value)
        {
            FiltroServidor.Visible = value;
        }

        public void VisibleTipoDiaria(bool value)
        {
            FiltroTipoDiaria.Visible = value;
        }

        public void VisibleTipoPrestacao(bool value)
        {
            FiltroTipoPrestacao.Visible = value;
        }

        public void VisibleStatus(bool value)
        {
            FiltroStatus.Visible = value;
        }

        public void VisiblePeriodo(bool value)
        {
            FiltroPeriodo.Visible = value;
        }

        public void TituloFiltroPeriodo(string value)
        {
            lblFiltroPeriodo.Text = value;
        }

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


        void CarregarComboGerencia()
        {
            ddlGerencia.Enabled = false;
            ddlGerencia.Items.Clear();
            ddlGerencia.Items.Add(new ListItem("Todas as Gerências", "0"));

            GestorDeGerencia GestorDeGerencia = new GestorDeGerencia();

            foreach (var r in GestorDeGerencia.BuscaGerencia())
                ddlGerencia.Items.Add(new ListItem(r.Nome, r.IdGerencia.ToString()));

            //Verifica se tem somente uma opção em cada combo e já deixa ela selecionada:
            if (ddlGerencia.Items.Count == 2)
                ddlGerencia.SelectedIndex = 1;

            ddlGerencia.Enabled = true;
        }

        void CarregarComboServidor()
        {
            //ddlServidores.Enabled = false;
            //ddlServidores.Items.Clear();
            //ddlServidores.Items.Add(new ListItem("Todos os Servidores", "0"));
            //GestorDeServidor GestorDeServidor = new GestorDeServidor();

            //foreach (var r in GestorDeServidor.BuscaServidor())
            //    ddlServidores.Items.Add(new ListItem(string.Format("{0} - {1}", r.CPF, r.Nome), r.IdServidor.ToString()));

            ////Verifica se tem somente uma opção em cada combo e já deixa ela selecionada:
            //if (ddlServidores.Items.Count == 2)
            //    ddlServidores.SelectedIndex = 1;

            //ddlServidores.Enabled = true;
            //CarregarComboTipoDiaria();

            GestorDeServidor GestorDeServidor = new GestorDeServidor();
            ListaResultado = new List<ListaItem>();
            int i = 0;

            foreach (var r in GestorDeServidor.BuscaServidor())
                ListaResultado.Add(new ListaItem() { Id = ++i, Nome = string.Format("{0} - {1}", r.CPF, r.Nome), IdServidor = int.Parse(r.IdServidor.ToString()) });

            pnlListagem.Visible = false;
            VerificarChecked = 0;

        }

        void CarregarComboTipoDiaria()
        {
            ddlTipoDiaria.Items.Clear();
            ddlTipoDiaria.Items.Add(new ListItem("Todos os Tipos de Diária", "0"));

            GestorDeTipoDiaria GestorDeTipoDiaria = new GestorDeTipoDiaria();
            foreach (var r in GestorDeTipoDiaria.BuscaTipoDiaria())
                ddlTipoDiaria.Items.Add(new ListItem(r.Descricao, r.IdTipoDiaria.ToString()));

            //Verifica se tem somente uma opção em cada combo e já deixa ela selecionada:
            if (ddlTipoDiaria.Items.Count == 2)
                ddlTipoDiaria.SelectedIndex = 1;

            ddlTipoDiaria.Enabled = true;
        }

        void CarregarComboTipoPrestacao()
        {
            ddlPrestouContaParticipante.Items.Clear();
            ddlPrestouContaParticipante.Items.Add(new ListItem("Todos os Tipos de Prestação de Contas", "0"));

            GestorDeTipoPrestouConta GestorDeTipoPrestouConta = new GestorDeTipoPrestouConta();
            foreach (var r in GestorDeTipoPrestouConta.BuscaTipoPrestouConta())
                ddlPrestouContaParticipante.Items.Add(new ListItem(r.Descricao, r.IdTipoPrestouConta.ToString()));

            //Verifica se tem somente uma opção em cada combo e já deixa ela selecionada:
            if (ddlPrestouContaParticipante.Items.Count == 2)
                ddlPrestouContaParticipante.SelectedIndex = 1;

            ddlPrestouContaParticipante.Enabled = true;
        }

        void CarregarComboStatus()
        {
            ddlStatus.Items.Clear();
            ddlStatus.Items.Add(new ListItem("Todos os Tipos de Status", "0"));

            foreach (var r in Enum.GetValues(typeof(Dominio.Status)))
            {
                ListItem item = new ListItem(Enum.GetName(typeof(Dominio.Status), r), ((int)r).ToString());
                ddlStatus.Items.Add(item);
            }

            //ddlStatus.Items.Add(new ListItem("Em Análise", "1"));
            //ddlStatus.Items.Add(new ListItem("Aprovado", "2"));
            //ddlStatus.Items.Add(new ListItem("Com Pendência", "3"));
            //ddlStatus.Items.Add(new ListItem("Reprovado", "4"));
            //ddlStatus.Items.Add(new ListItem("Cancelado", "5"));

            //Verifica se tem somente uma opção em cada combo e já deixa ela selecionada:
            if (ddlStatus.Items.Count == 2)
                ddlStatus.SelectedIndex = 1;

            ddlStatus.Enabled = true;
        }

        public void CarregarCombos()
        {
            if (FiltroGerencia.Visible)
                CarregarComboGerencia();

            if (FiltroServidor.Visible)
                CarregarComboServidor();

            if (FiltroTipoDiaria.Visible)
                CarregarComboTipoDiaria();

            if (FiltroTipoPrestacao.Visible)
                CarregarComboTipoPrestacao();

            if (FiltroStatus.Visible)
                CarregarComboStatus();
        }

        #endregion

        #region Retorno

        public void ValidarPesquisa()
        {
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

        public string Processo
        {
            get { return txtProcesso.Text; }
        }

        public int IdGerencia
        {
            get { return Convert.ToInt32(ddlGerencia.SelectedValue); }
        }

        public string Gerencia
        {
            get { return ddlGerencia.SelectedItem.Text; }
        }

        public string Status
        {
            get { return ddlStatus.SelectedItem.Text; }
        }

        //public int IdServidor
        //{
        //    get { return Convert.ToInt32(ddlServidores.SelectedValue); }
        //}

        public int IdServidor
        {
            get { return Convert.ToInt32(string.IsNullOrEmpty(lbxItens.SelectedValue) ? "0" : lbxItens.SelectedValue); }
        }

        public int dllCPFServidorSelecionado
        {
            get { return Convert.ToInt32(VerificarChecked); }
        }

        public int IdTpDiaria
        {
            get { return Convert.ToInt32(ddlTipoDiaria.SelectedValue); }
        }

        public int IdTpPrestacao
        {
            get { return Convert.ToInt32(ddlPrestouContaParticipante.SelectedValue); }
        }

        public int IdTpStatus
        {
            get { return Convert.ToInt32(ddlStatus.SelectedValue); }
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