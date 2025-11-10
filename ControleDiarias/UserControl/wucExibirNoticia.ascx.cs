using ControleDiarias.Aplicacao;
using ControleDiarias.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ControleDiarias.UserControl
{
    public partial class wucExibirNoticia : System.Web.UI.UserControl
    {
        public event EventHandler LeituraConfirmada;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void ExibirNoticia(int id_noticia, bool foi_lida)
        {
            var gestor = new GestorDeNoticia();
            var noticia = gestor.BuscaNoticia(id_noticia);

            lblTitulo.Text = noticia.Titulo.ToString();
            lblData.Text = noticia.DataNoticias.ToString().Substring(0, 10);
            lblNoticia.Text = noticia.Noticia.ToString();

            btnConfirmarLeitura.Visible = !foi_lida;

            ModalExibirNoticia.Show();
        }

        protected void btnConfirmarLeitura_Click(object sender, EventArgs e)
        {
            //Disparar o evento indicando que a exclusao doi confirmada:
            if (LeituraConfirmada != null)
                LeituraConfirmada(this, EventArgs.Empty);
        }

        protected void btnFechar_Click(object sender, ImageClickEventArgs e)
        {
            ModalExibirNoticia.Hide();
        }

    }
}