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
    public partial class wucFiltroRelatorioCentroCusto : System.Web.UI.UserControl
    {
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



        public void VisibleCentroCusto(bool value)
        {
            FiltroCentroCusto.Visible = value;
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

        public void CarregarCombos()
        {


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

        public string idCentroCusto
        {
            get
            {
                if ((ddlCentroCusto.SelectedItem == null) || (string.IsNullOrEmpty(ddlCentroCusto.SelectedItem.Value)))
                    return null;
                else
                    return ddlCentroCusto.SelectedItem.Value;
            }
        }
        public string ckEscolaViva
        {
            get
            {
                if (ifEscolaViva.Checked)
                    return "1";
                else
                    return "0";
            }
        }

        #endregion

        #region Centro de custo

        #region Eventos

        /// <summary>
        /// evento de alterar o texto do filtro
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void txtCentroCusto_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtCentroCusto.Text))
            {
                // se houver algum texto no campo, mostra o combo filtrando pelo texto
                CarregarComboCentroCusto(txtCentroCusto.Text);
            }
            else
            {
                // se não houver texto no campo, some o combo
                reiniciaCombobox();
            }
            // altera o foco ao alterar o texto
            Util.FocusControlOnPageLoad(ddlCentroCusto.ClientID, this.Page);
        }

        /// <summary>
        /// ao clicar no botão de mostrar todos, iniciar o combobox mostrando os itens sem filtro
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void todos_Click(object sender, EventArgs e)
        {
            reiniciaCombobox();
            CarregarComboCentroCusto(null);
            Util.FocusControlOnPageLoad(ddlCentroCusto.ClientID, this.Page);
        }

        #endregion
        #region Funções utilitárias para Centro de Custo

        /// <summary>
        /// carrega o combobox filtrando pelo texto no campo de texto
        /// </summary>
        /// <param name="filtro"></param>
        private void CarregarComboCentroCusto(string filtro)
        {
            // torna visível o combobox e botão de adicionar, limpando o combobox de itens previamente carregados
            ddlCentroCusto.Visible = true;
            ddlCentroCusto.Items.Clear();

            // se não houver texto a filtrar, carrega a tabela completa, se houver filtra
            var SolicitacaoDiaria = new GestorDeSolicitacao();
            List<CentroCusto> datasource = null;
            if (string.IsNullOrEmpty(filtro))
                datasource = SolicitacaoDiaria.BuscaCentroCustos(null);
            else
                datasource = SolicitacaoDiaria.BuscaCentroCustosPorNome(null, filtro);

            // faz o bind dos campos da tabela e depois seleciona automaticamente o primeiro item do combo para agilizar
            // se houver algo algo a incluir
            if (datasource.Count > 0)
            {                
                ddlCentroCusto.DataSource = datasource;
                ddlCentroCusto.DataTextField = "Nome";
                ddlCentroCusto.DataValueField = "Id";
                ddlCentroCusto.DataBind();
                ddlCentroCusto.Items.Cast<ListItem>().First().Selected = true;
                ddlCentroCusto.Items.Insert(0,new ListItem());
            }
        }

        /// <summary>
        /// reinicia o combo, limpando o campo de filtro, sumindo combo e botão
        /// </summary>
        private void reiniciaCombobox()
        {
            ddlCentroCusto.Visible = false;
            txtCentroCusto.Text = "";
            CarregarComboCentroCusto(null);
        }

        /// <summary>
        /// zera os campos de combobox e checkbox de centro de custo
        /// </summary>
        private void zeraCentroCusto()
        {
            ddlCentroCusto.Visible = false;
            txtCentroCusto.Text = "";
        }

        #endregion

        #endregion
        
    }
}