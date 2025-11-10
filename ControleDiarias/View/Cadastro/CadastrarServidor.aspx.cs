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
using System.Text.RegularExpressions;

namespace ControleDiarias.View.Cadastro
{

    /// <summary>
    /// Funções de Validações.
    /// </summary>
    public class Validacoes
    {
        /// <summary>
        /// Função responsável por validar o CPF do Servidor.
        /// </summary>
        public static bool ValidaCPF(string vrCPF)
        {
            string valor = vrCPF.Replace(".", "");
            valor = valor.Replace("-", "");
            if (valor.Length != 11)
                return false;
            bool igual = true;
            for (int i = 1; i < 11 && igual; i++)
                if (valor[i] != valor[0])
                    igual = false;
            if (igual || valor == "12345678909")
                return false;
            int[] numeros = new int[11];
            for (int i = 0; i < 11; i++)
                numeros[i] = int.Parse(valor[i].ToString());
            int soma = 0;
            for (int i = 0; i < 9; i++)
                soma += (10 - i) * numeros[i];
            int resultado = soma % 11;
            if (resultado == 1 || resultado == 0)
            {
                if (numeros[9] != 0)
                    return false;
            }
            else if (numeros[9] != 11 - resultado)
                return false;
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += (11 - i) * numeros[i];
            resultado = soma % 11;
            if (resultado == 1 || resultado == 0)
            {
                if (numeros[10] != 0)
                    return false;
            }
            else
                if (numeros[10] != 11 - resultado)
                    return false;
            return true;
        }
    }

    /// <summary>
    /// Tela responsável por Cadastrar, Editar e Excluir um Servidor.
    /// </summary>
    public partial class CadastrarServidor : System.Web.UI.Page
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
                switch (_status_atual = value)
                {
                    case StatusTela.TL_BUSCA:
                        //Pesquisa de Servidor:
                        pnlPesquisa.Visible = true;
                        pnlListagem.Visible = false;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        //Lista de Servidor:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = true;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeListagem();
                        break;
                    case StatusTela.TL_INSERCAO:
                    case StatusTela.TL_EDICAO:
                        //Cadastro e Edição de Servidor:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = false;
                        pnlCadastro.Visible = true;
                        CarregarTelaCadastrarEditar();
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

        private List<Servidor> listaServidorGlobal
        {
            get
            {
                return (List<Servidor>)Session["listaServidorGlobal"];
            }
            set
            {
                Session["listaServidorGlobal"] = value;
            }
        }

        //static List<Servidor> listaServidorGlobal = new List<Servidor>();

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

            ////Verifica se leu todas as noticias
            //if (!Master.LeuTodasNoticias)
            //{
            //    Response.Redirect("~/Default.aspx");
            //}

            if (!IsPostBack)
            {
                StatusAtualDaTela = StatusTela.TL_BUSCA;
            }
        }

        #endregion

        #region Tela de Busca de Servidor

        protected void btnInserir_Click(object sender, EventArgs e)
        {
            _status_anterior = StatusAtualDaTela;
            StatusAtualDaTela = StatusTela.TL_INSERCAO;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                //Limpa Grid de Servidor
                grdServidor.SelectedIndex = -1;
                grdServidor.PageIndex = 0;
                lblTitulo.Text = "Listagem de Servidores";
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaDeBusca()
        {
            LimparMensagemDeErro();
            LimparCadastro();
            LimparPesquisa();
            this.txtNomePesquisa.Focus();
            lblTitulo.Text = "Servidor";
        }

        #endregion

        #region Tela de Listagem de Servidor

        #region Paginação

        void CarregarBarraDePaginacao(int pg)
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

            //for (int i = 0; i < grdServidor.PageCount; i++)
            //{
            //    tab.Rows.Add(new object[] { (i + 1).ToString(), i.ToString() });
            //}

            rptPager.DataSource = tab;
            rptPager.DataBind();
        }

        protected void rptPager_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int pagina = -1;
            bool atualizar = false;

            LimparMensagemDeErro();
            grdServidor.SelectedIndex = -1;//LinhaSelecionada =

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

            grdServidor.DataSource = listaServidorGlobal;
            grdServidor.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdServidor.PageIndex.ToString()));
        }

        #endregion

        #region Excluir

        protected void BoxConfirmarExclusao_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();

            try
            {
                List<Diaria> listaProcesso = new List<Diaria>();
                GestorDeProcesso GestorDeProcesso = new GestorDeProcesso();
                listaProcesso = GestorDeProcesso.BuscaPorServidor(int.Parse(lblIdServidor.Text));

                if (listaProcesso.Count > 0)
                    throw new ArgumentException("O Servidor Não pode ser Excluído, pois tem registro em um Processo de Diária");

                GestorDeServidor GestorDeServidor = new GestorDeServidor();
                Servidor apagaServidor = GestorDeServidor.BuscaServidor(int.Parse(lblIdServidor.Text));

                if (apagaServidor != null)
                {
                    listaServidorGlobal.Remove(apagaServidor);
                    GestorDeServidor.Excluir(apagaServidor);
                    MostrarMensagemDeSucesso("Servidor excluído com sucesso.");

                    //Gera log
                    GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                    LogTransacao novaTransacao = new LogTransacao();
                    novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                    novaTransacao.Transacao = "Exclusão";
                    novaTransacao.Tabela = "Servidor";
                    novaTransacao.Pagina = Request.Url.ToString();
                    novaTransacao.IdServidor = apagaServidor.IdServidor;
                    novaTransacao.Registro = Master.ObterRegistro<Servidor>(apagaServidor);
                    novaTransacao.DataTransacao = DateTime.Now;
                    GestorDeLogTransacao.Inserir(novaTransacao);
                }
                else
                {
                    throw new ArgumentException("O Servidor Não pode ser Excluído");
                }
                lblIdServidor.Text = string.Empty;
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

        private void LimparCadastro()
        {
            lblIdServidor.Text = string.Empty;
            txtNomeServidor.Text = string.Empty;
            txtCpfServidor.Text = string.Empty;
            txtAgencia.Text = string.Empty;
            txtBanco.Text = string.Empty;
            txtCargo.Text = string.Empty;
            txtConta.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtMatricula.Text = string.Empty;

            OutrosCargos.Visible = false;
            btnInserir.Visible = true;
        }

        private void LimparPesquisa()
        {
            txtNomePesquisa.Text = string.Empty;
            txtCpfPesquisa.Text = string.Empty;

            grdServidor.SelectedIndex = -1;
            grdServidor.DataSource = null;
            grdServidor.DataBind();
            listaServidorGlobal = null;
        }

        private void ValidarPesquisa()
        {
            int codigoDiaria = grdServidor.SelectedIndex >= 0 ? int.Parse(grdServidor.DataKeys[grdServidor.SelectedIndex].Value.ToString()) : -1;

            if (codigoDiaria < 0)
                throw new ArgumentException("Selecione um Servidor.");
        }

        protected void ddlCargoCad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCargoCad.SelectedItem.Text.Equals("DEMAIS CARGOS"))
            {
                if (!string.IsNullOrEmpty(lblIdServidor.Text))
                {
                    GestorDeServidor GestorDeServidor = new GestorDeServidor();
                    Servidor LocalizaServidor = GestorDeServidor.BuscaServidor(int.Parse(lblIdServidor.Text));
                    txtCargo.Text = LocalizaServidor.Cargo == null ? "" : LocalizaServidor.Cargo.ToUpper();
                }
                OutrosCargos.Visible = true;
                txtCargo.Focus();
            }
            else
            {
                OutrosCargos.Visible = false;
                txtCargo.Text = string.Empty;
            }
        }

        private Boolean ValidaCampos()
        {
            try
            {
                if (string.IsNullOrEmpty(txtNomeServidor.Text))
                {
                    throw new ArgumentException("Informe o Nome do Servidor.");
                }
                if (string.IsNullOrEmpty(txtCpfServidor.Text) || txtCpfServidor.Text == "___.___.___-__")
                {
                    throw new ArgumentException("Informe o Nº do CPF do Servidor.");
                }
                else
                {
                    if (Validacoes.ValidaCPF(txtCpfServidor.Text) == false)
                        throw new ArgumentException("Favor entrar com o Nº de CPF válido.");
                }

                if (txtMatricula.Text.Replace(" ", "").Length > 10)
                    throw new ArgumentException("A Matrícula do Servidor possui um número superior de caracteres permitidos.");

                if (int.Parse(ddlCargoCad.SelectedValue) < 1)
                    throw new ArgumentException("Informe o Cargo do Servidor.");

                if (OutrosCargos.Visible)
                {
                    if (string.IsNullOrEmpty(txtCargo.Text))
                        throw new ArgumentException("Informe a Descrição do Cargo do Servidor.");
                    else
                    {
                        if (txtCargo.Text.Contains("SUBSECRET"))
                            throw new ArgumentException("Selecione a Opção " + txtCargo.Text.ToUpper() + " no Campo Cargo.");
                    }
                }

                if (string.IsNullOrEmpty(txtEmail.Text))
                {
                    throw new ArgumentException("Informe o Email do Servidor.");
                }
                if (ValidarEmail(txtEmail.Text) == false)
                {
                    throw new ArgumentException("Email com formato incorreto!");
                }
                return true;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                return false;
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

        protected void grdServidor_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowIndex >= 0)
                {
                    Servidor autorizacao = listaServidorGlobal[e.Row.RowIndex + (grdServidor.PageIndex * 5)];

                    if (autorizacao != null)
                    {
                        if (fValidaCpfs(autorizacao.CPF) == 0)
                            e.Row.BackColor = System.Drawing.Color.LightCoral;
                        e.Row.Cells[1].Text = autorizacao.CPF;
                        e.Row.Cells[2].Text = autorizacao.Nome;
                    }
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void grdServidor_SelectedIndexChanged(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
        }

        protected void btnRetPesquisa_Click(object sender, EventArgs e)
        {
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        protected void btnEditar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                ValidarPesquisa();

                Servidor atualizaServidor = new Servidor();
                GestorDeServidor GestorDeServidor = new GestorDeServidor();
                atualizaServidor = GestorDeServidor.BuscaServidor(int.Parse(grdServidor.DataKeys[grdServidor.SelectedIndex].Value.ToString()));
                lblIdServidor.Text = atualizaServidor.IdServidor.ToString();
                txtNomeServidor.Text = atualizaServidor.Nome;
                txtCpfServidor.Text = atualizaServidor.CPF;
                txtMatricula.Text = atualizaServidor.Matricula;
                txtCargo.Text = atualizaServidor.Cargo;
                txtEmail.Text = atualizaServidor.Email;
                txtBanco.Text = atualizaServidor.Banco;
                txtAgencia.Text = atualizaServidor.Agencia;
                txtConta.Text = atualizaServidor.Conta;
                _status_anterior = StatusAtualDaTela;
                StatusAtualDaTela = StatusTela.TL_EDICAO;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                ValidarPesquisa();
                lblIdServidor.Text = grdServidor.DataKeys[grdServidor.SelectedIndex].Value.ToString();


                //Abrir uma janela em popup solicitando confirmacao:
                BoxConfirmarExclusao.ExibirMensagem("Você tem certeza que deseja excluir este Servidor?");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaDeListagem()
        {
            List<Servidor> listaServidor = new List<Servidor>();
            GestorDeServidor GestorDeServidor = new GestorDeServidor();

            //Filtro por CPF do Servidor
            if (txtCpfPesquisa.Text != "___.___.___-__")
            {
                if (txtNomePesquisa.Text != "")
                {
                    if (GestorDeServidor.BuscaServidorPorCPF(txtCpfPesquisa.Text) != null)
                        listaServidor.Add(GestorDeServidor.BuscaServidorPorCPF(txtCpfPesquisa.Text));
                }
                else
                {
                    Servidor servidor = GestorDeServidor.BuscaServidorPorCPF(txtCpfPesquisa.Text);
                    if (servidor != null)
                        listaServidor.Add(servidor);
                }
            }
            else
            {
                if (txtNomePesquisa.Text != "")
                {
                    //Filtro por Nome do Servidor
                    listaServidor = GestorDeServidor.BuscaServidor(txtNomePesquisa.Text);
                }
                else
                {
                    //Todos os Servidores
                    listaServidor = GestorDeServidor.BuscaServidor();
                }
            }

            //Ativar os botões de edição e exclusão se houver registros.
            btnExcluir.Visible = listaServidor != null && listaServidor.Count > 0;
            btnEditar.Visible = listaServidor != null && listaServidor.Count > 0;

            listaServidorGlobal = null;
            listaServidorGlobal = listaServidor;
            grdServidor.DataSource = null;

            //Exibe a listagem
            grdServidor.DataSource = listaServidor;
            grdServidor.PageIndex = 0;
            grdServidor.SelectedIndex = -1;
            grdServidor.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdServidor.PageIndex.ToString()));
        }

        #endregion

        #region Tela para Cadastrar/Editar um Servidor

        //REMOVE ACENTO
        public string RemoverAcentos(string input)
        {
            if (string.IsNullOrEmpty(input))
                return "";
            else
            {
                byte[] bytes = System.Text.Encoding.GetEncoding("iso-8859-8").GetBytes(input);
                return System.Text.Encoding.UTF8.GetString(bytes);
            }
        }

        //VALIDAR EMAIL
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
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            switch (_status_anterior)
            {
                case StatusTela.TL_BUSCA:
                case StatusTela.TL_INSERCAO:
                case StatusTela.SUCESSO:
                    StatusAtualDaTela = StatusTela.TL_BUSCA;
                    break;
                case StatusTela.TL_NAVEGACAO:
                case StatusTela.TL_EDICAO:
                case StatusTela.ERRO:
                    btnInserir.Visible = true;
                    lblTitulo.Text = "Listagem de Servidores";
                    StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
                    break;
            }
            LimparCadastro();
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                if (ValidaCampos())
                {
                    Servidor novoServidor;
                    GestorDeServidor GestorDeServidor = new GestorDeServidor();

                    switch (StatusAtualDaTela)
                    {
                        case StatusTela.TL_INSERCAO:
                            if (GestorDeServidor.BuscaServidorPorCPF(txtCpfServidor.Text) != null)
                                throw new ArgumentException("CPF já cadastrado.");
                            novoServidor = new Servidor();
                            novoServidor.Nome = txtNomeServidor.Text.ToUpper();
                            //novoServidor.Nome = RemoverAcentos(txtNomeServidor.Text.ToUpper());
                            novoServidor.CPF = txtCpfServidor.Text;
                            novoServidor.Matricula = txtMatricula.Text.Replace(" ", "").Trim();
                            novoServidor.Cargo = txtCargo.Text.ToUpper().Trim();
                            novoServidor.IdCargo = int.Parse(ddlCargoCad.SelectedValue.ToString());
                            novoServidor.Email = RemoverAcentos(txtEmail.Text.ToLower().Trim());
                            novoServidor.Banco = txtBanco.Text.ToUpper().Trim();
                            novoServidor.Agencia = txtAgencia.Text.Trim();
                            novoServidor.Conta = txtConta.Text.Trim();
                            novoServidor.DataCriacao = DateTime.Now;     // Data de Criação
                            novoServidor.DataAlteracao = DateTime.Now;   // Data de Atualização
                            GestorDeServidor.Inserir(novoServidor);
                            break;

                        case StatusTela.TL_EDICAO:
                            novoServidor = GestorDeServidor.BuscaServidor(int.Parse(lblIdServidor.Text));
                            novoServidor.Nome = txtNomeServidor.Text.ToUpper();
                            //novoServidor.Nome = RemoverAcentos(txtNomeServidor.Text.ToUpper());
                            novoServidor.CPF = txtCpfServidor.Text;
                            novoServidor.Matricula = txtMatricula.Text.Replace(" ", "").Trim();
                            novoServidor.Cargo = txtCargo.Text.ToUpper().Trim();
                            novoServidor.IdCargo = int.Parse(ddlCargoCad.SelectedValue.ToString());
                            novoServidor.Email = RemoverAcentos(txtEmail.Text.ToLower().Trim());
                            novoServidor.Banco = txtBanco.Text.ToUpper().Trim();
                            novoServidor.Agencia = txtAgencia.Text.Trim();
                            novoServidor.Conta = txtConta.Text.Trim();
                            novoServidor.DataAlteracao = DateTime.Now;   // Data de Atualização
                            GestorDeServidor.Atualizar(novoServidor);

                            //Gera log
                            GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                            LogTransacao novaTransacao = new LogTransacao();
                            novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                            novaTransacao.Transacao = "Edição";
                            novaTransacao.Tabela = "Servidor";
                            novaTransacao.Pagina = Request.Url.ToString();
                            novaTransacao.IdServidor = novoServidor.IdServidor;
                            novaTransacao.Registro = Master.ObterRegistro<Servidor>(novoServidor);
                            novaTransacao.DataTransacao = DateTime.Now;
                            GestorDeLogTransacao.Inserir(novaTransacao);
                            break;
                    }

                    switch (_status_anterior)
                    {
                        case StatusTela.TL_BUSCA:
                            StatusAtualDaTela = StatusTela.TL_BUSCA;
                            break;
                        case StatusTela.TL_NAVEGACAO:
                        case StatusTela.TL_INSERCAO:
                        case StatusTela.TL_EDICAO:
                        case StatusTela.ERRO:
                        case StatusTela.SUCESSO:
                            btnInserir.Visible = true;
                            lblTitulo.Text = "Listagem de Servidores";
                            StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
                            break;
                    }
                    MostrarMensagemDeSucesso("O seu registro foi salvo com sucesso.");
                    LimparCadastro();
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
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

        private void CarregarTelaCadastrarEditar()
        {
            LimparMensagemDeErro();
            switch (StatusAtualDaTela)
            {
                case StatusTela.TL_INSERCAO:
                    lblTitulo.Text = "Cadastro de Servidor";
                    CarregarComboCargo(ddlCargoCad);
                    break;
                case StatusTela.TL_EDICAO:
                    lblTitulo.Text = "Edição do Servidor";
                    GestorDeServidor Servidor = new GestorDeServidor();
                    var LocalizaServidor = Servidor.BuscaServidor(int.Parse(lblIdServidor.Text));
                    //Carrega o Drop de Cargo
                    CarregarComboCargo(ddlCargoCad);
                    ListItem itemCargo = ddlCargoCad.Items.FindByValue(LocalizaServidor.IdCargo.ToString());
                    if (itemCargo != null)
                    {
                        ddlCargoCad.SelectedIndex = ddlCargoCad.Items.IndexOf(itemCargo);
                        if (ddlCargoCad.SelectedIndex == 3) // Se o Cargo for DEMAIS CARGOS
                            OutrosCargos.Visible = true;
                        txtCargo.Text = LocalizaServidor.Cargo == null ? "" : LocalizaServidor.Cargo.ToUpper();
                    }
                    break;
            }
            this.txtNomeServidor.Focus();
            btnInserir.Visible = false;
        }

        #endregion
    }
}