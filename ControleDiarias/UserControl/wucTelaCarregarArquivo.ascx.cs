using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ControleDiarias.UserControl
{
    // Delegate
    //public delegate void MyEventHandler(object sender, MyEventArgs e);
    //public class MyEventArgs : EventArgs
    //{
    //    private FileUpload EventInfo;

    //    public MyEventArgs(FileUpload arq)
    //    {
    //        EventInfo = arq;
    //    }

    //    public FileUpload GetInfo()
    //    {
    //        return EventInfo;
    //    }
    //}

    public partial class wucTelaCarregarArquivo : System.Web.UI.UserControl
    {
        public event EventHandler CarregarArq;

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //Disparar o evento indicando:
            if (CarregarArq != null)
            {
                lblCanlelar.Text = "0";// Variavel para controle do evento do botão cancelar
                this.CarregarArq(this, EventArgs.Empty); //new MyEventArgs(fupArquivo));
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            //Disparar o evento indicando:
            if (CarregarArq != null)
            {
                lblCanlelar.Text = "1";// Variavel para controle do evento do botão cancelar
                this.CarregarArq(this, EventArgs.Empty);
            }
        }

        public FileUpload File
        {
            get { return this.fupArquivo; }
        }

        public int Cancelar
        {
            get { return  int.Parse(this.lblCanlelar.Text); }
        }
    }
}