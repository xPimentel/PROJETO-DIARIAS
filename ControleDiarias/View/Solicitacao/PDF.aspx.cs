using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace ControleDiarias.View.Solicitacao
{
    public partial class PDF : System.Web.UI.Page
    {
        #region Estados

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

        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                //Gerar o PDF na pagina
                string extension = string.Empty;
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "inline; filename=" + Session["NomePDF"] + extension); //inline abre na pagina ou attachment gera o arquivo pdf.
                Response.BinaryWrite((byte[])Session["PDF"]);
                Response.Flush(); // download  
                Response.End();

                //Warning[] warnings;
                //string[] streamIds;
                //string mimeType = string.Empty;
                //string encoding = string.Empty;
                //string extension = string.Empty;

                //byte[] bytes = ReportViewer.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamIds, out warnings);
                //Response.Buffer = true;
                //Response.Clear();
                //Response.ContentType = mimeType;
                //Response.AddHeader("content-disposition", "inline; filename= SOLICITAÇÃO DE DIÁRIA - " + Solicitacao[0].NomeServidor.ToString() + " (VIAGEM: " + Solicitacao[0].DataViagem.ToString().Replace("/", "-").Substring(0, 10) + ")." + extension);
                //Response.OutputStream.Write(bytes, 0, bytes.Length); // criação do PDF  
                //Response.Flush(); // download  
                //Response.End();
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
        }

        #endregion
    }
}