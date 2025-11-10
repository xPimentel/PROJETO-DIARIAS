using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using ControleDiarias.Aplicacao;
using ControleDiarias.Dominio;
using ControleDiarias.View.Cadastro;
using Microsoft.Reporting.WebForms;
using System.Text;
using System.Web.UI;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace ControleDiarias.View.Relatorio
{
    public partial class RelatorioDeViagem : System.Web.UI.Page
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

        public StatusTela StatusAtualDaTela
        {
            get
            {
                return _status_atual;
            }
            set
            {
                LimparMensagemDeErro();

                switch (_status_atual = value)
                {
                    case StatusTela.TL_BUSCA:
                        pnlPesquisaProcesso.Visible = true;
                        pnlDadosRelViagem.Visible = false;
                        pnlPesquisaServidor.Visible = false;
                        pnlRelatorio.Visible = false;
                        CarregarTelaBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        pnlPesquisaProcesso.Visible = false;
                        pnlPesquisaServidor.Visible = false;
                        pnlRelatorio.Visible = false;
                        pnlDadosRelViagem.Visible = true;
                        dvBeneficiarios.Visible = false;
                        dvTarefa.Visible = false;
                        CarregarTelaDadosProcesso();
                        break;
                    case StatusTela.TL_INSERCAO:
                    case StatusTela.TL_INSERCAO2:
                        pnlPesquisaProcesso.Visible = false;
                        pnlPesquisaServidor.Visible = false;
                        pnlRelatorio.Visible = false;
                        pnlDadosRelViagem.Visible = true;
                        dvBeneficiarios.Visible = true;
                        dvTarefa.Visible = true;
                        CarregarTelaDadosBeneficiario();
                        break;
                    case StatusTela.TL_BUSCA2:
                        pnlPesquisaProcesso.Visible = false;
                        pnlDadosRelViagem.Visible = false;
                        pnlPesquisaServidor.Visible = true;
                        pnlRelatorio.Visible = false;
                        CarregarTelaBuscaServidor();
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

        private List<SolicitacaoDiaria> listaSolicitacaoGlobal
        {
            get
            {
                return (List<SolicitacaoDiaria>)Session["listaSolicitacaoGlobal"];
            }
            set
            {
                Session["listaSolicitacaoGlobal"] = value;
            }
        }

        private List<Diaria> Processo
        {
            get
            {
                return (List<Diaria>)Session["Processo"];
            }
            set
            {
                Session["Processo"] = value;
            }
        }

        private List<ListaSolicitacaoServidor> ListaSolicitacaoServidor
        {
            get
            {
                return (List<ListaSolicitacaoServidor>)Session["ListaSolicitacaoServidor"];
            }
            set
            {
                Session["ListaSolicitacaoServidor"] = value;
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

        #endregion

        #region PageLoad

        protected void Page_Load(object sender, EventArgs e)
        {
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
                ReportViewer.LocalReport.Dispose();
                ReportViewer.LocalReport.Refresh();
                pnlRelatorio.Visible = false;
                listaSolicitacaoGlobal = null;
                StatusAtualDaTela = StatusTela.TL_BUSCA;
            }
        }

        #endregion

        #region Tela de Busca de Processo

        void ValidarPesquisa()
        {
            if (string.IsNullOrEmpty(txtProcesso.Text)) throw new ArgumentException("Favor informar o número do Processo.");
            if (txtProcesso.Text.Length < 8) throw new ArgumentException("Quantidade de digitos inválida para o Nº de Processo.");
        }

        //atualiz em 22/02/19 alteracao do local da validacao da pesquisa
        protected void btnPesquisarProcesso_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();

                ValidarPesquisa();

                GestorDeProcesso GestorDeProcesso = new GestorDeProcesso();
                GestorDeSolicitacao Solicitacao = new GestorDeSolicitacao();
                Processo = GestorDeProcesso.BuscaPorProcesso(txtProcesso.Text);
                listaSolicitacaoGlobal = Solicitacao.BuscaSolicitacaoProcesso(txtProcesso.Text);

                if (Processo.Count == 0) throw new ArgumentException("O Processo não foi encontrado!");
                if (listaSolicitacaoGlobal.Count == 0) throw new ArgumentException("O Processo não tem solicitações de diárias online.");


                //ValidarPesquisa();

                rblRelatorio.SelectedIndex = -1;

                //Limpa Grid de Diária
                grdServidor.SelectedIndex = -1;
                grdServidor.DataSource = null;
                lblTitulo.Text = "Relatório de Viagem";
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
                btnGerar.Visible = false;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        void CarregarTelaBusca()
        {
            try
            {
                txtProcesso.Text = string.Empty;
                //Usuário logado no sistema com permissão de Solicitação de Diária.
                GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();
                var Usuario = GestorDeUsuario.BuscaUsuarioPorNome(Session["login"].ToString());
                lblIdUsuario.Text = Usuario.IdUsuario.ToString(); // Id do Usuário 
                if (Usuario.TipoAcesso.IdTipoAcesso == 1 || Usuario.TipoAcesso.IdTipoAcesso == 2)
                    lblDepartamento.Text = string.Empty; // Se o usuário for administrador, consulta todas as solicitações
                else
                {
                    lblDepartamento.Text = Usuario.Departamento.ToString(); // Departamento/Setor do Usuário
                    //Verifica se o cadastro do usuário esta incompleto, faltando o Departamento (AD incompleto, corrigir cadastro no AD) 
                    if (string.IsNullOrEmpty(lblDepartamento.Text))
                        throw new ArgumentException("O Cadastro do usuário esta incompleto (sem o Departamento). Favor solicitar a GEOFI alteração no cadastro do usuário na GTI/SEDU.");
                }

                if (StatusAtualDaTela != StatusTela.TL_NAVEGACAO)
                {
                    lblTitulo.Text = "Relatório de Viagem";

                    //Limpa Grid de Diária
                    grdServidor.SelectedIndex = -1;
                    grdServidor.DataSource = null;
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        #region Tela de Dados do Processo

        void LimparCamposProcesso()
        {
            txtSetorSolicitante.Text = string.Empty;
            txtTelefone.Text = string.Empty;
            txtLocalSaida.Text = string.Empty;
            txtDataSaida.Text = string.Empty;
            txtHrSaida.Text = string.Empty;
            txtLocalDestino.Text = string.Empty;
            txtDataChegada.Text = string.Empty;
            txtHrChegada.Text = string.Empty;
            txtMotivo.Text = string.Empty;
        }

        private void ValidaCamposProcesso()
        {
            if ((txtTelefone.Text == "") || (txtTelefone.Text == "(__) ____-____")) throw new ArgumentException("Favor informar o Nº do Telefone do Solicitante.");
            if (txtLocalSaida.Text.Trim() == "") throw new ArgumentException("Favor informar o Local de Saída.");
            if ((txtDataSaida.Text == "") || (txtDataSaida.Text == "__/__/____")) throw new ArgumentException("Favor informar a Data da Saída.");
            if (string.IsNullOrEmpty(txtHrSaida.Text) || txtHrSaida.Text == "__:__") throw new ArgumentException("Favor informar a Hora da Saída.");
            if (txtLocalDestino.Text == "") throw new ArgumentException("Favor informar o Local de Destino.");
            if ((txtDataChegada.Text == "") || (txtDataChegada.Text == "__/__/____")) throw new ArgumentException("Favor informar a Data de Chegada.");
            if (string.IsNullOrEmpty(txtHrChegada.Text) || txtHrChegada.Text == "__:__") throw new ArgumentException("Favor informar a Hora da Chegada.");
            DateTime resultado = DateTime.MinValue;
            if ((!DateTime.TryParse(txtDataChegada.Text, out resultado)) || (!DateTime.TryParse(txtDataSaida.Text, out resultado))) throw new ArgumentException("Data inválida.");   
            if (txtDataSaida.Text != "" && txtDataSaida.Text != "__/__/____" && txtDataChegada.Text != "" && txtDataChegada.Text != "__/__/____")
                if (DateTime.Parse(txtDataChegada.Text) < DateTime.Parse(txtDataSaida.Text)) throw new ArgumentException("A Data de Chegada não deve ser anterior a Data da Saída.");
            if (txtMotivo.Text.Trim() == "") throw new ArgumentException("Favor informar o Assunto Tratado.");
        }

        protected void rblRelatorio_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ValidaCamposProcesso();
                if (int.Parse(rblRelatorio.SelectedValue) == 1) // Se for selecionado Agrupado.
                    StatusAtualDaTela = StatusTela.TL_INSERCAO;
                else
                    StatusAtualDaTela = StatusTela.TL_BUSCA2;
            }
            catch (ArgumentException erro)
            {
                rblRelatorio.SelectedIndex = -1;
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            rblRelatorio.SelectedIndex = -1;
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        private void CarregarTelaDadosProcesso()
        {
            try
            {
                //LimparCamposProcesso();
                lblProcesso.Text = "Informações do Processo: " + txtProcesso.Text;
                txtSetorSolicitante.Text = listaSolicitacaoGlobal[0].Usuario.Departamento;
                //txtTelefone.Text

                txtTelefone.Focus();
                //txtLocalSaida.Text

                txtDataSaida.Text = (Processo[0].DataViagem.Date.ToShortDateString() ?? "");
                if (txtDataSaida.Text != "")
                    txtHrSaida.Text = listaSolicitacaoGlobal[listaSolicitacaoGlobal.Count() - 1].HoraViagem;
                //txtHrSaida.Text = listaSolicitacaoGlobal.Find(x => x.DataViagem.Equals(txtDataSaida.Text)).HoraViagem.Max(x => x.ToString()); 

                //txtLocalDestino.Text

                txtDataChegada.Text = (Processo[0].DataRetorno.Value.ToShortDateString() ?? "");
                if (txtDataChegada.Text != "")
                    txtHrChegada.Text = listaSolicitacaoGlobal[listaSolicitacaoGlobal.Count() - 1].HoraChegada;
                //txtHrChegada.Text = listaSolicitacaoGlobal.Find(x => x.DataChegada.Equals(txtDataChegada.Text)).HoraChegada;

                txtMotivo.Text = listaSolicitacaoGlobal[0].Motivo;

                //Focus
                if (string.IsNullOrEmpty(txtTelefone.Text))
                    this.txtTelefone.Focus();
                else
                    if (string.IsNullOrEmpty(txtLocalSaida.Text))
                        this.txtLocalSaida.Focus();
                    else
                        if (string.IsNullOrEmpty(txtLocalDestino.Text))
                            this.txtLocalDestino.Focus();

            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        #region Tela de Busca de Servidor

        void ValidarPesquisaServidor()
        {
            if (string.IsNullOrEmpty(lblAux.Text))
            {
                txtServidorPesquisa.Text = string.Empty;
                pnlListagem.Visible = false;
                throw new ArgumentException("Favor selecionar um servidor.");
            }

            if (txtServidorPesquisa.Text.Length < 11)
            {
                pnlListagem.Visible = false;
                throw new ArgumentException("Favor alterar o CPF do funcionário, pois o mesmo está errado.");
            }

            if (!(fValidaCpfs(txtServidorPesquisa.Text) == 1))
            {
                pnlListagem.Visible = false;
                throw new ArgumentException("Favor alterar o CPF do funcionário, pois o mesmo está errado.");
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
                MostrarMensagemDeErro(erro.Message);
                return 0;
            }
        }

        void DestacaCPFInvalidoPesquisa()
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

        void CarregarComboServidor()
        {
            lbxItens.Items.Clear();
            txtServidorPesquisa.Text = string.Empty;
            txtServidorPesquisa.Focus();
            this.txtServidorPesquisa.Attributes.Add("autocomplete", "off");

            //GestorDeServidor GestorDeServidor = new GestorDeServidor();
            GestorDeSolicitacao Solicitacao = new GestorDeSolicitacao();
            ListaResultado = new List<ListaItem>();
            int i = 0;
            //foreach (var r in GestorDeServidor.BuscaServidor())
            foreach (var r in Solicitacao.BuscaSolicitacaoServidoresDist(txtProcesso.Text, -1)) // Listar apenas os servidores presentes no processo pesquisado
                ListaResultado.Add(new ListaItem() { Id = ++i, Nome = string.Format("{0} - {1}", r.CPF, r.Nome), IdServidor = int.Parse(r.IdServidor.ToString()) });

            lbxItens.DataSource = ListaResultado;
            lbxItens.DataValueField = "IdServidor";
            lbxItens.DataBind();
            pnlListagem.Visible = false;
            lblAux.Text = string.Empty;
        }

        protected void txtServidorPesquisa_TextChanged(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            var res = ListaResultado.Where(r => r.Nome.Contains(txtServidorPesquisa.Text.ToUpper())).ToList();
            lbxItens.DataSource = res;
            lbxItens.DataBind();
            pnlListagem.Visible = true;
            DestacaCPFInvalidoPesquisa();
            lbxItens.Focus();
        }

        protected void lbxItens_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtServidorPesquisa.Text = lbxItens.SelectedItem.ToString().ToUpper();
            pnlListagem.Visible = false;
            lblAux.Text = lbxItens.SelectedValue.ToString();
        }

        protected void btnVoltarPesquisaServidor_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            rblRelatorio.SelectedIndex = -1;
            StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
        }

        protected void btnPesquisarServidor_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                ValidarPesquisaServidor();
                lblIdServidor.Text = lbxItens.SelectedValue.ToString();
                StatusAtualDaTela = StatusTela.TL_INSERCAO2;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                DestacaCPFInvalidoPesquisa();
            }

        }

        private void CarregarTelaBuscaServidor()
        {
            CarregarComboServidor();
        }

        #endregion

        #region Tela de Listagem do Beneficiário

        #region Paginação

        void CarregarBarraDePaginacaoServidores(int pg)
        {
            DataTable tab = new DataTable();

            tab.Columns.Add(new DataColumn("Text", typeof(string)));
            tab.Columns.Add(new DataColumn("Value", typeof(string)));

            int num_ini = 0; int num_fim = 10;

            num_ini = (pg / 10);
            if (pg > 9)
            {
                num_ini = num_ini * 10;
                num_fim = num_ini + 10;
            }

            if (grdServidor.PageCount < num_fim)
                num_fim = grdServidor.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }
            rptPagerServidor.DataSource = tab;
            rptPagerServidor.DataBind();
        }

        protected void rptPagerServidor_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int pagina = -1;
            bool atualizar = false;

            LimparMensagemDeErro();
            grdServidor.SelectedIndex = -1;

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = grdServidor.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = grdServidor.PageIndex + 1;
                    atualizar = pagina < grdServidor.PageCount;
                    break;
            }

            if (atualizar)
                grdServidor.PageIndex = pagina;

            VerificarGrid(grdServidor);
            grdServidor.DataSource = ListaSolicitacaoServidor;
            grdServidor.DataBind();
            CarregarBarraDePaginacaoServidores(int.Parse(grdServidor.PageIndex.ToString()));
        }

        #endregion

        void LimparListaServidor()
        {
            grdServidor.SelectedIndex = -1;
            grdServidor.PageIndex = 0;
        }

        protected void BindEmployeeDetails()
        {
            if (ListaSolicitacaoServidor != null && ListaSolicitacaoServidor.Count > 0)
            {
                grdServidor.DataSource = ListaSolicitacaoServidor;
                grdServidor.DataBind();
            }
            else
            {
                int columncount = grdServidor.Rows[0].Cells.Count;
                grdServidor.Rows[0].Cells.Clear();
                grdServidor.Rows[0].Cells.Add(new TableCell());
                grdServidor.Rows[0].Cells[0].ColumnSpan = columncount;
                grdServidor.Rows[0].Cells[0].Text = "Nenhuma Servidor foi encontrado";
            }
        }

        void VerificarGrid(GridView grid)
        {
            foreach (GridViewRow row_grid in grid.Rows)
            {
                int idServidor = Convert.ToInt32(grid.DataKeys[row_grid.RowIndex].Value);

                TextBox txtSetor = (TextBox)row_grid.FindControl("txtSetor");
                if (txtSetor != null)
                    ListaSolicitacaoServidor.Find(x => x.IdServidor.Equals(idServidor)).Setor = txtSetor.Text.ToUpper();

                TextBox txtOrgao = (TextBox)row_grid.FindControl("txtOrgao");
                if (txtOrgao != null)
                    ListaSolicitacaoServidor.Find(x => x.IdServidor.Equals(idServidor)).Orgao = txtOrgao.Text.ToUpper();
            }
        }

        protected void grdServidor_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowIndex >= 0)
                {
                    ListaSolicitacaoServidor lista = ListaSolicitacaoServidor[e.Row.RowIndex + (grdServidor.PageIndex * 10)];

                    if (lista.IdServidor > 0)
                    {
                        e.Row.Cells[1].Text = lista.Nome;
                        TextBox txtSetor = (TextBox)e.Row.FindControl("txtSetor");
                        if (txtSetor != null)
                            txtSetor.Text = lista.Setor;

                        TextBox txtOrgao = (TextBox)e.Row.FindControl("txtOrgao");
                        if (txtOrgao != null)
                            txtOrgao.Text = lista.Email.Contains("sedu") ? "SEDU" : lista.Orgao; //Se tiver sedu no email e do Oragão SEDU
                    }
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaDadosBeneficiario()
        {
            LimparMensagemDeErro();
            txtTarefa.Text = string.Empty;
            GestorDeSolicitacao Solicitacao = new GestorDeSolicitacao();
            switch (StatusAtualDaTela)
            {
                case StatusTela.TL_INSERCAO:
                    ListaSolicitacaoServidor = Solicitacao.BuscaSolicitacaoServidoresDist(txtProcesso.Text, -1);
                    break;
                case StatusTela.TL_INSERCAO2:
                    ListaSolicitacaoServidor = Solicitacao.BuscaSolicitacaoServidoresDist(txtProcesso.Text, int.Parse(lblIdServidor.Text));
                    break;
            }
            btnGerar.Visible = true;
            BindEmployeeDetails();
            CarregarBarraDePaginacaoServidores(int.Parse(grdServidor.PageIndex.ToString()));
        }

        #endregion

        #region Tela do Relatório

        private void ValidaCamposGrid(GridView grid)
        {
            int i;
            for (i = 0; i < ListaSolicitacaoServidor.Count; i++)
            {
                var txtSetor = ListaSolicitacaoServidor[i].Setor.ToUpper();
                if (txtSetor.Trim() == "" || txtSetor == null)
                    throw new ArgumentException("Favor informar o Setor de Todos Servidores.");

                var txtOrgao = ListaSolicitacaoServidor[i].Orgao.ToUpper();
                if (txtOrgao.Trim() == "" || txtOrgao == null)
                    throw new ArgumentException("Favor informar o Orgão de Todos Servidores.");
            }

            if (txtTarefa.Text.Trim() == "") throw new ArgumentException("Favor informar a Tarefa Desenvolvida.");
        }

        private void CarregarRelatorio()
        {
            try
            {
                pnlRelatorio.Visible = false;
                ReportParameter[] parameters = new ReportParameter[11];
                parameters[0] = new ReportParameter("Setor", txtSetorSolicitante.Text);
                parameters[1] = new ReportParameter("Telefone", txtTelefone.Text);
                parameters[2] = new ReportParameter("LocalSaida", txtLocalSaida.Text.ToUpper());
                parameters[3] = new ReportParameter("DataSaida", txtDataSaida.Text);
                parameters[4] = new ReportParameter("HrSaida", txtHrSaida.Text);
                parameters[5] = new ReportParameter("LocalDestino", txtLocalDestino.Text.ToUpper());
                parameters[6] = new ReportParameter("DataChegada", txtDataChegada.Text);
                parameters[7] = new ReportParameter("HrChegada", txtHrChegada.Text);
                parameters[8] = new ReportParameter("Assunto", txtMotivo.Text.ToUpper());
                parameters[9] = new ReportParameter("Tarefa", txtTarefa.Text.ToUpper());
                parameters[10] = new ReportParameter("Processo", txtProcesso.Text);

                this.ReportViewer.LocalReport.SetParameters(parameters);
                ReportDataSource dataSource = new ReportDataSource("dsServidores", ListaSolicitacaoServidor);
                ReportViewer.LocalReport.DataSources.Clear();
                ReportViewer.LocalReport.DataSources.Add(dataSource);
                ReportViewer.LocalReport.Refresh();

                Session["NomeWord"] = "RELATÓRIO DE VIAGEM - " + ListaSolicitacaoServidor[0].Processo.ToString() + " (VIAGEM: " + txtDataSaida.Text.Replace("/", "-").Substring(0, 10) + ").";

                Warning[] warnings;
                string[] streamIds;
                string mimeType = string.Empty;
                string encoding = string.Empty;
                string extension = string.Empty;

                byte[] bytes = ReportViewer.LocalReport.Render("Word", null, out mimeType, out encoding, out extension, out streamIds, out warnings);
                Session["Word"] = bytes;

                Response.ContentType = "application/msword";
                Response.AddHeader("content-disposition", "inline; filename=" + Session["NomeWord"] + extension); //inline abre na pagina ou attachment gera o arquivo Word.
                Response.BinaryWrite((byte[])Session["Word"]);
                Response.Flush(); // download  
                Response.End();

            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnGerar_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                VerificarGrid(grdServidor);
                ValidaCamposGrid(grdServidor);
                CarregarRelatorio();
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion
    }
}