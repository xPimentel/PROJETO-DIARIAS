using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ControleDiarias.UserControl
{
    public partial class wucConfirmarExclusao : System.Web.UI.UserControl
    {
        public event EventHandler ExclusaoConfirmada;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                _msgLabel.Text = string.Empty;
            }
        }

        public void ExibirMensagem(string msg)
        {
            _msgLabel.Text = msg;
            ModalConfirmarExclusao.Show();
        }

        protected void btnFechar_Click(object sender, ImageClickEventArgs e)
        {
            ModalConfirmarExclusao.Hide();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            ModalConfirmarExclusao.Hide();
        }

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            //Disparar o evento indicando que a exclusao doi confirmada:
            if (ExclusaoConfirmada != null)
                ExclusaoConfirmada(this, EventArgs.Empty);
        }
    }
}