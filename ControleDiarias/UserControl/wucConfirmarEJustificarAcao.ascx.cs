using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ControleDiarias.UserControl
{
    public partial class wucConfirmarEJustificarAcao : System.Web.UI.UserControl
    {
        public event EventHandler AcaoConfirmada;
        public String Justificativa;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                _msgLabel.Text = string.Empty;
            }
        }

        public void ExibirMensagem(string msg)
        {
            txtJustificativa.Text = string.Empty;
            this.Justificativa = string.Empty;
            _msgLabel.Text = msg;
            ModalConfirmarAcao.Show();
        }

        protected void btnFechar_Click(object sender, ImageClickEventArgs e)
        {
            ModalConfirmarAcao.Hide();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            ModalConfirmarAcao.Hide();
        }

        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
            this.Justificativa = txtJustificativa.Text;

            //Disparar o evento indicando que a solicitaçaõ foi confirmada:
            if (AcaoConfirmada != null)
                AcaoConfirmada(this, EventArgs.Empty);
        }
    }
}