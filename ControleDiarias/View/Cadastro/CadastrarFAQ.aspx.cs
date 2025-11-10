using ControleDiarias.Aplicacao;
using ControleDiarias.Dominio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ControleDiarias.View.Cadastro
{
    public partial class CadastrarFAQ : System.Web.UI.Page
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
                switch (_status_atual = value)
                {
                    case StatusTela.TL_BUSCA:
                        //Pesquisa FAQ:
                        pnlPesquisa.Visible = true;
                        pnlListagem.Visible = false;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                    case StatusTela.TL_NAVEGACAO:
                        //Lista de Gerências:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = true;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeListagem();
                        break;
                    case StatusTela.TL_INSERCAO:
                    case StatusTela.TL_EDICAO:
                        //Cadastro e Edição de Gerência:
                        pnlPesquisa.Visible = false;
                        pnlListagem.Visible = false;
                        pnlCadastro.Visible = true;
                        CarregarTelaCadastro();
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

        private List<Faq> listaFaqGlobal
        {
            get
            {
                return (List<Faq>)Session["listaFaqGlobal"];
            }
            set
            {
                Session["listaFaqGlobal"] = value;
            }
        }

        private List<TipoFaq> listaTipoFaqGlobal
        {
            get
            {
                return (List<TipoFaq>)Session["listaTipoFaqGlobal"];
            }
            set
            {
                Session["listaTipoFaqGlobal"] = value;
            }
        }



        #endregion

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

        #region Tela de Busca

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
                grdFaqs.SelectedIndex = -1;
                grdFaqs.PageIndex = 0;
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
            }
            catch (Exception erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void LimparPesquisa()
        {
            txtTextoPesquisa.Text = string.Empty;
            CarregarComboTipoFaq(ddlCategoria);
            ddlCategoria.Items.Insert(0, new ListItem("Todas", "0"));
            ddlCategoria.SelectedIndex = 0;
        }

        void CarregarComboTipoFaq(DropDownList ddlTipo)
        {
            ddlTipo.Items.Clear();

            var gestor = new GestorDeTipoFaq();
            listaTipoFaqGlobal = gestor.ListarTipoFaq().OrderBy(r => r.Descricao).ToList();

            foreach (var item in listaTipoFaqGlobal)
            {
                ddlTipo.Items.Add(new ListItem(item.Descricao, item.IdTipoFaq.ToString()));
            }
        }

        private void CarregarTelaDeBusca()
        {
            LimparMensagemDeErro();
            LimparPesquisa();
            txtTextoPesquisa.Focus();

            if (Master.NivelDeAcesso == Acesso.Administrador)
                btnInserir.Visible = true;
        }

        #endregion

        #region Tela de Listagem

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

            if (grdFaqs.PageCount < num_fim)
                num_fim = grdFaqs.PageCount;

            for (; num_ini < num_fim; num_ini++)
            {
                tab.Rows.Add(new object[] { (num_ini + 1).ToString(), num_ini.ToString() });
            }
            rptPagerNoticia.DataSource = tab;
            rptPagerNoticia.DataBind();
        }

        protected void rptPagerNoticia_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int pagina = -1;
            bool atualizar = false;

            LimparMensagemDeErro();
            grdFaqs.SelectedIndex = -1;//LinhaSelecionada =

            switch (e.CommandName.ToLower())
            {
                case "prior":
                    pagina = grdFaqs.PageIndex - 1;
                    atualizar = pagina >= 0;
                    break;
                case "select":
                    atualizar = int.TryParse(e.CommandArgument.ToString(), out pagina);
                    break;
                case "next":
                    pagina = grdFaqs.PageIndex + 1;
                    atualizar = pagina < grdFaqs.PageCount;
                    break;
            }

            if (atualizar)
                grdFaqs.PageIndex = pagina;

            grdFaqs.DataSource = listaFaqGlobal;
            grdFaqs.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdFaqs.PageIndex.ToString()));
        }

        #endregion

        protected void grdFaqs_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowIndex >= 0)
                {
                    Faq faq = listaFaqGlobal[e.Row.RowIndex + (grdFaqs.PageIndex * 5)];

                    if (faq != null)
                    {
                        var gestor = new GestorDeTipoFaq();
                        var tipofaq = listaTipoFaqGlobal.SingleOrDefault(r => r.IdTipoFaq == faq.IdTipoFaq);

                        e.Row.Cells[2].Text = tipofaq.Descricao;
                        e.Row.Cells[3].Text = faq.Pergunta.Length < 30 ? faq.Pergunta : faq.Pergunta.Substring(0, 30) + "...";
                        e.Row.Cells[4].Text = faq.Resposta.Length < 30 ? faq.Resposta : faq.Resposta.Substring(0, 30) + "...";
                    }
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnRetPesquisa_Click(object sender, EventArgs e)
        {
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                int codigoFaq = grdFaqs.SelectedIndex >= 0 ? int.Parse(grdFaqs.DataKeys[grdFaqs.SelectedIndex].Value.ToString()) : -1;

                if (codigoFaq < 0)
                    throw new ArgumentException("Favor selecionar uma FAQ.");

                //Abrir uma janela em popup solicitando confirmacao:
                BoxConfirmarExclusaoFaq.ExibirMensagem("Tem certeza que deseja Excluir esta FAQ?");
                lblIdFaq.Text = codigoFaq.ToString();
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void btnEditar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                int codigoFaq = grdFaqs.SelectedIndex >= 0 ? int.Parse(grdFaqs.DataKeys[grdFaqs.SelectedIndex].Value.ToString()) : -1;

                if (codigoFaq < 0)
                    throw new ArgumentException("Favor selecionar a FAQ para a edição.");

                var gestor = new GestorDeFaq();
                var registro = gestor.BuscaPorId(codigoFaq);

                lblIdFaq.Text = registro.IdFaq.ToString();

                StatusAtualDaTela = StatusTela.TL_EDICAO;
            }
            catch (Exception erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        protected void BoxConfirmarExclusaoFaq_Confirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                var gestor = new GestorDeFaq();
                var registro = gestor.BuscaPorId(int.Parse(lblIdFaq.Text));
                gestor.Excluir(registro);

                lblIdFaq.Text = string.Empty;

                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
                MostrarMensagemDeSucesso("Exclusão da Solicitação(s) foi efetuada com sucesso.");
            }
            catch (Exception erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        private void CarregarTelaDeListagem()
        {
            var gstFaq = new GestorDeFaq();
            int categoria_id = Convert.ToInt32(ddlCategoria.SelectedValue);
            btnEditar.Visible = false;

            grdFaqs.SelectedIndex = -1;
            grdFaqs.PageIndex = 0;
            List<Faq> listaFaq = new List<Faq>();

            listaFaq = gstFaq.BuscaFaqCategoria(categoria_id, txtTextoPesquisa.Text);

            //Ativar os botões de edição e exclusão se houver registros.
            btnExcluir.Visible = listaFaq != null && listaFaq.Count > 0;
            btnEditar.Visible = listaFaq != null && listaFaq.Count > 0;

            listaFaqGlobal = null;
            listaFaqGlobal = listaFaq.OrderBy(r => r.IdTipoFaq).ToList();
            grdFaqs.DataSource = null;

            //Exibe a listagem
            grdFaqs.DataSource = listaFaq;
            grdFaqs.PageIndex = 0;
            grdFaqs.SelectedIndex = -1;
            grdFaqs.DataBind();
            CarregarBarraDePaginacao(int.Parse(grdFaqs.PageIndex.ToString()));
        }

        #endregion

        #region Tela de Editar/Inserir uma FAQ

        private void LimparCadastro()
        {
            txtPergunta_edit.Text = string.Empty;
            txtRespota_edit.Text = string.Empty;
            CarregarComboTipoFaq(ddlCategoria_edit);
            ddlCategoria_edit.Items.Insert(0, new ListItem("Selecione...", "0"));
            ddlCategoria_edit.SelectedIndex = 0;
        }

        private void CarregarTelaCadastro()
        {
            LimparMensagemDeErro();
            LimparCadastro();
            try
            {
                if (StatusAtualDaTela == StatusTela.TL_EDICAO)
                {
                    var gestor = new GestorDeFaq();
                    var registro = gestor.BuscaPorId(int.Parse(lblIdFaq.Text));
                    txtPergunta_edit.Text = registro.Pergunta;
                    txtRespota_edit.Text = registro.Resposta;
                    ddlCategoria_edit.SelectedValue = registro.IdTipoFaq.ToString();
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeAlerta(erro.Message);
            }
        }

        private void ValidaCampos()
        {
            if (string.IsNullOrEmpty(txtPergunta_edit.Text))
                throw new ArgumentException("Informe a pergunta.");

            if (ddlCategoria_edit.SelectedIndex < 1)
                throw new ArgumentException("Selecione a categoria.");

            if (string.IsNullOrEmpty(txtRespota_edit.Text))
                throw new ArgumentException("Informe a resposta.");
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            try
            {
                var gestor = new GestorDeFaq();

                ValidaCampos();

                Faq registro;

                switch (StatusAtualDaTela)
                {
                    case StatusTela.TL_INSERCAO:
                        registro = new Faq();
                        registro.Pergunta = txtPergunta_edit.Text;
                        registro.IdTipoFaq = Convert.ToInt32(ddlCategoria_edit.SelectedValue);
                        registro.Resposta = txtRespota_edit.Text;
                        gestor.Inserir(registro);
                        break;

                    case StatusTela.TL_EDICAO:
                        registro = gestor.BuscaPorId(Convert.ToInt32(lblIdFaq.Text));
                        registro.Pergunta = txtPergunta_edit.Text;
                        registro.IdTipoFaq = Convert.ToInt32(ddlCategoria_edit.SelectedValue);
                        registro.Resposta = txtRespota_edit.Text;
                        gestor.Atualizar(registro);
                        break;
                }
                MostrarMensagemDeSucesso("A pergunta frequente (FAQ) foi salva com sucesso.");
                LimparCadastro();
                StatusAtualDaTela = StatusTela.TL_NAVEGACAO;
            }
            catch (Exception erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion

    }
}