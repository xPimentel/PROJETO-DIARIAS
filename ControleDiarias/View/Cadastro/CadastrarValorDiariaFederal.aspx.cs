using ControleDiarias.Dominio;
using ControleDiarias.Aplicacao;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ControleDiarias.View.Cadastro
{
    public partial class CadastrarValorDiariaFederal : System.Web.UI.Page
    {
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

            // Botões De Novo e Excluir
            btnInserir.Visible = false;
            btnExcluir.Visible = false;
        }

        #endregion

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
                switch (_status_atual = value)
                {
                    case StatusTela.TL_BUSCA:
                        //Pesquisa de Valor de Diária:
                        pnlPesquisa.Visible = true;
                        pnlListagem.Visible = false;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        //Lista de Valor de Diária:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = true;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeListagem();
                        break;
                    case StatusTela.TL_INSERCAO:
                    case StatusTela.TL_EDICAO:
                        //Cadastro e Edição de Valor de Diária:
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

        private List<ValorDiariaFederal> listaValorDiariaGlobal
        {
            get
            {
                return (List<ValorDiariaFederal>)Session["listaValorDiariaGlobal"];
            }
            set
            {
                Session["listaValorDiariaGlobal"] = value;
            }
        }
        #endregion        

        #region Tela de Busca de Valor de Diária

        protected void btnInserir_Click(object sender, EventArgs e)
        {
            _status_anterior = StatusAtualDaTela;
            StatusAtualDaTela = StatusTela.TL_INSERCAO;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                //Limpa Grid de Valor de Diária
                grdValorDiaria.SelectedIndex = -1;
                grdValorDiaria.PageIndex = 0;
                lblTitulo.Text = "Listagem dos Valores de Diária Federal";
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
            }
            catch (Exception erro)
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

        void CarregarComboTipoDiaria(DropDownList ddlTipo)
        {
            ddlTipo.Items.Clear();
            ddlTipo.Items.Add(new ListItem("SELECIONE UM TIPO DE DIÁRIA", "0"));
            ddlTipo.SelectedIndex = -1;

            GestorDeTipoDiaria GestorDeTipoDiaria = new GestorDeTipoDiaria();

            foreach (var r in GestorDeTipoDiaria.BuscaTipoDiaria())
                ddlTipo.Items.Add(new ListItem(r.Descricao.ToUpper()));

            ddlTipoDeslocamentoCad.Enabled = false;
        }

        protected void ddlTipoDiariaCad_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlTipoDeslocamentoCad.Enabled = true;
            CarregarComboTipoDeslocamento(ddlTipoDeslocamentoCad, ddlTipoDiariaCad.SelectedIndex);

        }

        void CarregarComboTipoDeslocamento(DropDownList ddlTipo, int TipoDiaria)
        {
            ddlTipo.Items.Clear();
            ddlTipo.Items.Add(new ListItem("SELECIONE UM TIPO DE DESLOCAMENTO", "0"));
            ddlTipo.SelectedIndex = -1;

            GestorDeTipoDeslocamento GestorDeTipoDeslocamento = new GestorDeTipoDeslocamento();

            if (TipoDiaria > 0)
                ddlTipo.DataSource = GestorDeTipoDeslocamento.BuscaTipoDeslocamentoIdTipoDiaria(TipoDiaria);
            else
                ddlTipo.DataSource = GestorDeTipoDeslocamento.BuscaTipoDeslocamento();

            ddlTipo.DataBind();
        }

        private void CarregarTelaDeBusca()
        {
            LimparMensagemDeErro();
            LimparCadastro();
            LimparPesquisa();
            CarregarComboCargo(ddlCargo);
            CarregarComboTipoDiaria(ddlTipoDiaria);
            CarregarComboTipoDeslocamento(ddlTipoDeslocamento, 0);
            ddlCargo.Focus();
            lblTitulo.Text = "Valores de Diária Federal";
        }

        #endregion

        #region Tela de Listagem de Valor de Diária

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

            if (grdValorDiaria.PageCount < num_fim)
                num_fim = grdValorDiaria.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }
            rptPager.DataSource = tab;
            rptPager.DataBind();
        }

        protected void rptPager_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int pagina = -1;
            bool atualizar = false;

            LimparMensagemDeErro();
            grdValorDiaria.SelectedIndex = -1;

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = grdValorDiaria.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = grdValorDiaria.PageIndex + 1;
                    atualizar = pagina < grdValorDiaria.PageCount;
                    break;
            }

            if (atualizar)
                grdValorDiaria.PageIndex = pagina;

            grdValorDiaria.DataSource = listaValorDiariaGlobal;
            grdValorDiaria.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdValorDiaria.PageIndex.ToString()));
        }

        #endregion

        #region Excluir

        protected void BoxConfirmarExclusao_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();

            try
            {
                GestorDeValorDiariaFederal GestorDeValorDiariaFederal = new GestorDeValorDiariaFederal();
                ValorDiariaFederal apagaValorDiaria = GestorDeValorDiariaFederal.BuscaValorDiariaId(int.Parse(lblIdValorDiaria.Text));

                if (apagaValorDiaria != null)
                {
                    listaValorDiariaGlobal.Remove(apagaValorDiaria);
                    GestorDeValorDiariaFederal.Excluir(apagaValorDiaria);
                    MostrarMensagemDeSucesso("O Valor da Diária foi excluída com sucesso.");
                }
                else
                {
                    throw new ArgumentException("O Valor de Diária Não pode ser Excluída");
                }
                lblIdValorDiaria.Text = string.Empty;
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
            lblIdValorDiaria.Text = string.Empty;
            txtValorDiaria.Text = string.Empty;
            //btnInserir.Visible = true;

            ddlCargoCad.Enabled = true;
            ddlTipoDiariaCad.Enabled = true;
            ddlTipoDeslocamentoCad.Enabled = true;
        }

        private void LimparPesquisa()
        {
            grdValorDiaria.SelectedIndex = -1;
            grdValorDiaria.DataSource = null;
            grdValorDiaria.DataBind();
            listaValorDiariaGlobal = null;
        }

        private void ValidarPesquisa()
        {
            int codigoDiaria = grdValorDiaria.SelectedIndex >= 0 ? int.Parse(grdValorDiaria.DataKeys[grdValorDiaria.SelectedIndex].Value.ToString()) : -1;

            if (codigoDiaria < 0)
                throw new ArgumentException("Selecione um Valor de Diária.");
        }

        private void ValidarCadastro()
        {
            if (ddlCargoCad.SelectedIndex < 1)
                throw new ArgumentException("Informe o Cargo.");

            if (ddlTipoDiariaCad.SelectedIndex < 1)
                throw new ArgumentException("Informe o Tipo de Diária.");

            if (ddlTipoDeslocamentoCad.SelectedIndex < 1)
                throw new ArgumentException("Informe o Tipo de Deslocamento.");

            if (string.IsNullOrEmpty(txtValorDiaria.Text))
                throw new ArgumentException("Informe o Valor da Diária.");
        }

        protected void grdValorDiaria_SelectedIndexChanged(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
        }

        protected void grdValorDiaria_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowIndex >= 0)
                {
                    ValorDiariaFederal autorizacao = listaValorDiariaGlobal[e.Row.RowIndex + (grdValorDiaria.PageIndex * 5)];
                    if (autorizacao != null)
                    {
                        e.Row.Cells[2].Text = autorizacao.Cargo.Descricao.ToUpper();
                        e.Row.Cells[3].Text = autorizacao.TipoDeslocamento.TipoDiaria.Descricao.ToUpper();
                        e.Row.Cells[4].Text = autorizacao.TipoDeslocamento.Descricao.ToUpper();
                        if (e.Row.Cells[4].Text != "FORA DO PAÍS")
                            e.Row.Cells[5].Text = String.Format("{0:C}", float.Parse(autorizacao.Valor.ToString())); //R$
                        else
                            e.Row.Cells[5].Text = "U$ " + String.Format("{0:N}", float.Parse(autorizacao.Valor.ToString())); //U$
                    }
                }
            }
            catch (Exception erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnRetPesquisa_Click(object sender, EventArgs e)
        {
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        protected void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                ValidarPesquisa();
                GestorDeValorDiariaFederal GestorDeValorDiariaFederal = new GestorDeValorDiariaFederal();
                ValorDiariaFederal atualizaValorDiaria = new ValorDiariaFederal();
                atualizaValorDiaria = GestorDeValorDiariaFederal.BuscaValorDiariaId(int.Parse(grdValorDiaria.DataKeys[grdValorDiaria.SelectedIndex].Value.ToString()));
                lblIdValorDiaria.Text = atualizaValorDiaria.IdValorDiariaFederal.ToString();

                CarregarComboCargo(ddlCargoCad);
                ddlCargoCad.SelectedValue = atualizaValorDiaria.IdCargo.ToString();

                CarregarComboTipoDiaria(ddlTipoDiariaCad);
                ddlTipoDiariaCad.SelectedIndex = atualizaValorDiaria.TipoDeslocamento.IdTipoDiaria;

                CarregarComboTipoDeslocamento(ddlTipoDeslocamentoCad, 0);
                ddlTipoDeslocamentoCad.SelectedValue = atualizaValorDiaria.IdTipoDeslocamento.ToString();
                txtValorDiaria.Text = atualizaValorDiaria.Valor.ToString().Replace(",", ".");

                ddlCargoCad.Enabled = false;
                ddlTipoDiariaCad.Enabled = false;
                ddlTipoDeslocamentoCad.Enabled = false;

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
            try
            {
                LimparMensagemDeErro();
                ValidarPesquisa();
                lblIdValorDiaria.Text = grdValorDiaria.DataKeys[grdValorDiaria.SelectedIndex].Value.ToString();

                //Abrir uma janela em popup solicitando confirmacao:
                BoxConfirmarExclusao.ExibirMensagem("Você tem certeza que deseja excluir este Valor de Diária?");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaDeListagem()
        {
            List<ValorDiariaFederal> listaValorDiaria = new List<ValorDiariaFederal>();
            GestorDeValorDiariaFederal GestorDeValorDiariaFederal = new GestorDeValorDiariaFederal();

            if (ddlCargo.SelectedIndex != 0)
            {
                //Filtro por Cargo
                listaValorDiaria = GestorDeValorDiariaFederal.BuscaValorDiariaCargo(int.Parse(ddlCargo.SelectedValue.ToString()));
            }
            else
                if (ddlTipoDiaria.SelectedIndex != 0)
            {
                //Filtro por Cargo
                listaValorDiaria = GestorDeValorDiariaFederal.BuscaValorDiariaTipoDiaria(int.Parse(ddlTipoDiaria.SelectedValue.ToString()));
            }
            else
                    if (ddlTipoDeslocamento.SelectedIndex != 0)
            {
                //Filtro por Nome da Valor de Diária
                listaValorDiaria = GestorDeValorDiariaFederal.BuscaValorDiariaTipoDeslocamento(int.Parse(ddlTipoDeslocamento.SelectedValue.ToString()));
            }
            else
            {
                //Todas as Valor de Diária
                listaValorDiaria = GestorDeValorDiariaFederal.BuscaValorDiaria();
            }

            //Ativar os botões de edição e exclusão se houver registros.
            //btnExcluir.Visible = listaValorDiaria != null && listaValorDiaria.Count > 0;
            btnEditar.Visible = listaValorDiaria != null && listaValorDiaria.Count > 0;

            listaValorDiariaGlobal = null;
            listaValorDiariaGlobal = listaValorDiaria;
            grdValorDiaria.DataSource = null;

            //Exibe a listagem
            grdValorDiaria.DataSource = listaValorDiaria;
            grdValorDiaria.PageIndex = 0;
            grdValorDiaria.SelectedIndex = -1;
            grdValorDiaria.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdValorDiaria.PageIndex.ToString()));
        }

        #endregion

        #region Tela para Cadastrar/Editar uma Valor de Diária

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            switch (_status_anterior)
            {
                case StatusTela.TL_BUSCA:
                case StatusTela.TL_INSERCAO:
                    StatusAtualDaTela = StatusTela.TL_BUSCA;
                    break;
                case StatusTela.TL_NAVEGACAO:
                case StatusTela.TL_EDICAO:
                case StatusTela.ERRO:
                    //btnInserir.Visible = true;
                    lblTitulo.Text = "Listagem de Valores de Diária Federal";
                    StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
                    break;
            }
            LimparCadastro();
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                LimparMensagemDeErro();
                ValidarCadastro();
                GestorDeValorDiariaFederal GestorDeValorDiariaFederal = new GestorDeValorDiariaFederal();
                ValorDiariaFederal ValorDiaria;

                switch (StatusAtualDaTela)
                {
                    case StatusTela.TL_INSERCAO:
                        ValorDiaria = new ValorDiariaFederal();
                        ValorDiaria.IdCargo = int.Parse(ddlCargoCad.SelectedValue);
                        ValorDiaria.IdTipoDeslocamento = int.Parse(ddlTipoDeslocamentoCad.SelectedValue);
                        ValorDiaria.Valor = double.Parse(txtValorDiaria.Text.Replace(".", ","));
                        GestorDeValorDiariaFederal.Inserir(ValorDiaria);
                        break;

                    case StatusTela.TL_EDICAO:
                        ValorDiaria = GestorDeValorDiariaFederal.BuscaValorDiariaId(int.Parse(lblIdValorDiaria.Text));
                        ValorDiaria.Valor = double.Parse(txtValorDiaria.Text.Replace(".", ","));
                        GestorDeValorDiariaFederal.Atualizar(ValorDiaria);

                        //Gera log
                        GestorDeLogTransacao GestorDeLogTransacao = new GestorDeLogTransacao();
                        LogTransacao novaTransacao = new LogTransacao();
                        novaTransacao.IdUsuarioLogado = int.Parse(Session["IdUsuario"].ToString());
                        novaTransacao.Transacao = "Edição";
                        novaTransacao.Tabela = "ValorDiaria";
                        novaTransacao.Pagina = Request.Url.ToString();
                        novaTransacao.Registro = Master.ObterRegistro<ValorDiariaFederal>(ValorDiaria);
                        novaTransacao.DataTransacao = DateTime.Now;
                        GestorDeLogTransacao.Inserir(novaTransacao);
                        break;
                }
                lblTitulo.Text = "Listagem de Valores de Diária";
                MostrarMensagemDeSucesso("O seu registro foi salvo com sucesso.");
                LimparCadastro();
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaCadastrarEditar()
        {
            LimparMensagemDeErro();
            switch (StatusAtualDaTela)
            {
                case StatusTela.TL_INSERCAO:
                    lblTitulo.Text = "Cadastra Valor de Diária";
                    CarregarComboCargo(ddlCargoCad);
                    CarregarComboTipoDiaria(ddlTipoDiariaCad);
                    ddlTipoDeslocamentoCad.SelectedIndex = -1;
                    //CarregarComboTipoDeslocamento(ddlTipoDeslocamentoCad);
                    break;
                case StatusTela.TL_EDICAO:
                    lblTitulo.Text = "Edição do Valor da Diária";
                    break;
            }
            ddlCargoCad.Focus();
            btnInserir.Visible = false;
        }

        #endregion
    }
}