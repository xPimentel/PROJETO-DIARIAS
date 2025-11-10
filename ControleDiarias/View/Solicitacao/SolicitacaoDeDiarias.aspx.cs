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
using System.Transactions;
using System.Web.UI.HtmlControls;

namespace ControleDiarias.View.Solicitacao
{
    public partial class SolicitacaoDeDiarias : System.Web.UI.Page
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
            _status_anterior = _status_atual;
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
                        pnlPesquisaSolicitacao.Visible = true;
                        pnlListaSolicitacao.Visible = false;
                        pnlPesquisaServidor.Visible = false;
                        pnlCadastro.Visible = false;
                        CarregarTelaBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        pnlPesquisaSolicitacao.Visible = false;
                        pnlListaSolicitacao.Visible = true;
                        pnlPesquisaServidor.Visible = false;
                        pnlCadastro.Visible = false;
                        CarregarTelaNavegacao();
                        break;
                    case StatusTela.TL_BUSCA2:
                        pnlPesquisaSolicitacao.Visible = false;
                        pnlListaSolicitacao.Visible = false;
                        pnlPesquisaServidor.Visible = true;
                        pnlCadastro.Visible = false;
                        CarregarTelaBuscaServidor();
                        break;
                    case StatusTela.TL_INSERCAO:
                    case StatusTela.TL_EDICAO:
                        pnlPesquisaSolicitacao.Visible = false;
                        pnlListaSolicitacao.Visible = false;
                        pnlPesquisaServidor.Visible = false;
                        pnlCadastro.Visible = true;
                        CarregarTelaInsercaoEdicao();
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

        private List<ServidorDiaria> listaServidorDiaria
        {
            get
            {
                return (List<ServidorDiaria>)Session["listaServidorDiaria"];
            }
            set
            {
                Session["listaServidorDiaria"] = value;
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
                FiltroSolicitacao.CarregarCombos();

                ReportViewer.LocalReport.Dispose();
                ReportViewer.LocalReport.Refresh();
                pnlRelatorio.Visible = false;
                listaSolicitacaoGlobal = null;
                txtQtd.Text = "0";
                StatusAtualDaTela = StatusTela.TL_BUSCA;
            }            
        }

        #endregion

        #region Tela de Busca de Solicitações

        protected void ddlOrigemVerbaDiaria_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.txtQtd_TextChanged(sender, e);
            this.Acrescimo(int.Parse(ddlTipoDiariaCad.SelectedValue.ToString()));
        }

        protected void FiltroSolicitacao_Texto(object sender, EventArgs e)
        {
            //btnPesquisarSolicitacao.Enabled = true;
            LimparMensagemDeErro();
        }

        protected void btnPesquisarSolicitacao_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                FiltroSolicitacao.ValidarPesquisa();

                //Limpa Grid de Diária
                grdSolicitacao.SelectedIndex = -1;
                grdSolicitacao.DataSource = null;
                lblTitulo.Text = "Listagem de Solicitações";
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                FiltroSolicitacao.CarregarCombos();
            }
        }

        protected void btnInserirNovaSolicitacao_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();

                //Verifica se o cadastro do usuário esta incompleto, faltando o Departamento (AD incompleto, corrigir cadastro no AD) 
                //if (string.IsNullOrEmpty(lblDepartamento.Text))
                //    throw new ArgumentException("O Cadastro do usuário esta incompleto (sem o Departamento). Favor solicitar a GEOFI alteração no cadastro do usuário na GTI/SEDU.");

                lblTitulo.Text = "Cadastro da Solicitação de Diária";
                StatusAtualDaTela = StatusTela.TL_BUSCA2;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                StatusAtualDaTela = StatusTela.TL_BUSCA;
            }
        }

        void CarregarTelaBusca()
        {
            try
            {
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
                    lblTitulo.Text = "Pesquisa de Solicitações";
                    FiltroSolicitacao.LimparCamposTelaBusca(true);
                    FiltroSolicitacao.LimparSelecao(false);

                    //Limpa Grid de Diária
                    grdSolicitacao.SelectedIndex = -1;
                    grdSolicitacao.DataSource = null;
                }
                //btnPesquisarSolicitacao.Enabled = false;
                FiltroSolicitacao.CarregarCombos();
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        #region Tela de Busca do Servidor

        #region Solicitação de Servidor com Pendência

        protected void BoxConfirmarSolicitacao_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                lblTitulo.Text = "Cadastro da Solicitação de Diária";
                StatusAtualDaTela = StatusTela.TL_INSERCAO;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        public void LimparCamposTelaBusca(bool value)
        {
            txtServidorPesquisa.Text = string.Empty;

            if (value)
            {
                lbxItens.Items.Clear();
                lbxItens.SelectedIndex = -1;
            }
            else
            {
                lbxItens.SelectedIndex = -1;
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

        void ValidarPesquisa()
        {
            //if (string.IsNullOrEmpty(lblAux.Text))
            //    throw new ArgumentException("Favor selecionar um servidor.");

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

        void CarregarComboServidor()
        {
            lbxItens.Items.Clear();
            txtServidorPesquisa.Text = string.Empty;
            txtServidorPesquisa.Focus();
            this.txtServidorPesquisa.Attributes.Add("autocomplete", "off");

            GestorDeServidor GestorDeServidor = new GestorDeServidor();
            ListaResultado = new List<ListaItem>();
            int i = 0;
            foreach (var r in GestorDeServidor.BuscaServidor())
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

        bool ValidarJaPrestouConta15d(int codigoServidor) //(Alterado para 15 Dias conforme RedMine #477)
        {
            GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
            listaServidorDiaria = ServidorDiaria.BuscaPorServidorEmAbertoMaisQ15Dias(codigoServidor);

            if (listaServidorDiaria.Count > 0)
            {
                string lsProcesso = listaServidorDiaria[0].Diaria.Processo;
                if (lsProcesso != "")
                    throw new ArgumentException("Existe diária pendente de prestação de contas para este servidor no processo Nº " + lsProcesso + ". Orientamos regularizar a prestação de contas para realização de nova solicitação de diária.");
                //BoxConfirmarSolicitacao.ExibirMensagem("Existe diária pendente de prestação de contas para este servidor no processo Nº " + lsProcesso + ". Orientamos regularizar a prestação de contas para que ocorra o pagamento desta solicitação. DESEJA CONTINUAR?");
                return false; // Existe pendência de prestação de contas
            }
            else
                return true;// Não existe pendência de prestação de contas
        }

        protected void btnVoltarPesquisaServidor_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            btnInserirNovaSolicitacao.Visible = true;
            LimparCamposTelaBusca(true);
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                ValidarPesquisa();

                // Valida na Inserção de uma nova Diária se o Servidor tem prestação de conta para fazer há mais de 15 dias
                if (ValidarJaPrestouConta15d(int.Parse(lbxItens.SelectedValue))) //(Alterado para 15 Dias conforme RedMine #477)
                {
                    // Servidor não tem pendência de Prestação de Conta ai o sistema segue para Tela de Cadastro de Solicitação
                    lblTitulo.Text = "Cadastro da Solicitação de Diária";
                    StatusAtualDaTela = StatusTela.TL_INSERCAO;
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                DestacaCPFInvalidoPesquisa();
            }
        }

        private void CarregarTelaBuscaServidor()
        {
            btnInserirNovaSolicitacao.Visible = false;
            CarregarComboServidor();
        }

        #endregion

        #region Tela do Relatório de Prestação de Conta - PDF

        void CarregarRelatorio()
        {
            try
            {
                pnlRelatorio.Visible = false;
                GestorDeSolicitacao SolicitacaoDiaria = new GestorDeSolicitacao();
                var Solicitacao = SolicitacaoDiaria.RelatorioSolicitacao(int.Parse(lblIdSolicitacao.Text));

                ReportDataSource dataSource = new ReportDataSource("dsDiaria", Solicitacao);
                ReportViewer.LocalReport.DataSources.Clear();
                ReportViewer.LocalReport.DataSources.Add(dataSource);
                ReportViewer.LocalReport.Refresh();

                Session["NomePDF"] = "SOLICITAÇÃO DE DIÁRIA - " + Solicitacao[0].NomeServidor.ToString() + " (VIAGEM: " + Solicitacao[0].DataViagem.ToString().Replace("/", "-").Substring(0, 10) + ").pdf";

                Warning[] warnings;
                string[] streamIds;
                string mimeType = string.Empty;
                string encoding = string.Empty;
                string extension = string.Empty;

                int tela_height = 600;// 700;
                int tela_width = 660; // 760;

                // Chama a pagina PDF para geração do relatório
                byte[] bytes = ReportViewer.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamIds, out warnings);
                Session["PDF"] = bytes;
                StringBuilder sbPDF = new System.Text.StringBuilder();
                //sbPDF.Append("window.open('PDF.aspx','',");
                //sbPDF.Append("'toolbar=0,menubar=0,resizable=yes')");

                sbPDF.Append(string.Format("var Mtop = (screen.height/2)-({0}/2);", tela_height));
                sbPDF.Append(string.Format("var Mleft = (screen.width/2)-({0}/2);", tela_width));
                sbPDF.Append(string.Format("window.open( 'PDF.aspx', null, 'height={0}, width={1},", tela_height, tela_width));
                sbPDF.Append(" status=yes, toolbar=no, scrollbars=yes, menubar=no, location=no, top=\'+Mtop+\', left=\'+Mleft+\'' );");
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "winOpen", sbPDF.ToString(), true);
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        #region Tela de Listagem de Solicitações

        #region Paginação

        void CarregarBarraDePaginacaoSolicitacao(int pg)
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

            if (grdSolicitacao.PageCount < num_fim)
                num_fim = grdSolicitacao.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }
            rptPagerSolicitacao.DataSource = tab;
            rptPagerSolicitacao.DataBind();
        }

        protected void rptPagerSolicitacao_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int pagina = -1;
            bool atualizar = false;

            LimparMensagemDeErro();
            grdSolicitacao.SelectedIndex = -1;

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = grdSolicitacao.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = grdSolicitacao.PageIndex + 1;
                    atualizar = pagina < grdSolicitacao.PageCount;
                    break;
            }

            if (atualizar)
                grdSolicitacao.PageIndex = pagina;

            grdSolicitacao.DataSource = listaSolicitacaoGlobal;
            grdSolicitacao.DataBind();
            CarregarBarraDePaginacaoSolicitacao(int.Parse(grdSolicitacao.PageIndex.ToString()));
        }

        #endregion

        #region Excluir

        protected void BoxConfirmarExclusaoSolicitacao_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                GestorDeSolicitacao Solicitacao = new GestorDeSolicitacao();

                GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();
                var Usuario = GestorDeUsuario.BuscaUsuario(int.Parse(lblIdUsuario.Text));

                GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                LogTransacao novaTransacao = new LogTransacao();

                if (cbxExcluirTodos.Checked)
                {
                    foreach (SolicitacaoDiaria item in Solicitacao.BuscaSolicitacaoSetor(Usuario.Departamento.ToString())) // Loop para ler todos as Solicitações do Setor do Usuário.
                    {
                        try
                        {
                            Solicitacao.Excluir(item); // Exclui todas as Solicitações.

                            //Gera log
                            RegistroSolicitacao registro = new RegistroSolicitacao();
                            registro = Master.ObterValues<SolicitacaoDiaria>(item);

                            novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                            novaTransacao.Transacao = "Exclusão";
                            novaTransacao.Tabela = "SolicitacaoDiaria";
                            novaTransacao.Pagina = Request.Url.ToString();
                            novaTransacao.IdSolicitacao = item.IdSolicitacao;
                            novaTransacao.IdServidor = item.IdServidor;
                            novaTransacao.Registro = Master.ObterRegistro<SolicitacaoDiaria>(item);
                            novaTransacao.DataViagem = registro.DataViagem;
                            novaTransacao.DataChegada = registro.DataChegada;
                            novaTransacao.DataAtualizacao = registro.DataAtualizacao;
                            novaTransacao.DataCriacao = registro.DataCriacao;
                            novaTransacao.ValoresColunas = registro.Registro;
                            novaTransacao.DataTransacao = DateTime.Now;
                            GestorDeLogTransacao.Inserir(novaTransacao);
                        }
                        catch
                        { }
                    }
                }
                else
                {
                    SolicitacaoDiaria apagaSolicitacao = Solicitacao.BuscaSolicitacaoId(int.Parse(lblIdSolicitacao.Text));
                    if (apagaSolicitacao != null)
                    {
                        Solicitacao.Excluir(apagaSolicitacao); // Excluir a Solicitação.
                        listaSolicitacaoGlobal.Remove(apagaSolicitacao);

                        //Gera log
                        RegistroSolicitacao registro = new RegistroSolicitacao();
                        registro = Master.ObterValues<SolicitacaoDiaria>(apagaSolicitacao);

                        novaTransacao = new LogTransacao();
                        novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                        novaTransacao.Transacao = "Exclusão";
                        novaTransacao.Tabela = "SolicitacaoDiaria";
                        novaTransacao.Pagina = Request.Url.ToString();
                        novaTransacao.IdSolicitacao = apagaSolicitacao.IdSolicitacao;
                        novaTransacao.IdServidor = apagaSolicitacao.IdServidor;
                        novaTransacao.Registro = Master.ObterRegistro<SolicitacaoDiaria>(apagaSolicitacao);
                        novaTransacao.DataViagem = registro.DataViagem;
                        novaTransacao.DataChegada = registro.DataChegada;
                        novaTransacao.DataAtualizacao = registro.DataAtualizacao;
                        novaTransacao.DataCriacao = registro.DataCriacao;
                        novaTransacao.ValoresColunas = registro.Registro;
                        novaTransacao.DataTransacao = DateTime.Now;
                        GestorDeLogTransacao.Inserir(novaTransacao);
                    }
                    else
                    {
                        throw new ArgumentException("A Solicitação Não pode ser Excluído");
                    }
                }
                listaSolicitacaoGlobal = Solicitacao.BuscaSolicitacaoSetor(Usuario.Departamento.ToString());
                BindEmployeeDetails();
                lblIdSolicitacao.Text = string.Empty;
                cbxExcluirTodos.Checked = false;
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
                MostrarMensagemDeSucesso("Exclusão da Solicitação(s) foi efetuada com sucesso.");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        protected void BindEmployeeDetails()
        {
            if (listaSolicitacaoGlobal != null && listaSolicitacaoGlobal.Count > 0)
            {
                grdSolicitacao.DataSource = listaSolicitacaoGlobal;
                grdSolicitacao.DataBind();
            }
            else
            {
                listaSolicitacaoGlobal = new List<SolicitacaoDiaria>();
                listaSolicitacaoGlobal.Add(new SolicitacaoDiaria());
                listaSolicitacaoGlobal[0].IdSolicitacao = -1;
                grdSolicitacao.DataSource = listaSolicitacaoGlobal;
                grdSolicitacao.DataBind();

                int columncount = grdSolicitacao.Rows[0].Cells.Count;
                grdSolicitacao.Rows[0].Cells.Clear();
                grdSolicitacao.Rows[0].Cells.Add(new TableCell());
                grdSolicitacao.Rows[0].Cells[0].ColumnSpan = columncount;
                grdSolicitacao.Rows[0].Cells[0].Text = "Nenhuma Solicitação cadastrada";
            }
        }

        protected void grdSolicitacao_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowIndex >= 0)
                {
                    SolicitacaoDiaria autorizacao = listaSolicitacaoGlobal[e.Row.RowIndex + (grdSolicitacao.PageIndex * 10)];

                    if (autorizacao.Servidor != null)
                    {
                        e.Row.Cells[2].Text = autorizacao.Servidor.CPF + ' ' + autorizacao.Servidor.Nome;
                        e.Row.Cells[3].Text = autorizacao.Destino;
                        e.Row.Cells[4].Text = String.Format("{0:dd/MM/yyyy}", autorizacao.DataViagem);
                        e.Row.Cells[5].Text = String.Format("{0:dd/MM/yyyy}", autorizacao.DataChegada);
                        e.Row.Cells[6].Text = autorizacao.Processo == null ? "Em Aberto" : autorizacao.Processo;
                    }
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnEditarSolicitacao_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                int codigoSolicitacao = grdSolicitacao.SelectedIndex >= 0 ? int.Parse(grdSolicitacao.DataKeys[grdSolicitacao.SelectedIndex].Value.ToString()) : -1;

                if (codigoSolicitacao < 0)
                    throw new ArgumentException("Favor selecionar a Solicitação para a edição.");

                GestorDeSolicitacao Solicitacao = new GestorDeSolicitacao();
                SolicitacaoDiaria editarSolicitacao = Solicitacao.BuscaSolicitacaoId(codigoSolicitacao);

                lblIdSolicitacao.Text = editarSolicitacao.IdSolicitacao.ToString();
                lblIdServidor.Text = editarSolicitacao.IdServidor.ToString();

                StatusAtualDaTela = StatusTela.TL_EDICAO;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnExcluirSolicitacao_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                if (cbxExcluirTodos.Checked)
                {
                    BoxConfirmarExclusaoSolicitacao.ExibirMensagem("Tem certeza que deseja excluir Todas Solicitações?");
                }
                else
                {
                    int codigoSolicitacao = grdSolicitacao.SelectedIndex >= 0 ? int.Parse(grdSolicitacao.DataKeys[grdSolicitacao.SelectedIndex].Value.ToString()) : -1;

                    if (codigoSolicitacao < 0)
                        throw new ArgumentException("Favor selecione uma Solicitação.");

                    //Abrir uma janela em popup solicitando confirmacao:
                    BoxConfirmarExclusaoSolicitacao.ExibirMensagem("Se a Solicitação foi entranhada em um Processo o Cancelamento deve ser solicitado ao GEOFI.<br/>Tem certeza que deseja Excluir esta Solicitação?");
                    lblIdSolicitacao.Text = codigoSolicitacao.ToString();
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnVoltarPesquisaSolicitacao_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        protected void btnPDF_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                int codigoSolicitacao = grdSolicitacao.SelectedIndex >= 0 ? int.Parse(grdSolicitacao.DataKeys[grdSolicitacao.SelectedIndex].Value.ToString()) : -1;

                if (codigoSolicitacao < 0)
                    throw new ArgumentException("Favor selecionar a Solicitação para gerar o arquivo PDF.");

                lblIdSolicitacao.Text = codigoSolicitacao.ToString();

                CarregarRelatorio(); // Gera arquivo PDF
                grdSolicitacao.SelectedIndex = -1;
                grdSolicitacao.PageIndex = 0;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaNavegacao()
        {
            try
            {
                btnInserirNovaSolicitacao.Visible = true;
                grdSolicitacao.SelectedIndex = -1;
                grdSolicitacao.PageIndex = 0;

                GestorDeSolicitacao GestorDeSolicitacao = new GestorDeSolicitacao();

                listaSolicitacaoGlobal = GestorDeSolicitacao.BuscaSolicitacao(lblDepartamento.Text, FiltroSolicitacao.Opcao, FiltroSolicitacao.IdServidor, DateTime.Parse(FiltroSolicitacao.DataInicial), DateTime.Parse(FiltroSolicitacao.DataFinal));

                //switch (FiltroSolicitacao.rblFiltroSelecionado)
                //{
                //    case 1:
                //        //Opção
                //        if (FiltroSolicitacao.dllOpcao > 0)
                //            listaSolicitacaoGlobal = GestorDeSolicitacao.BuscaSolicitacaoEmAberto(lblDepartamento.Text, FiltroSolicitacao.Opcao);
                //        break;
                //    case 2:
                //        //CPF Servidor
                //        if (FiltroSolicitacao.dllCPFServidorSelecionado > 0)
                //            listaSolicitacaoGlobal = GestorDeSolicitacao.BuscaSolicitacaoServidor(lblDepartamento.Text, FiltroSolicitacao.IdServidor);
                //        break;
                //    //case 3:
                //    //    //Data Viagem
                //    //    if (FiltroSolicitacao.DataViagemPesquisa != "" && FiltroSolicitacao.DataViagemPesquisa != "__/__/____")
                //    //        listaSolicitacaoGlobal = GestorDeSolicitacao.BuscaSolicitacaoDtSaida(lblDepartamento.Text, DateTime.Parse(FiltroSolicitacao.DataViagemPesquisa));
                //    //    break;
                //    //case 4:
                //    //    //Data Retorno
                //    //    if (FiltroSolicitacao.DataRetornoPesquisa != "" && FiltroSolicitacao.DataRetornoPesquisa != "__/__/____")
                //    //        listaSolicitacaoGlobal = GestorDeSolicitacao.BuscaSolicitacaoDtChegada(lblDepartamento.Text, DateTime.Parse(FiltroSolicitacao.DataRetornoPesquisa));
                //    //    break;
                //    default:
                //        //Todas
                //        listaSolicitacaoGlobal = GestorDeSolicitacao.BuscaSolicitacaoSetor(lblDepartamento.Text);
                //        break;
                //}
                cbxExcluirTodos.Visible = false; //listaSolicitacaoGlobal != null && listaSolicitacaoGlobal.Count > 0;
                btnEditarSolicitacao.Visible = listaSolicitacaoGlobal != null && listaSolicitacaoGlobal.Count > 0;
                btnExcluirSolicitacao.Visible = listaSolicitacaoGlobal != null && listaSolicitacaoGlobal.Count > 0;
                btnPDF.Visible = listaSolicitacaoGlobal != null && listaSolicitacaoGlobal.Count > 0;
                BindEmployeeDetails();
                grdSolicitacao.Columns[6].Visible = true;//lblDepartamento.Text == "";  // Se for administrador ver a coluna de processo
                //lblTituloGrid.Text = lblDepartamento.Text == "" ? "Listagem de Solicitações" : lblTituloGrid.Text;
                lblTituloGrid.Text = FiltroSolicitacao.dllOpcao == 2 ? "Listagem de Solicitações com Processo Vinculado" : FiltroSolicitacao.dllOpcao == 1 ? "Listagem de Solicitações Em Aberto" : lblTituloGrid.Text;
                if (lblDepartamento.Text != "" && FiltroSolicitacao.dllOpcao == 2)// Se não for usuário AMD não pode editar solicitações nem excluir solicitações de processo já vinculadas
                {
                    btnEditarSolicitacao.Visible = false;
                    cbxExcluirTodos.Visible = false;
                    btnExcluirSolicitacao.Visible = false;
                }
                CarregarBarraDePaginacaoSolicitacao(int.Parse(grdSolicitacao.PageIndex.ToString()));
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        #region Tela de Inserção/Edição do Servidor

        void ValidarConflitoData(int codigoServidor, int codigoSolicitacao, DateTime dataViagem, int HoraViagem, DateTime dataRetorno, int HoraRetorno)
        {
            // Validação de conflito nas datas da Solicitação
            if (dataViagem >= DateTime.Parse("2014-08-01")) // Data em que todas gerências já estavam solicitando diárias online
            {
                //Verifica se tem conflito de data entre as Solicitações
                GestorDeSolicitacao SolicitacaoDiaria = new GestorDeSolicitacao();
                var listaConflitoData = SolicitacaoDiaria.BuscaServidorConflitoDtSolicitacao(codigoServidor, codigoSolicitacao, dataViagem, dataRetorno);
                if (listaConflitoData.Count > 0)
                {
                    int i = 0;
                    foreach (SolicitacaoDiaria p in listaConflitoData)
                    {
                        //Verifica as Datas limites com a hora
                        if ((listaConflitoData[i].DataViagem == dataRetorno && int.Parse(listaConflitoData[i].HoraViagem.Substring(0, 2).ToString()) > HoraRetorno) ||
                            (listaConflitoData[i].DataChegada == dataViagem && int.Parse(listaConflitoData[i].HoraChegada.Substring(0, 2).ToString()) < HoraViagem))
                        { }
                        else
                            throw new ArgumentException("Servidor já está cadastrado em uma solicitação no período de " + listaConflitoData[i].DataViagem.ToString().Substring(0, 10) + " " + listaConflitoData[i].HoraViagem.Substring(0, 2).ToString() + "h a " + listaConflitoData[i].DataChegada.ToString().Substring(0, 10) + " " + listaConflitoData[i].HoraChegada.Substring(0, 2).ToString() + "h.");
                        i++;
                    }
                }
            }
            else
            {
                //Verifica se tem conflito de data entre as Diárias dos Processos
                GestorDeDiaria ServidorDiaria = new GestorDeDiaria();
                var listaConflitoDiaria = ServidorDiaria.BuscaServidorConflitoDtDiaria(codigoServidor, codigoSolicitacao, dataViagem, dataRetorno); //int.Parse(lblServidorDiaria.Text)

                if (listaConflitoDiaria != null)
                {
                    string lsProcesso = listaConflitoDiaria.Diaria.Processo;
                    throw new ArgumentException("Servidor já está cadastrado em uma diária no período da viagem. Processo Nº " + lsProcesso);
                }
            }
        }

        public string RemoverAcentos(string input)
        {
            if (string.IsNullOrEmpty(input))
                return "";
            else
            {
                byte[] bytes = System.Text.Encoding.GetEncoding("iso-8859-8").GetBytes(input);
                return System.Text.Encoding.UTF8.GetString(bytes);
            }
        }       // Remove acento

        public static bool ValidarEmail(string Valor)
        {
            if (string.IsNullOrEmpty(Valor))
            {
                return true;
            }
            bool Valido = false;
            Regex regEx = new Regex(@"^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z][a-zA-Z\.]*[a-zA-Z]$", RegexOptions.IgnoreCase);
            Valido = regEx.IsMatch(Valor.Replace('-', 'a').Replace('_', 'a').ToString());
            return Valido;
        }    // Validar Email

        void LimparCamposEditarInserirSolicitacao()
        {
            txtNomeServidor.Text = string.Empty;
            txtMatricula.Text = string.Empty;
            txtCargo.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtBanco.Text = string.Empty;
            txtAgencia.Text = string.Empty;
            txtConta.Text = string.Empty;

            txtDestino.Text = string.Empty;
            txtMotivo.Text = string.Empty;
            txtDataSaida.Text = string.Empty;
            txtHrSaida.Text = string.Empty;
            txtDataChegada.Text = string.Empty;
            txtHrChegada.Text = string.Empty;
            //txtQtd.Text = "0";
            txtValor.Text = string.Empty;
            txtValorAlterado.Text = string.Empty;

            ckFora.Checked = false;
            //ckDentro.Checked = false;
            ckCusto20.Checked = false;

            OutrosCargos.Visible = false;
            ckFora.Visible = false;
            //ckDentro.Visible = false;
            ckCusto20.Visible = false;

            txtDevolucao.Text = string.Empty;
            MotivoDevolucao.Text = string.Empty;
            DataDevolucao.Text = string.Empty;

            ckUnidade.Checked = true;
            zeraCentroCusto();

            txtCodigoCentroCustos.Text = string.Empty;
            txtNomeCentroCustos.Text = string.Empty;
            txtCodigoSIARHES.Text = string.Empty;

            ddlSubsecretaria.Items.Clear();

            ddlSubsecretaria.Items.Clear();
            ddlSubsecretaria.Items.Add(new ListItem("SELECIONE UMA SUBSECRETARIA", "0"));
            ddlSubsecretaria.SelectedIndex = -1;


        }

        bool CarregarCampos(Servidor LocalizaServidor, bool Entrar)
        {
            txtNomeServidor.Text = LocalizaServidor.CPF + " - " + LocalizaServidor.Nome;
            txtMatricula.Text = LocalizaServidor.Matricula;
            txtEmail.Text = LocalizaServidor.Email;

            ListItem itemCargo = ddlCargoCad.Items.FindByText(LocalizaServidor.Cargo);
            if (Entrar)
            {
                //Drop com os Cargos.

                if (string.IsNullOrEmpty(LocalizaServidor.Cargo))
                    ddlCargoCad.SelectedIndex = 0;
                else
                {

                    if (itemCargo != null)
                        ddlCargoCad.SelectedIndex = ddlCargoCad.Items.IndexOf(itemCargo);
                    else
                    {
                        itemCargo = ddlCargoCad.Items.FindByText("DEMAIS CARGOS");
                        ddlCargoCad.SelectedIndex = ddlCargoCad.Items.IndexOf(itemCargo);
                        txtCargo.Text = LocalizaServidor.Cargo;
                        OutrosCargos.Visible = true;
                    }
                }

                txtBanco.Text = LocalizaServidor.Banco;
                txtAgencia.Text = LocalizaServidor.Agencia;
                txtConta.Text = LocalizaServidor.Conta;
            }

            //if (itemCargo != null)
            //    txtCargo.Text = LocalizaServidor.Cargo;

            if (string.IsNullOrEmpty(txtMatricula.Text))
                this.txtMatricula.Focus();
            //else
            //    if (ddlCargoCad.SelectedIndex < 1)
            //    this.ddlCargoCad.Focus();
            else
                    if (string.IsNullOrEmpty(txtEmail.Text))
                this.txtEmail.Focus();
            else
                        if (string.IsNullOrEmpty(txtBanco.Text))
                this.txtBanco.Focus();
            else
                            if (string.IsNullOrEmpty(txtAgencia.Text))
                this.txtAgencia.Focus();
            else
                                if (string.IsNullOrEmpty(txtConta.Text))
                this.txtConta.Focus();
            else
                return true;
            return false;
        }

        bool AtualizarCamposServidor(Servidor Servidor)
        {
            if (txtMatricula.Text.Equals(Servidor.Matricula))
                if (ddlCargoCad.SelectedValue.Equals(Servidor.Cargo))
                    //if (txtCargo.Text.Equals(Servidor.Cargo))
                    if (txtEmail.Text.Equals(Servidor.Email))
                        if (txtBanco.Text.Equals(Servidor.Banco))
                            if (txtAgencia.Text.Equals(Servidor.Agencia.ToString()))
                                if (txtConta.Text.Equals(Servidor.Conta))
                                    return false;
            return true;
        }

        void ValidarCamposSolicitacao(bool Entrar)
        {
            if (string.IsNullOrEmpty(txtMatricula.Text))
                throw new ArgumentException("Informe o Número da Matrícula do Servidor.");

            if (txtMatricula.Text.Replace(" ", "").Length > 10)
                throw new ArgumentException("A Matrícula do Servidor possui um número superior de caracteres permitidos.");

            if (int.Parse(ddlCargoCad.SelectedValue) < 1)
                throw new ArgumentException("Informe o Cargo do Servidor.");

            //if (OutrosCargos.Visible && string.IsNullOrEmpty(txtCargo.Text))
            //    throw new ArgumentException("Informe a Descrição do Cargo do Servidor.");

            if (OutrosCargos.Visible)
                if (string.IsNullOrEmpty(txtCargo.Text))
                    throw new ArgumentException("Informe a Descrição do Cargo do Servidor.");
                else
                    if (txtCargo.Text.Contains("SUBSECRET"))
                    throw new ArgumentException("Selecione a Opção " + txtCargo.Text.ToUpper() + " no Campo Cargo.");

            if (string.IsNullOrEmpty(txtEmail.Text))
                throw new ArgumentException("Informe o Email do Servidor.");

            if (ValidarEmail(txtEmail.Text) == false)
                throw new ArgumentException("Email com formato incorreto!");

            if (string.IsNullOrEmpty(txtBanco.Text))
                throw new ArgumentException("Informe o Banco do Servidor.");

            if (string.IsNullOrEmpty(txtAgencia.Text))
                throw new ArgumentException("Informe o Agência do Servidor.");

            if (string.IsNullOrEmpty(txtConta.Text))
                throw new ArgumentException("Informe o Conta do Servidor.");

            if (string.IsNullOrEmpty(txtDestino.Text))
                throw new ArgumentException("Informe o Destino da Viagem da Solicitação.");

            if (string.IsNullOrEmpty(txtMotivo.Text))
                throw new ArgumentException("Informe o Motivo do Deslocamento da Solicitação.");

            if (txtMotivo.Text.Length > 610)
                throw new ArgumentException("O Campo Motivo do Deslocamento da Solicitação Ultrapassou o Limite de Caracteres.");

            if (string.IsNullOrEmpty(txtDataSaida.Text) || txtDataSaida.Text == "__/__/____")
                throw new ArgumentException("Informe a Data de Saída da Solicitação.");

            if (string.IsNullOrEmpty(txtHrSaida.Text) || txtHrSaida.Text == "__:__")
                throw new ArgumentException("Informe o Horário de Saída da Solicitação.");

            if (string.IsNullOrEmpty(txtDataChegada.Text) || txtDataChegada.Text == "__/__/____")
                throw new ArgumentException("Informe a Data de Chegada da Solicitação.");

            if (string.IsNullOrEmpty(txtHrChegada.Text) || txtHrChegada.Text == "__:__")
                throw new ArgumentException("Informe o Horário de Chegada da Solicitação.");

            DateTime resultado = DateTime.MinValue;
            if ((!DateTime.TryParse(txtDataChegada.Text, out resultado)) || (!DateTime.TryParse(txtDataSaida.Text, out resultado))) throw new ArgumentException("Data inválida.");

            DateTime DataSaida = DateTime.Parse(txtDataSaida.Text);
            DateTime DataChegada = DateTime.Parse(txtDataChegada.Text);

            if (DataSaida == DataChegada && (int.Parse(txtHrChegada.Text.Substring(0, 2)) < int.Parse(txtHrSaida.Text.Substring(0, 2))))
                throw new ArgumentException("A Hora de Saída superior a Hora de Chegada.");

            if (DataChegada < DataSaida)
                throw new ArgumentException("A Data de Chegada não deve ser anterior a Data de Saída.");

            if (int.Parse(ddlTipoDeslocamentoCad.SelectedValue) < 1)
                throw new ArgumentException("Informe o Local da Viagem.");

            //float resultado;

            //if (!float.TryParse(txtQtd.Text, out resultado))
            //    throw new ArgumentException("Informe um Valor Númerico na Quantidade de Dias da Solicitação.");

            int totalDias = DataChegada.Subtract(DataSaida).Days + 1;

            if (totalDias < double.Parse(txtQtd.Text.Replace(".", ",")))
                throw new ArgumentException("A Quantidade de Dias é Maior que o período de viagem da Solicitação.");

            //if (double.Parse(txtQtd.Text) <= 0.5 && ckDentro.Checked)
            //    throw new ArgumentException(" Não tem acrescimo de 30% para Diária menor que 1 dia.");

            //checa se o valor de devolução é maior que o valor da solicitação
            double valor = CampoToDouble(txtValor.Text);
            double devolucao = CampoToDouble(txtDevolucao.Text);
            if (devolucao > valor)
                throw new ArgumentException("O valor de devolução é maior que o valor da solicitação.");
            // se algum dos campos está preenchido
            if ((!string.IsNullOrEmpty(txtDevolucao.Text)) || (!string.IsNullOrEmpty(MotivoDevolucao.Text)) || (!((string.IsNullOrEmpty(DataDevolucao.Text)) || (DataDevolucao.Text.Equals("__/__/____")))))
            {
                //se ao menos um dos campos não está preenchido
                if ((string.IsNullOrEmpty(txtDevolucao.Text)) || (string.IsNullOrEmpty(MotivoDevolucao.Text)) || ((string.IsNullOrEmpty(DataDevolucao.Text)) || (DataDevolucao.Text.Equals("__/__/____"))))
                {
                    throw new ArgumentException("Se houver devolução a ser registrada, os campos de Valor, Motivo da Devolução e Data da Devolução devem ser preenchidos.");
                }

            }

            if ((!ckUnidade.Checked) && (string.IsNullOrEmpty(ckCentroCusto.SelectedValue)))
                throw new ArgumentException("Informe o Centro de Custo");

            if (Entrar) // Não entra quando for validação para o calculo da diária
            {
                if (string.IsNullOrEmpty(txtValor.Text))
                    throw new ArgumentException("Informe o Valor da Diária da Solicitação.");

                if (ddlSubsecretaria.SelectedItem.Text == "SELECIONE UMA SUBSECRETARIA")
                    throw new ArgumentException("Favor selecionar uma Subsecretaria");

                if (txtQtd.Text == "0")
                    throw new ArgumentException("Período informado é inferior a 6 horas.");


                /* --------------------- Validação do Decreto Nº 3328-R, DE 17 DE JUNHO DE 2013 ---------------------
                              Art. 10. A concessão de diárias por servidor não extrapolará o período máximo
                              de 15 dias consecutivos e fica limitada ao máximo de 15 diárias(dias) por mês.          */

                if (double.Parse(txtQtd.Text.Replace(".", ",")) > 15)
                    throw new ArgumentException("O Período da Viagem informado é superior a 15 dias consecutivos.");

                int idsolicitacao = 0;

                // Regra para que na edição do idsolicitacao em questão seje ignorado na consulta
                if (StatusAtualDaTela == StatusTela.TL_EDICAO)
                    idsolicitacao = int.Parse(lblIdSolicitacao.Text);

                GestorDeDiaria diaria = new GestorDeDiaria();

                CultureInfo culture = new CultureInfo("pt-BR");
                DateTimeFormatInfo dtfi = culture.DateTimeFormat;
                string mes = culture.TextInfo.ToTitleCase(dtfi.GetMonthName(DataSaida.Month));

                int qtdDiaria = diaria.BuscaQtdDiariaMesServidor(int.Parse(lblIdServidor.Text), DataSaida.Month, DataSaida.Year, 0, idsolicitacao);
                if (qtdDiaria + double.Parse(txtQtd.Text.Replace(".", ",")) > 15)
                    throw new ArgumentException("O Servidor já possui o número máximo de 15 Diárias/Solicitações no Mês de " + mes + " para o Período da Viagem.");

                if (DataSaida.Month != DataChegada.Month)
                {
                    qtdDiaria = diaria.BuscaQtdDiariaMesServidor(int.Parse(lblIdServidor.Text), DataChegada.Month, DataChegada.Year, 0, idsolicitacao);
                    if (qtdDiaria + double.Parse(txtQtd.Text.Replace(".", ",")) > 15)
                        throw new ArgumentException("O Servidor já possui o número máximo de 15 Diárias/Solicitações no Mês de" + mes + " para o Período da Viagem.");
                }

                int qtd = 16 - totalDias;
                int i = 0;

                // Verifica a Data de Saida
                while (++i <= qtd)
                {
                    if (diaria.BuscaDiariaPorDataViagem(int.Parse(lblIdServidor.Text), DataSaida.AddDays(-i), idsolicitacao))
                    {
                        i = 0;
                        break;
                    }
                }
                if (i > 0)
                    throw new ArgumentException("O Período da Viagem informado é superior a 15 Diárias/Solicitações consecutivas.");

                i = 0;
                // Verifica a Data de Chegada
                while (++i <= qtd)
                {
                    if (diaria.BuscaDiariaPorDataChegada(int.Parse(lblIdServidor.Text), DataChegada.AddDays(i), idsolicitacao))
                    {
                        i = 0;
                        break;
                    }
                }

                if (i > 0)
                    throw new ArgumentException("O Período da Viagem informado é superior a 15 Diárias/Solicitações consecutivas.");

            }
        }

        bool ValidarCamposCalcQtdDiaria()
        {
            bool value = true;

            DateTime DataSaida = DateTime.Parse(txtDataSaida.Text);
            DateTime DataChegada = DateTime.Parse(txtDataChegada.Text);

            if (int.Parse(ddlCargoCad.SelectedValue) < 1)
            {
                value = false;
                throw new ArgumentException("Informe o Cargo do Servidor.");
            }
            else
                if (string.IsNullOrEmpty(txtDataSaida.Text) || txtDataSaida.Text == "__/__/____")
                value = false;
            else
                    if (string.IsNullOrEmpty(txtHrSaida.Text) || txtHrSaida.Text == "__:__")
                value = false;
            else
                        if (string.IsNullOrEmpty(txtDataChegada.Text) || txtDataChegada.Text == "__/__/____")
                value = false;
            else
                            if (string.IsNullOrEmpty(txtHrChegada.Text) || txtHrChegada.Text == "__:__")
                value = false;
            else
                                if (DataSaida == DataChegada && (int.Parse(txtHrChegada.Text.Substring(0, 2)) < int.Parse(txtHrSaida.Text.Substring(0, 2))))
            {
                value = false;
                throw new ArgumentException("A Hora de Saída superior a Hora de Chegada.");
            }
            else
                                    if (DataChegada < DataSaida)
            {
                value = false;
                throw new ArgumentException("A Data de Chegada não deve ser anterior a Data de Saída.");
            }
            //else
            //                            if (double.Parse(txtQtd.Text) <= 0.5 && ckDentro.Checked)
            //{
            //    value = false;
            //    throw new ArgumentException(" Não tem acrescimo de 30% para Diária menor que 1 dia.");
            //}
            //else
            //                                if (int.Parse(ddlTipoDeslocamentoCad.SelectedValue) < 1)
            //{
            //    value = false;
            //    throw new ArgumentException("Informe o Local da Viagem.");
            //}
            return value;
        }

        void CarregarComboSubsecretaria(int IdSubsecretaria)
        {
            GestorDeSubsecretaria GestorDeSubsecretaria = new GestorDeSubsecretaria();
            ddlSubsecretaria.DataSource = GestorDeSubsecretaria.BuscaSubsecretaria();
            ddlSubsecretaria.DataBind();

            //Selecionar...
            ListItem itemSubsecretaria = ddlSubsecretaria.Items.FindByValue(IdSubsecretaria.ToString());
            if (itemSubsecretaria != null)
                ddlSubsecretaria.SelectedIndex = ddlSubsecretaria.Items.IndexOf(itemSubsecretaria);
        }

        void CarregarComboCargo(DropDownList ddlTipo)
        {
            ddlTipo.Items.Clear();
            ddlTipo.Items.Add(new ListItem("SELECIONE UM CARGO", "0"));
            ddlTipo.SelectedIndex = -1;

            GestorDeCargo GestorDeCargo = new GestorDeCargo();

            ddlTipo.DataSource = GestorDeCargo.BuscaCargo();
            ddlTipo.DataBind();
        }

        void CarregarComboTipoDiaria(DropDownList ddlTipo)
        {
            ddlTipo.Items.Clear();
            //ddlTipo.Items.Add(new ListItem("SELECIONE UM TIPO DE DIÁRIA", "0"));
            ddlTipo.SelectedIndex = -1;

            GestorDeTipoDiaria GestorDeTipoDiaria = new GestorDeTipoDiaria();

            foreach (var r in GestorDeTipoDiaria.BuscaTipoDiaria())
                ddlTipo.Items.Add(new ListItem(r.Descricao.ToUpper(), r.IdTipoDiaria.ToString()));
            ddlTipo.Items[3].Enabled = false; // Não apresentar a opção de tipo de diária Indefinida/Alterar Depois
        }

        void CarregarComboTipoDeslocamento(DropDownList ddlTipo, int TipoDiaria)
        {
            ddlTipo.Items.Clear();
            if (TipoDiaria == 2) // Se Tipo de Diária for igual a Interestadual/Nacional
                ddlTipo.Items.Add(new ListItem("SELECIONE UM LOCAL DE VIAGEM", "0"));
            ddlTipo.SelectedIndex = -1;

            GestorDeTipoDeslocamento GestorDeTipoDeslocamento = new GestorDeTipoDeslocamento();

            if (TipoDiaria > 0)
                ddlTipo.DataSource = GestorDeTipoDeslocamento.BuscaTipoDeslocamentoIdTipoDiaria(TipoDiaria);
            else
                ddlTipo.DataSource = GestorDeTipoDeslocamento.BuscaTipoDeslocamento();

            ddlTipo.DataBind();
        }

        void CarregarComboHr()
        {
            ddlHrChegada.Items.Clear();
            ddlHrChegada.Items.Add(new ListItem("__:__", "0"));
            ddlHrSaida.Items.Clear();
            ddlHrSaida.Items.Add(new ListItem("__:__", "0"));
            ddlHrChegada.SelectedIndex = -1;
            ddlHrSaida.SelectedIndex = -1;

            for (int r = 0; r < 24; r++)
            {
                ddlHrSaida.Items.Add(new ListItem((r.ToString().Length < 2 ? "0" + r.ToString() : r.ToString()) + ":00", (r + 1).ToString()));
                ddlHrChegada.Items.Add(new ListItem((r.ToString().Length < 2 ? "0" + r.ToString() : r.ToString()) + ":00", (r + 1).ToString()));
            }
        }

        protected void ddlCargoCad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCargoCad.SelectedItem.Text.Equals("DEMAIS CARGOS"))
            {
                GestorDeServidor GestorDeServidor = new GestorDeServidor();
                Servidor LocalizaServidor = GestorDeServidor.BuscaServidor(int.Parse(lblIdServidor.Text));
                OutrosCargos.Visible = true;
                txtCargo.Text = LocalizaServidor.Cargo == null ? "" : LocalizaServidor.Cargo.ToUpper();
                //txtCargo.Focus();
            }
            else
            {
                OutrosCargos.Visible = false;
                txtCargo.Text = string.Empty;
            }

            if (txtQtd.Text != "0" || StatusAtualDaTela == StatusTela.ERRO) // Se a Qtd de diária for 0 não calcular o valor da diária se StatusAtualDaTela for Erro recalcula
                txtQtd_TextChanged(sender, e);
        }

        string CalculaQtdDiaria(DateTime dataViagem, int HoraViagem, DateTime dataRetorno, int HoraRetorno)
        {
            // Implementação do Diagrama (DiagramaValorDiaria) que obtem a Qtd de Diárias para calcular o valor  total da solicitação
            int Qtd_Dia = dataRetorno.Subtract(dataViagem).Days;
            DateTime dtViagem = dataViagem.AddHours(HoraViagem);
            DateTime dtRetorno = dataRetorno.AddHours(HoraRetorno);

            int origemVerba = int.Parse(ddlOrigemVerbaDiaria.SelectedValue);

            double Qtd_Diaria = 0;
            int Hora_Fim = HoraRetorno;
            TimeSpan Tempo;

            Tempo = dtRetorno - dtViagem;

            if(origemVerba == 0) //regras de diárias estaduais
            {
                if (Qtd_Dia > 0)
                {
                    Qtd_Diaria = Qtd_Dia - 1;
                    if (Tempo.TotalHours >= 6)
                    {
                        Qtd_Diaria = Qtd_Diaria + 1;
                        if (HoraRetorno >= 14)
                            Qtd_Diaria = Qtd_Diaria + 0.4;
                    }
                }
                else
                    if (Tempo.TotalHours >= 6)
                        Qtd_Diaria = 0.4;
                    else
                        Qtd_Diaria = 0; 
            }
            else //Regras de diárias federais
            {
                if (Qtd_Dia > 0)
                {
                    Qtd_Diaria = Qtd_Dia - 1;
                    if (Tempo.TotalHours >= 6)
                    {
                        Qtd_Diaria = Qtd_Diaria + 1;
                        if (HoraRetorno >= 14)
                            Qtd_Diaria = Qtd_Diaria + 0.5;
                    }
                    else
                        Qtd_Diaria = Qtd_Diaria + 0.5;
                }
                else
                if (Tempo.TotalHours >= 3)
                    Qtd_Diaria = 0.5;
                else
                    Qtd_Diaria = 0;
            }            

            return Qtd_Diaria.ToString();
        }

        double CalcularValorDiaria()
        {
            double valor;
            GestorDeValorDiaria GestorDeValorDiaria = new GestorDeValorDiaria();
            GestorDeValorDiariaFederal GestorDeValorDiariaFederal = new GestorDeValorDiariaFederal();                        

            int origemVerba = int.Parse(ddlOrigemVerbaDiaria.SelectedValue);

            if (int.Parse(ddlTipoDeslocamentoCad.SelectedValue) == 0)
                return 0;

            if (origemVerba > 0)
            {
                var ValorTabelaFederal = GestorDeValorDiariaFederal.BuscaValorDiariaSolicitacao(int.Parse(ddlCargoCad.SelectedValue), int.Parse(ddlTipoDeslocamentoCad.SelectedValue));

                if (ValorTabelaFederal == null)
                    return 0;

                valor = ValorTabelaFederal.Valor * double.Parse(txtQtd.Text.Replace(".", ",")); // Calcula o Valor da DiáriaFederal
            }
            else
            {
                var ValorTabela = GestorDeValorDiaria.BuscaValorDiariaSolicitacao(int.Parse(ddlCargoCad.SelectedValue), int.Parse(ddlTipoDeslocamentoCad.SelectedValue));

                if (ckFora.Checked)
                {
                    valor = ValorTabela.Valor * (1.2 * double.Parse(txtQtd.Text.Replace(".", ","))); // Calcula o Valor da Diária com adicional de %20.

                    if (ckCusto20.Checked)
                        valor = ValorTabela.Valor * (0.2 * double.Parse(txtQtd.Text.Replace(".", ","))); // Calcula o Valor da Diária apenas com a ajuda de custo de %20.
                }
                //else

                //    if (ckDentro.Checked)
                //    //valor = ValorTabela.Valor * (1.3 * Math.Truncate(Qtd) + (Qtd % 1)); // Calcula o Valor da Diária com adicional de %30, so para diárias inteiras
                //    valor = ValorTabela.Valor * (1.3 * Math.Truncate(double.Parse(txtQtd.Text.Replace(".", ","))) + (double.Parse(txtQtd.Text.Replace(".", ",")) % 1)); // Calcula o Valor da Diária com adicional de %30, so para diárias inteiras
                else
                    valor = ValorTabela.Valor * double.Parse(txtQtd.Text.Replace(".", ",")); // Calcula o Valor da Diária sem adicional.
            }

            return valor;
        }

        private void CarregarOrigemVerba(TpDiaria tipo, int acrescimo = 0)
        {
            this.ddlOrigemVerbaDiaria.Items.Clear();
            this.ddlOrigemVerbaDiaria.Items.Add(new ListItem("DIÁRIA PADRÃO", "0"));
            this.ddlOrigemVerbaDiaria.Items.Add(new ListItem("VERBA FEDERAL", "1"));
            GestorDeTipoDiaria gestorDeTipoDiaria = new GestorDeTipoDiaria();
            //foreach (ValorDiariaModificador diariaModificador in gestorDeTipoDiaria.ListaModificadorTipoDiaria(tipo))
            //    this.ddlOrigemVerbaDiaria.Items.Add(new ListItem(diariaModificador.Descricao, diariaModificador.IdValorDiariaMod.ToString()));
            this.ddlOrigemVerbaDiaria.SelectedIndex = 0;
            //if (acrescimo <= 0)
            //    return;
            //ValorDiariaModificador diariaModificador1 = gestorDeTipoDiaria.BuscaModificadorDiaria(tipo, acrescimo);
            //if (diariaModificador1 == null)
            //    return;
            //ListItem byValue = this.ddlOrigemVerbaDiaria.Items.FindByValue(diariaModificador1.IdValorDiariaMod.ToString());
            //if (byValue == null)
            //    return;
            //this.ddlOrigemVerbaDiaria.SelectedIndex = this.ddlOrigemVerbaDiaria.Items.IndexOf(byValue);
        }

        void Acrescimo(int TipoDiaria)
        {
            int origemVerba = 0;

            if(ddlOrigemVerbaDiaria.SelectedValue != "")
            {
                origemVerba = int.Parse(ddlOrigemVerbaDiaria.SelectedValue);
            }
                        
            // Para habilitar a vizualização do ckeck de acrescimo
            if (TipoDiaria > 1 && origemVerba == 0)
                ckFora.Visible = true; // Interestadual/Nacional e Exterior/Internacional
            else 
                ckFora.Visible = false;
            //else
            //    ckDentro.Visible = true; // Local/Estadual
        }

        protected void txtDataSaida_TextChanged(object sender, EventArgs e)
        {
            if (((txtDataSaida.Text != "__/__/____") && (txtHrSaida.Text != "__:__") && (txtDataChegada.Text != "__/__/____") && (txtHrChegada.Text != "__:__"))) // Se estiverem em branco não calcular o valor da diária
                txtQtd_TextChanged(sender, e);
            Util.FocusControlOnPageLoad(ddlHrSaida.ClientID, this.Page);
        }

        protected void ddlHrSaida_SelectedIndexChanged(object sender, EventArgs e)
        {
            //DropDownList incluido na implementação do calculo da Qtd com isso se manteve o txtQtd, para não ter que alterar todo código.
            txtHrSaida.Text = ddlHrSaida.SelectedItem.Text;
            if (((txtDataSaida.Text != "__/__/____") && (txtHrSaida.Text != "__:__") && (txtDataChegada.Text != "__/__/____") && (txtHrChegada.Text != "__:__"))) // Se estiverem em branco não calcular o valor da diária
                txtQtd_TextChanged(sender, e);
            Util.FocusControlOnPageLoad(txtDataChegada.ClientID, this.Page);
        }

        protected void txtDataChegada_TextChanged(object sender, EventArgs e)
        {
            if (((txtDataSaida.Text != "__/__/____") && (txtHrSaida.Text != "__:__") && (txtDataChegada.Text != "__/__/____") && (txtHrChegada.Text != "__:__"))) // Se estiverem em branco não calcular o valor da diária
                txtQtd_TextChanged(sender, e);
            Util.FocusControlOnPageLoad(ddlHrChegada.ClientID, this.Page);
        }

        protected void ddlHrChegada_SelectedIndexChanged(object sender, EventArgs e)
        {
            //DropDownList incluido na implementação do calculo da Qtd com isso se manteve o txtQtd, para não ter que alterar todo código.
            txtHrChegada.Text = ddlHrChegada.SelectedItem.Text;
            if (((txtDataSaida.Text != "__/__/____") && (txtHrSaida.Text != "__:__") && (txtDataChegada.Text != "__/__/____") && (txtHrChegada.Text != "__:__"))) // Se estiverem em branco não calcular o valor da diária
                txtQtd_TextChanged(sender, e);
            Util.FocusControlOnPageLoad(ddlTipoDiariaCad.ClientID, this.Page);
        }

        protected void ddlTipoDiariaCad_SelectedIndexChanged(object sender, EventArgs e)
        {
            ckFora.Visible = false;
            //ckDentro.Visible = false;
            ckCusto20.Visible = false;
            ckFora.Checked = false;
            //ckDentro.Checked = false;
            CarregarComboTipoDeslocamento(ddlTipoDeslocamentoCad, int.Parse(ddlTipoDiariaCad.SelectedValue.ToString()));
            Util.FocusControlOnPageLoad(ddlTipoDeslocamentoCad.ClientID, this.Page);
            this.CarregarOrigemVerba((TpDiaria)int.Parse(this.ddlTipoDiariaCad.SelectedValue.ToString()));
            Acrescimo(int.Parse(ddlTipoDiariaCad.SelectedValue.ToString())); // Para habilitar a vizualização do acrescimo de 20% ou 30%.

            if ((txtQtd.Text != "0") && int.Parse(ddlTipoDeslocamentoCad.SelectedValue) > 0) // Se a Qtd de diária = 0 e Local da Viagem (TipoDeslocamento) estiver em branco não calcular o valor da diária
                txtQtd_TextChanged(sender, e);
        }

        protected void ddlTipoDeslocamentoCad_SelectedIndexChanged(object sender, EventArgs e)
        {
            Util.FocusControlOnPageLoad(ddlTipoDeslocamentoCad.ClientID, this.Page);
            if (txtQtd.Text != "0" || StatusAtualDaTela == StatusTela.ERRO) // Se a Qtd de diária for 0 não calcular o valor da diária se StatusAtualDaTela for Erro recalcula
                txtQtd_TextChanged(sender, e);
        }

        protected void ckFora_CheckedChanged(object sender, EventArgs e)
        {
            //if (txtQtd.Text != "0") // Se a Qtd de diária for 0 não calcular o valor da diária
            txtQtd_TextChanged(sender, e);

            ckCusto20.Checked = false;

            if (ckFora.Checked)
                ckCusto20.Visible = true; // Interestadual/Nacional e Exterior/Internacional
            else
                ckCusto20.Visible = false;
            Util.FocusControlOnPageLoad(ckFora.ClientID, this.Page);
        }

        //protected void ckDentro_CheckedChanged(object sender, EventArgs e)
        //{
        //    //if (txtQtd.Text != "0") // Se a Qtd de diária for 0 não calcular o valor da diária
        //    txtQtd_TextChanged(sender, e);
        //    Util.FocusControlOnPageLoad(ckDentro.ClientID, this.Page);
        //}

        protected void ckCusto20_CheckedChanged(object sender, EventArgs e)
        {// Calcula o Valor da Diária apenas com a ajuda de custo de %20.
            //if (txtQtd.Text != "0") // Se a Qtd de diária for 0 não calcular o valor da diária
            txtQtd_TextChanged(sender, e);
            Util.FocusControlOnPageLoad(ckCusto20.ClientID, this.Page);
        }

        protected void txtQtd_TextChanged(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                if (ValidarCamposCalcQtdDiaria())
                {
                    txtQtd.Text = CalculaQtdDiaria(DateTime.Parse(txtDataSaida.Text), int.Parse(txtHrSaida.Text.Substring(0, 2)), DateTime.Parse(txtDataChegada.Text), int.Parse(txtHrChegada.Text.Substring(0, 2)));

                    // Calcula o Valor da Diária
                    double valor = double.Parse(CalcularValorDiaria().ToString().Replace(".", ","));
                    double devolucao = 0d;
                    //se houver algo escrito no campo de devolução retira o total do valor original calculado
                    if (!string.IsNullOrEmpty(txtDevolucao.Text))
                    {
                        devolucao = CampoToDouble(txtDevolucao.Text);
                        if (devolucao <= valor)
                        {
                            valor -= devolucao;
                            DoubleToCampo(valor, devolucao);
                        }
                        else
                        {
                            //se o valor de devolução for acima do valor original da solicitação dá erro
                            txtDevolucao.Text = string.Empty;
                            MotivoDevolucao.Text = string.Empty;
                            DataDevolucao.Text = string.Empty;
                            throw new ArgumentException("O valor de devolução deve ser menor que o valor da solicitação.");
                        }
                    }
                    else
                    {
                        DoubleToCampo(valor, 0);

                    }
                    // Altera label de rateio de centros de custo
                    atualizaLabelCheckboxList();
                }
                else
                {
                    txtQtd.Text = "0";
                    txtValor.Text = string.Empty;
                    txtValorAlterado.Text = string.Empty;
                }
            }
            catch (ArgumentException erro)
            {
                txtQtd.Text = "0";
                txtValor.Text = string.Empty;
                txtValorAlterado.Text = string.Empty;
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void DoubleToCampo(double valor, double devolucao)
        {
            // Verifica se o valor será em R$ ou U$
            if (ddlTipoDeslocamentoCad.SelectedItem.Text != "FORA DO PAÍS")
            {
                txtValor.Text = String.Format("{0:C}", valor + devolucao); //R$
                txtValorAlterado.Text = String.Format("{0:C}", (valor));
                if (devolucao > 0)
                    txtDevolucao.Text = String.Format("{0:C}", devolucao); //R$
            }
            else
            {
                txtValor.Text = "U$ " + String.Format("{0:N}", valor + devolucao); //U$
                txtValorAlterado.Text = "U$ " + String.Format("{0:N}", (valor)); //U$
                if (devolucao > 0)
                    txtDevolucao.Text = "U$ " + String.Format("{0:N}", devolucao); //U$
            }
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                ValidarCamposSolicitacao(true);

                txtQtd_TextChanged(sender, e);

                SolicitacaoDiaria solicitacao = null;
                GestorDeSolicitacao SolicitacaoDiaria = new GestorDeSolicitacao();

                if (StatusAtualDaTela == StatusTela.TL_INSERCAO)
                {
                    //Inserção
                    solicitacao = new SolicitacaoDiaria();
                    solicitacao.IdSolicitacao = SolicitacaoDiaria.BuscaMaxIdSolicitacao() + 1; // Novo Id (Gambi - Após utilizar o IDENTITY_INSERT para recuperar a solicitaçãode diária excluida, começou a ororrer erro não deixando mais inserir passando idSolicitacao = 0, 
                                                                                               // foi retirado o IDENTITY do campo idSolicitacao na tabela SolicitacaDiaria)
                    solicitacao.IdServidor = int.Parse(lblIdServidor.Text);
                    solicitacao.DataCriacao = DateTime.Now;         // Data de Criação
                    solicitacao.DataAtualizacao = DateTime.Now;     // Data de Atualização
                    solicitacao.IdUsuario = int.Parse(lblIdUsuario.Text); // Solicitante
                }
                else
                {
                    //Edição
                    solicitacao = SolicitacaoDiaria.BuscaSolicitacaoId(int.Parse(lblIdSolicitacao.Text));
                }
                solicitacao.IdCargo = int.Parse(ddlCargoCad.SelectedValue);
                solicitacao.Banco = txtBanco.Text.ToUpper().Trim();
                solicitacao.Agencia = txtAgencia.Text.Trim();
                solicitacao.Conta = txtConta.Text.Trim();
                solicitacao.Destino = txtDestino.Text.ToUpper().Trim();
                solicitacao.Motivo = txtMotivo.Text.ToUpper().Trim();
                solicitacao.DataViagem = DateTime.Parse(txtDataSaida.Text);
                solicitacao.HoraViagem = txtHrSaida.Text.Replace("_", "0");
                solicitacao.DataChegada = DateTime.Parse(txtDataChegada.Text);
                solicitacao.HoraChegada = txtHrChegada.Text.Replace("_", "0");
                solicitacao.IdTipoDiaria = int.Parse(ddlTipoDiariaCad.SelectedValue);
                solicitacao.IdTipoDeslocamento = int.Parse(ddlTipoDeslocamentoCad.SelectedValue);
                solicitacao.Qtd = txtQtd.Text.Replace(",", ".").Trim();
                ValorDiariaModificador diariaModificador1 = new GestorDeTipoDiaria().BuscaModificadorDiaria(int.Parse(this.ddlOrigemVerbaDiaria.SelectedValue));
                if (diariaModificador1 != null)
                {
                    TipoDiariaModificador diariaModificador2 = diariaModificador1.TipoDiariaModificador.FirstOrDefault<TipoDiariaModificador>((System.Func<TipoDiariaModificador, bool>)(r => r.TipoDiaria.IdTipoDiaria == solicitacao.IdTipoDiaria));
                    if (diariaModificador2 != null)
                        solicitacao.CkAcrescimo = diariaModificador2.CkAcrescimo.Value;
                }
                if (int.Parse(ddlTipoDiariaCad.SelectedValue) > 1)
                    if (ckCusto20.Checked)
                        solicitacao.CkAcrescimo = 2; // Apenas com a ajuda de custo de %20.
                    else
                        solicitacao.CkAcrescimo = ckFora.Checked == false ? 0 : 1; // Com acréscimo de %20.
                //else
                //    solicitacao.CkAcrescimo = ckDentro.Checked == false ? 0 : 1; // ACom acréscimo de %30.

                solicitacao.Valor = txtValor.Text;
                solicitacao.ValorAlterado = txtValorAlterado.Text;
                if (!string.IsNullOrEmpty(txtDevolucao.Text))
                {
                    solicitacao.ValorDevolucao = txtDevolucao.Text;
                    solicitacao.DataDevolucao = DateTime.Parse(DataDevolucao.Text);
                    solicitacao.MotivoDevolucao = MotivoDevolucao.Text;
                }
                solicitacao.IdSubsecretaria = int.Parse(ddlSubsecretaria.SelectedValue);
                solicitacao.DataAtualizacao = DateTime.Now;     // Data de Atualização

                solicitacao.CodigoCentroCustos = txtCodigoCentroCustos.Text.Trim().ToUpper();
                solicitacao.NomeCentroCustos = txtNomeCentroCustos.Text.Trim().ToUpper();
                solicitacao.CodigoSIARHES = txtCodigoSIARHES.Text.Trim().ToUpper();

                if (StatusAtualDaTela == StatusTela.TL_INSERCAO)
                {
                    using (var transacao = new TransactionScope())
                    {
                        try
                        {
                            // Verifica o conflito nas datas da viagem
                            ValidarConflitoData(int.Parse(lblIdServidor.Text), 0, solicitacao.DataViagem, int.Parse(solicitacao.HoraViagem.Substring(0, 2).ToString()), solicitacao.DataChegada, int.Parse(solicitacao.HoraChegada.Substring(0, 2).ToString()));
                            SolicitacaoDiaria.Inserir(solicitacao);

                            //insere rateios de centros de custo
                            var rateios = new List<Rateio>();
                            var checklist = ckCentroCusto.Items.Cast<ListItem>().Where(li => li.Selected).ToList();
                            var valor = double.Parse(solicitacao.Valor.Remove(0, 3));
                            var faltam = checklist.Count;
                            foreach (var cc in checklist)
                            {
                                var rateio = new Rateio();
                                rateio.CentroCusto_Id = int.Parse(cc.Value);
                                rateio.SolicitacaoDiaria_IdSolicitacao = solicitacao.IdSolicitacao;
                                rateio.Valor = valor / faltam--;
                                valor -= rateio.Valor;
                                rateios.Add(rateio);
                            }
                            SolicitacaoDiaria.InserirRateios(rateios);
                            transacao.Complete();
                        }
                        catch (Exception erro)
                        {
                            throw erro;
                        }
                    }

                    lblIdSolicitacao.Text = solicitacao.IdSolicitacao.ToString();
                    StatusAtualDaTela = StatusTela.TL_BUSCA;
                    MostrarMensagemDeSucesso("Solicitação cadastrada com sucesso.");
                }
                else
                {
                    using (var transacao = new TransactionScope())
                    {
                        try
                        {
                            //exclui rateios préexistentes
                            SolicitacaoDiaria.excluirRateiosRelacionados(solicitacao);

                            //insere rateios de centros de custo
                            var rateios = new List<Rateio>();
                            var checklist = ckCentroCusto.Items.Cast<ListItem>().Where(li => li.Selected).ToList();
                            var valor = double.Parse(solicitacao.Valor.Remove(0, 3));
                            var faltam = checklist.Count;
                            foreach (var cc in checklist)
                            {
                                var rateio = new Rateio();
                                rateio.CentroCusto_Id = int.Parse(cc.Value);
                                rateio.SolicitacaoDiaria_IdSolicitacao = solicitacao.IdSolicitacao;
                                rateio.Valor = valor / faltam--;
                                valor -= rateio.Valor;
                                rateios.Add(rateio);
                            }
                            SolicitacaoDiaria.InserirRateios(rateios);

                            // Verifica o conflito nas datas da viagem
                            ValidarConflitoData(int.Parse(lblIdServidor.Text), int.Parse(lblIdSolicitacao.Text), solicitacao.DataViagem, int.Parse(solicitacao.HoraViagem.Substring(0, 2).ToString()), solicitacao.DataChegada, int.Parse(solicitacao.HoraChegada.Substring(0, 2).ToString()));
                            SolicitacaoDiaria.Atualizar(solicitacao);

                            //Gera log
                            GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                            LogTransacao novaTransacao = new LogTransacao();
                            novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                            novaTransacao.Transacao = "Edição";
                            novaTransacao.Tabela = "SolicitacaoDiaria";
                            novaTransacao.Pagina = Request.Url.ToString();
                            novaTransacao.IdSolicitacao = solicitacao.IdSolicitacao;
                            novaTransacao.IdServidor = solicitacao.IdServidor;
                            novaTransacao.Registro = Master.ObterRegistro<SolicitacaoDiaria>(solicitacao);
                            novaTransacao.DataTransacao = DateTime.Now;
                            GestorDeLogTransacao.Inserir(novaTransacao);
                            transacao.Complete();
                        }
                        catch (Exception erro)
                        {
                            throw erro;
                        }
                    }

                    StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
                    MostrarMensagemDeSucesso("A Solicitação foi alterada com sucesso.");
                }

                //Salvar dados atualizados do servidor 
                GestorDeServidor GestorDeServidor = new GestorDeServidor();
                Servidor Servidor = GestorDeServidor.BuscaServidor(int.Parse(lblIdServidor.Text));
                if (AtualizarCamposServidor(Servidor))
                {
                    Servidor.Matricula = txtMatricula.Text.Replace(" ", "").Trim();
                    if (string.IsNullOrEmpty(txtCargo.Text))
                        Servidor.Cargo = ddlCargoCad.SelectedItem.Text.ToUpper(); // Se o cargo for Secretário ou Subsecretário
                    else
                        Servidor.Cargo = txtCargo.Text.ToUpper().Trim(); // Se o cargo for os Demais
                    Servidor.Email = RemoverAcentos(txtEmail.Text.ToLower().Trim());
                    Servidor.Banco = txtBanco.Text.ToUpper().Trim();
                    Servidor.Agencia = txtAgencia.Text.Trim();
                    Servidor.Conta = txtConta.Text.Trim();
                    Servidor.DataAlteracao = DateTime.Now;     // Data de Atualização
                    GestorDeServidor.Atualizar(Servidor);
                }
                CarregarRelatorio(); // Gera arquivo PDF
                btnInserirNovaSolicitacao.Visible = true;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            StatusAtualDaTela = StatusTela.TL_BUSCA;
            btnInserirNovaSolicitacao.Visible = true;
        }

        private void CarregarTelaInsercaoEdicao()
        {
            try
            {
                btnInserirNovaSolicitacao.Visible = false;
                GestorDeServidor GestorDeServidor = new GestorDeServidor();

                txtValor.Text = "0";
                txtValorAlterado.Text = "0";

                switch (StatusAtualDaTela)
                {
                    case StatusTela.TL_INSERCAO:
                        lblTitulo.Text = "Cadastro da Solicitação de Diária";
                        Servidor LocalizaServidor = GestorDeServidor.BuscaServidor(int.Parse(lbxItens.SelectedValue));
                        LimparCamposEditarInserirSolicitacao();
                        CarregarComboCargo(ddlCargoCad);
                        CarregarComboHr();
                        CarregarComboTipoDiaria(ddlTipoDiariaCad);
                        ddlTipoDiariaCad.SelectedIndex = 0;
                        CarregarComboTipoDeslocamento(ddlTipoDeslocamentoCad, 1);
                        CarregarOrigemVerba(TpDiaria.DentroDoEstado);
                        //ckDentro.Visible = true;
                        lblIdServidor.Text = LocalizaServidor.IdServidor.ToString();
                        if (CarregarCampos(LocalizaServidor, true)) // Carrega campos com os dados do servidor e o foco no 1º campo vazio
                            this.txtDestino.Focus();
                        CarregarComboSubsecretaria(0);
                        zeraCentroCusto();
                        //torna oculto os blocos de devolução da tela e campo de valor alterado
                        TituloDevolucao.Style.Add("display", "none");
                        CamposDevolucao.Style.Add("display", "none");
                        dvValorAlterado.Style.Add("display", "none");

                        break;
                    case StatusTela.TL_EDICAO:
                        lblTitulo.Text = "Edição da Solicitação de Diária";
                        int codigoSolicitacao = int.Parse(lblIdSolicitacao.Text);
                        GestorDeSolicitacao Solicitacao = new GestorDeSolicitacao();
                        SolicitacaoDiaria LocalizaSolicitacao = Solicitacao.BuscaSolicitacaoId(codigoSolicitacao);
                        Servidor Servidor = GestorDeServidor.BuscaServidor(int.Parse(LocalizaSolicitacao.IdServidor.ToString()));
                        LimparCamposEditarInserirSolicitacao();
                        lblIdServidor.Text = Servidor.IdServidor.ToString();
                        //Carrega o Drop de Cargo
                        CarregarComboCargo(ddlCargoCad);
                        ListItem itemCargo = ddlCargoCad.Items.FindByValue(LocalizaSolicitacao.IdCargo.ToString());
                        if (itemCargo != null)
                        {
                            ddlCargoCad.SelectedIndex = ddlCargoCad.Items.IndexOf(itemCargo);
                            if (ddlCargoCad.SelectedIndex == 3) // Se o Cargo for DEMAIS CARGOS
                                OutrosCargos.Visible = true;
                            txtCargo.Text = Servidor.Cargo == null ? "" : Servidor.Cargo.ToUpper();
                        }

                        txtBanco.Text = LocalizaSolicitacao.Banco;
                        txtAgencia.Text = LocalizaSolicitacao.Agencia;
                        txtConta.Text = LocalizaSolicitacao.Conta;

                        CarregarCampos(Servidor, false); // Carrega campos com os dados do servidor e o foco no 1º campo vazio

                        txtDestino.Text = LocalizaSolicitacao.Destino.ToString();
                        txtMotivo.Text = LocalizaSolicitacao.Motivo.ToString();
                        txtDataSaida.Text = LocalizaSolicitacao.DataViagem.ToString();
                        txtHrSaida.Text = LocalizaSolicitacao.HoraViagem.ToString();
                        txtDataChegada.Text = LocalizaSolicitacao.DataChegada.ToString();
                        txtHrChegada.Text = LocalizaSolicitacao.HoraChegada.ToString();

                        //Carrega o Drop de Hr
                        CarregarComboHr();
                        ListItem itemHrSaida = ddlHrSaida.Items.FindByText(LocalizaSolicitacao.HoraViagem.Substring(0, 3).ToString() + "00"); // Retiar os minutos das antigas solicitações
                        if (itemHrSaida != null)
                            ddlHrSaida.SelectedIndex = ddlHrSaida.Items.IndexOf(itemHrSaida);
                        ListItem itemHrChegada = ddlHrChegada.Items.FindByText(LocalizaSolicitacao.HoraChegada.Substring(0, 3).ToString() + "00"); // Retiar os minutos das antigas solicitações
                        if (itemHrChegada != null)
                            ddlHrChegada.SelectedIndex = ddlHrChegada.Items.IndexOf(itemHrChegada);

                        //Carrega o Drop de Tipo Diaria
                        CarregarComboTipoDiaria(ddlTipoDiariaCad);
                        ListItem itemTipoDiaria = ddlTipoDiariaCad.Items.FindByValue(LocalizaSolicitacao.IdTipoDiaria.ToString());
                        if (itemTipoDiaria != null)
                            ddlTipoDiariaCad.SelectedIndex = ddlTipoDiariaCad.Items.IndexOf(itemTipoDiaria);

                        //Carrega o Drop de Tipo Deslocamento
                        CarregarComboTipoDeslocamento(ddlTipoDeslocamentoCad, int.Parse(LocalizaSolicitacao.IdTipoDiaria.ToString()));
                        ListItem itemTipoDeslocamento = ddlTipoDeslocamentoCad.Items.FindByValue(LocalizaSolicitacao.IdTipoDeslocamento.ToString());
                        if (itemTipoDeslocamento != null)
                            ddlTipoDeslocamentoCad.SelectedIndex = ddlTipoDeslocamentoCad.Items.IndexOf(itemTipoDeslocamento);

                        //Carrega o Checked de Acrescimo
                        Acrescimo(LocalizaSolicitacao.IdTipoDiaria);
                        if (LocalizaSolicitacao.CkAcrescimo == 1)
                        {
                            if (LocalizaSolicitacao.IdTipoDiaria > 1)
                            {
                                ckFora.Checked = true;
                                ckCusto20.Visible = true;
                            }
                            //else
                            //    ckDentro.Checked = true;
                        }
                        else
                            if (LocalizaSolicitacao.CkAcrescimo == 2)
                        {
                            ckFora.Checked = true;
                            ckCusto20.Checked = true;
                            ckCusto20.Visible = true;
                        }
                        CarregarOrigemVerba((TpDiaria)LocalizaSolicitacao.IdTipoDiaria, LocalizaSolicitacao.CkAcrescimo);
                        txtQtd.Text = LocalizaSolicitacao.Qtd.ToString();
                        txtValor.Text = Convert.ToString(LocalizaSolicitacao.Valor);
                        txtValorAlterado.Text = Convert.ToString(LocalizaSolicitacao.ValorAlterado);
                        txtDevolucao.Text = Convert.ToString(LocalizaSolicitacao.ValorDevolucao);
                        MotivoDevolucao.Text = Convert.ToString(LocalizaSolicitacao.MotivoDevolucao);
                        DataDevolucao.Text = LocalizaSolicitacao.DataDevolucao.ToString();
                        CarregarComboSubsecretaria(int.Parse(LocalizaSolicitacao.IdSubsecretaria.ToString()));

                        txtCodigoCentroCustos.Text = LocalizaSolicitacao.CodigoCentroCustos ?? string.Empty;
                        txtNomeCentroCustos.Text = LocalizaSolicitacao.NomeCentroCustos ?? string.Empty;
                        txtCodigoSIARHES.Text = LocalizaSolicitacao.CodigoSIARHES ?? string.Empty;

                        //Usuário logado no sistema com permissão de Solicitação de Diária.
                        //insere box de devolução e campo de valor alterado
                        GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();
                        var Usuario = GestorDeUsuario.BuscaUsuarioPorNome(Session["login"].ToString());
                        dvValorAlterado.Style.Add("display", "block");
                        if (Usuario.TipoAcesso.IdTipoAcesso == 1 || Usuario.TipoAcesso.IdTipoAcesso == 2)
                        {

                            TituloDevolucao.Style.Add("display", "block");
                            CamposDevolucao.Style.Add("display", "block");
                            
                        }
                        else
                        {

                            TituloDevolucao.Style.Add("display", "none");
                            CamposDevolucao.Style.Add("display", "none");
                        }


                        //carrega centros de custo
                        if (LocalizaSolicitacao.Rateios.Count > 0)
                        {
                            ckUnidade.Checked = false;
                            iniciaCentroCustoEdicao(LocalizaSolicitacao.Rateios.ToList());
                        }


                        break;
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeAlerta(erro.Message);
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
                CarregarCombo(txtCentroCusto.Text);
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
        /// clique do botão para incluir centro de custo no checkboxlist
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void incluirCentroCusto_Click(object sender, EventArgs e)
        {
            // se houve uma seleção no combobox
            if (ddlCentroCusto.SelectedIndex >= 0)
            {
                // se o selecionado ainda não foi incluso no checkboxlist
                if (!ckCentroCusto.Items.Cast<ListItem>().Any(r => r.Value == ddlCentroCusto.SelectedItem.Value))
                {
                    //adiciona o item no cheboxlist já marcando o checkbox
                    ckCentroCusto.Items.Add(new ListItem(ddlCentroCusto.SelectedItem.Text, ddlCentroCusto.SelectedItem.Value));
                    ckCentroCusto.Items.FindByValue(ddlCentroCusto.SelectedItem.Value).Selected = true;

                    // atualiza os valores de rateio nos labels e some combobox
                    atualizaLabelCheckboxList();
                    reiniciaCombobox();
                }
            }
            Util.FocusControlOnPageLoad(txtCentroCusto.ClientID, this.Page);
        }

        /// <summary>
        /// se mudar o estado de algum checkbox na lista, atualizar todos os rateios nos labels
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void chkCentroCusto_SelectedIndexChanged(object sender, EventArgs e)
        {
            atualizaLabelCheckboxList();
            Util.FocusControlOnPageLoad(ckCentroCusto.ClientID, this.Page);
        }

        /// <summary>
        /// se mudar o estado de algum checkbox na lista, atualizar todos os rateios nos labels
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void chkCentroCusto_TextChanged(object sender, EventArgs e)
        {
            atualizaLabelCheckboxList();
            Util.FocusControlOnPageLoad(ckCentroCusto.ClientID, this.Page);
        }

        /// <summary>
        /// ao clicar no botão de mostrar todos, iniciar o combobox mostrando os itens sem filtro
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void todos_Click(object sender, EventArgs e)
        {
            reiniciaCombobox();
            CarregarCombo(null);
            Util.FocusControlOnPageLoad(ddlCentroCusto.ClientID, this.Page);
        }

        /// <summary>
        /// se mudar o item escolhido no combobox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void ddlCentroCusto_SelectedIndexChanged(object sender, EventArgs e)
        {
            Util.FocusControlOnPageLoad(ddlCentroCusto.ClientID, this.Page);
        }

        /// <summary>
        /// se mudar o checkbox de escola ou unidade central ou sre, para habilitar ou não o combobox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        protected void ckUnidade_CheckedChanged(object sender, EventArgs e)
        {
            if (ckUnidade.Checked)
            {
                btnTodos.Enabled = false;
                txtCentroCusto.Enabled = false;
                zeraCentroCusto();
                Util.FocusControlOnPageLoad(ckUnidade.ClientID, this.Page);
            }
            else
            {
                btnTodos.Enabled = true;
                txtCentroCusto.Enabled = true;
                Util.FocusControlOnPageLoad(ckUnidade.ClientID, this.Page);
            }
        }

        /// <summary>
        /// Ao alterar o valor de devolução, calcular novamente o valor da solicitação
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void txtDevolucao_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDevolucao.Text))
            {
                txtQtd_TextChanged(sender, e);
            }
            Util.FocusControlOnPageLoad(MotivoDevolucao.ClientID, this.Page);
        }

        /// <summary>
        /// ao alterar o texto de motivo da devolução
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void MotivoDevolucao_TextChanged(object sender, EventArgs e)
        {

            Util.FocusControlOnPageLoad(DataDevolucao.ClientID, this.Page);
        }
        /// <summary>
        /// ao alterar a data de devolução
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void DataDevolucao_TextChanged(object sender, EventArgs e)
        {

            Util.FocusControlOnPageLoad(ckUnidade.ClientID, this.Page);
        }

        #endregion
        #region Funções utilitárias para Centro de Custo

        /// <summary>
        /// carrega o combobox filtrando pelo texto no campo de texto
        /// </summary>
        /// <param name="filtro"></param>
        private void CarregarCombo(string filtro)
        {
            // torna visível o combobox e botão de adicionar, limpando o combobox de itens previamente carregados
            ddlCentroCusto.Visible = true;
            incluirCentroCusto.Visible = true;
            ddlCentroCusto.Items.Clear();

            // se não houver texto a filtrar, carrega a tabela completa, se houver filtra
            var SolicitacaoDiaria = new GestorDeSolicitacao();
            var idsSelecionados = ckCentroCusto.Items.Cast<ListItem>().Where(ck => ck.Selected).Select(ck => Convert.ToInt32(ck.Value)).ToList();
            List<CentroCusto> datasource = null;
            if (string.IsNullOrEmpty(filtro))
                datasource = SolicitacaoDiaria.BuscaCentroCustos(idsSelecionados);
            else
                datasource = SolicitacaoDiaria.BuscaCentroCustosPorNome(idsSelecionados, filtro);

            // faz o bind dos campos da tabela e depois seleciona automaticamente o primeiro item do combo para agilizar
            // se houver algo algo a incluir
            if (datasource.Count > 0)
            {
                ddlCentroCusto.DataSource = datasource;
                ddlCentroCusto.DataTextField = "Nome";
                ddlCentroCusto.DataValueField = "Id";
                ddlCentroCusto.DataBind();
                ddlCentroCusto.Items.Cast<ListItem>().First().Selected = true;
            }
        }

        /// <summary>
        /// pega todos os checkbox selecionados e inclui para cada label o valor parcial de rateio do valor da solicitação devido ao centro de custo
        /// </summary>
        protected void atualizaLabelCheckboxList()
        {
            // inicia as variáveis de valor, pegando o valor no campo de valor da solicitação. Se não houver nada, iniciar como zero
            double valor = CampoToDouble(txtValorAlterado.Text);
            double valor_parcial = 0d;

            // pega a lista de checklist e carrega variável com tamanho da lista
            List<ListItem> lista = ckCentroCusto.Items.Cast<ListItem>().ToList();
            var count = ckCentroCusto.Items.Cast<ListItem>().Count(li => li.Selected);
            // varre toda a lista de checkbox
            foreach (var c in lista)
            {
                // se o item da lista tiver sido checado, coloca o valor de rateio devido no label
                if (c.Selected)
                {
                    // o valor parcial estará no formato de moeda
                    valor_parcial = (Math.Round(valor / count--, 2));
                    /* retira do valor total o valor devido a esse centro de custo, para que não haja arredondamentos. 
                     * Ex: se dividir R$ 100,00 para 3 centros de custo a divisão seria arredondada de R$ 33,33 e não fecharia. 
                     * Fazendo dessa forma, um dos centros de custo ficaria com R$ 33,34 e a conta fecharia. 
                     * Não há controle com quem ficará com parcela maior ou menor.*/
                    valor -= valor_parcial;
                    // insere o valor no texto do label
                    c.Text = alteraValorParcial(valor_parcial, c.Text);
                }
                // se o item não estiver checado, retira do label qualquer indicação de valor de rateio devido
                else
                {
                    c.Text = alteraValorParcial(0, c.Text);
                }
            }

        }

        /// <summary>
        /// altera o label de um checkbox incluindo o valor do parâmetro no label
        /// </summary>
        /// <param name="valor_parcial"></param>
        /// <param name="checkboxText"></param>
        /// <returns></returns>
        private static string alteraValorParcial(double valor_parcial, string checkboxText)
        {
            // se o valor é positivo inclui no label
            if (valor_parcial > 0)
            {
                return limpaLabelCusto(checkboxText) + " | Custo parcial: " + valor_parcial.ToString("C2");
            }
            //se o valor é zero, retira do label
            else
            {
                return limpaLabelCusto(checkboxText);
            }
        }

        /// <summary>
        /// altera label retirando o valor de rateio devido
        /// </summary>
        /// <param name="texto"></param>
        /// <returns></returns>
        private static string limpaLabelCusto(string texto)
        {
            if (texto.IndexOf('|') >= 0)
                texto = texto.Remove(texto.IndexOf('|') - 1, texto.Length - texto.IndexOf('|') + 1);
            if (texto.IndexOf('\r') >= 0)
                texto = texto.Remove(texto.IndexOf('\r'), texto.Length - texto.IndexOf('\r'));
            return texto;
        }

        /// <summary>
        /// reinicia o combo, limpando o campo de filtro, sumindo combo e botão
        /// </summary>
        private void reiniciaCombobox()
        {
            ddlCentroCusto.Visible = false;
            incluirCentroCusto.Visible = false;
            txtCentroCusto.Text = "";
            //CarregarCombo(null);
        }

        /// <summary>
        /// zera os campos de combobox e checkbox de centro de custo
        /// </summary>
        private void zeraCentroCusto()
        {
            ddlCentroCusto.Visible = false;
            incluirCentroCusto.Visible = false;
            txtCentroCusto.Text = "";
            ckCentroCusto.Items.Clear();
        }

        /// <summary>
        /// carrega o checkbox de centro de custos para tela de edição com os itens salvos no banco de dados
        /// </summary>
        /// <param name="rateios"></param>
        private void iniciaCentroCustoEdicao(List<Rateio> rateios)
        {
            zeraCentroCusto();
            foreach (var r in rateios)
            {
                ckCentroCusto.Items.Add(new ListItem(alteraValorParcial(Convert.ToDouble(r.Valor), r.CentroCusto.Nome), r.CentroCusto_Id.ToString()));
                ckCentroCusto.Items.FindByValue(r.CentroCusto_Id.ToString()).Selected = true;
            }
        }

        /// <summary>
        /// transformar texto de campo para tipo double
        /// </summary>
        /// <param name="CampoText"></param>
        /// <returns></returns>

        private double CampoToDouble(String CampoText)
        {
            if (string.IsNullOrEmpty(CampoText))
                return 0d;

            string campo = CampoText;
            if (campo.IndexOf('$') >= 0)
                campo = campo.Remove(0, 3);
            //Alterado abaixo para atender ao chamado #9481 e #9402
            return double.Parse(campo);//.ToString().Replace(",", "").Replace(".", ","));
        }

        #endregion

        #endregion


    }
}