using System;
using System.IO;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace ControleDiarias.View.Ajuda
{
    public partial class Manual : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ExibirManual();
            }
        }

        private void ExibirManual()
        {
            string pasta_virtual = "Arquivos/";
            string pasta_fisica = MapPath("~/View/Ajuda/Arquivos/");
            string filename = "ManualSistemaControleDiarias.pdf";
            if (File.Exists(pasta_fisica + filename))
                ShowPdf1.FilePath = pasta_virtual + filename;
            else
                ShowPdf1.FilePath = pasta_virtual + "SEMMANUAL.pdf";

            //    using (PdfDocument document = PdfDocument.Open(@pasta_virtual + filename)) 
            //    {
            //        foreach (Page page in document.GetPages())
            //        {
            //            string pageText = page.Text;

            //            foreach (Word word in page.GetWords())
            //            {
            //                Console.WriteLine(word.Text);
            //            }
            //        }
            //    }
            //else
            //    using (PdfDocument document = PdfDocument.Open(@pasta_virtual + "SEMMANUAL.pdf"))
            //    {
            //        foreach (Page page in document.GetPages())
            //        {
            //            string pageText = page.Text;

            //            foreach (Word word in page.GetWords())
            //            {
            //                Console.WriteLine(word.Text);
            //            }
            //        }
            //    }
        }

    }
}