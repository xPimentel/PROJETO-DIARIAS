using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Data;
using ControleDiarias.Dominio;
using ControleDiarias.Aplicacao;

namespace ControleDiarias
{
    public partial class Default : System.Web.UI.Page
    {
        bool leu_todas_as_noticias;

        protected void Page_Load(object sender, EventArgs e)
        {
            Session["LastErrorCode"] = null;
            Session["LastErrorMsg"] = null;
            Session["LastErrorPage"] = null;

            if (!Page.IsPostBack)
            {
                LimparMensagemDeErro();
                ckbFiltrarNoticia.Checked = true;
                CarregarNoticias();

                if (!Master.LeuTodasNoticias)
                    MostrarMensagemDeAlerta("Existem mensagens sem confirmação de leitura.");
            }
        }

        private void CarregarNoticias()
        {
            var gestor = new GestorDeNoticia();

            // Fazer o filtro de notícias por tipo de acesso
            var lista_noticia_disponivel = gestor.BuscaNoticias(1, 1);
            _listaNoticiaLida = gestor.BuscarNoticiasLidasPeloUsuario(Master.IdUsuario);

            //Forca a verificacao de leitura das noticias:
            Master.LeuTodasNoticias = false;
            this.leu_todas_as_noticias = true;

            Repeater1.DataSource = lista_noticia_disponivel;
            Repeater1.DataBind();

            Master.LeuTodasNoticias = this.leu_todas_as_noticias;

            ckbFiltrarNoticia_CheckedChanged(null, null);
        }

        #region Mensagem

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

        #endregion

        #region Dados na Memória

        private List<NoticiaUsuario> _listaNoticiaLida
        {
            get
            {
                return (List<NoticiaUsuario>)Session["_listaNoticiaLida"];
            }
            set
            {
                Session["_listaNoticiaLida"] = value;
            }
        }

        #endregion

        protected void Repeater1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
            {
                var noticia = e.Item.DataItem as Noticias;
                var lblTitulo = e.Item.FindControl("lblTitulo") as Label;
                var lblNoticia = e.Item.FindControl("lblNoticia") as Label;
                var lblData = e.Item.FindControl("lblData") as Label;
                var lblSituacaoLeitura = e.Item.FindControl("lblSituacaoLeitura") as Label;
                var btnLerNoticia = e.Item.FindControl("btnLerNoticia") as Button;

                lblTitulo.Text = noticia.Titulo.ToString();
                lblNoticia.Text = noticia.Noticia.Length > 200 ? noticia.Noticia.ToString().Substring(0, 200) + "  ......" : noticia.Noticia.ToString();
                lblData.Text = noticia.DataNoticias.ToString();
                btnLerNoticia.CommandArgument = noticia.IdNoticias.ToString();

                if (_listaNoticiaLida.Count(r => r.IdNoticia == noticia.IdNoticias) > 0)
                {
                    lblSituacaoLeitura.Text = "Lida";
                    lblSituacaoLeitura.CssClass = "label-success";
                }
                else
                {
                    this.leu_todas_as_noticias = false;
                    lblSituacaoLeitura.Text = "Não Lida";
                    lblSituacaoLeitura.CssClass = "label-warning";
                }
            }
        }

        protected void Repeater1_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "EXIBIR")
            {
                lblIdNoticia.Text = e.CommandArgument.ToString();
                int id_noticia = Convert.ToInt32(lblIdNoticia.Text);
                bool foi_lida = _listaNoticiaLida.Count(r => r.IdNoticia == id_noticia) > 0;

                //Abrir uma janela em popup para o usuario ler a noticia e confirmar a leitura:
                BoxExibirNoticia.ExibirNoticia(id_noticia, foi_lida);
            }
        }

        protected void ckbFiltrarNoticia_CheckedChanged(object sender, EventArgs e)
        {
            var gestor = new GestorDeNoticia();

            // Fazer o filtro de notícias por tipo de acesso
            var lista_noticia_disponivel = gestor.BuscaNoticias(1, 1);

            if (ckbFiltrarNoticia.Checked)
            {
                //Remove as noticias lidas:
                int i = 0;
                while (i < lista_noticia_disponivel.Count)
                {
                    var noticia = lista_noticia_disponivel[i];
                    if (_listaNoticiaLida.Count(r => r.IdNoticia == noticia.IdNoticias) > 0)
                        lista_noticia_disponivel.Remove(noticia);
                    else
                        i++;
                }
            }

            Repeater1.DataSource = lista_noticia_disponivel;
            Repeater1.DataBind();

            if (lista_noticia_disponivel.Count == 0)
            {
                var FooterTemplate = Repeater1.Controls[Repeater1.Controls.Count - 1].Controls[0];
                FooterTemplate.FindControl("lblVazio").Visible = true;
            }
        }

        protected void BoxExibirNoticia_LeituraConfirmada(object sender, EventArgs e)
        {
            LimparMensagemDeErro();

            try
            {
                var gestor = new GestorDeNoticia();
                var id_noticia = Convert.ToInt32(lblIdNoticia.Text);

                gestor.ConfirmarLeituraLidaPeloUsuario(id_noticia, Master.IdUsuario);

                CarregarNoticias();

                MostrarMensagemDeSucesso("Leitura confirmada!");
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }
    }
}