using ControleDiarias.Dominio;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ControleDiarias.Aplicacao
{
    public static class Util
    {
        public static void FocusControlOnPageLoad(string ClientID, Page page) => page.RegisterClientScriptBlock("CtrlFocus", "<script> \r\n            function ScrollView()\r\n            {\r\n                 var el = document.getElementById('" + ClientID + "')\r\n                 if (el != null)\r\n                 {        \r\n                    el.scrollIntoView();\r\n                    el.focus();\r\n                 }\r\n            }\r\n            window.onload = ScrollView;\r\n            </script>");

        public static bool EnviarEmail(Email novoEmail, List<ListItem> ListCC, string pathAnexo)
        {
            string assunto = novoEmail.Assunto;
            Convert.ToDateTime(novoEmail.DataRegistro);
            string descricao = novoEmail.Descricao;
            string emailDestinatario = novoEmail.EmailDestinatario;
            string nomeDestinatario = novoEmail.NomeDestinatario;
            MailMessage message = new MailMessage();
            message.From = new MailAddress("atendimento@sedu.es.gov.br", "Sistema de Controle de Diária");
            if (!string.IsNullOrEmpty(emailDestinatario) && !string.IsNullOrEmpty(nomeDestinatario))
            {
                MailAddress mailAddress = new MailAddress(emailDestinatario.ToLower(), nomeDestinatario);
                message.To.Add(mailAddress);
            }
            if (ListCC != null)
            {
                foreach (ListItem listItem in ListCC)
                {
                    MailAddress mailAddress = new MailAddress(listItem.Value, listItem.Text);
                    message.To.Add(mailAddress);
                }
            }
            message.Subject = assunto;
            message.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(descricao, (Encoding)null, "text/html"));
            message.SubjectEncoding = Encoding.GetEncoding("ISO-8859-1");
            message.BodyEncoding = Encoding.GetEncoding("ISO-8859-1");
            message.Priority = MailPriority.High;
            message.IsBodyHtml = true;
            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Host = ConfigurationManager.AppSettings["smtpSedu"];
            smtpClient.Port = 25;
            smtpClient.Credentials = (ICredentialsByHost)new NetworkCredential("faleconosco@sedu.es.gov.br", "sedu@2011");
            smtpClient.EnableSsl = false;
            smtpClient.UseDefaultCredentials = true;
            if (!string.IsNullOrEmpty(pathAnexo))
                message.Attachments.Add(new Attachment(HttpContext.Current.Server.MapPath(pathAnexo)));
            try
            {
                smtpClient.Send(message);
                smtpClient.Dispose();
                message.Dispose();
                if (!string.IsNullOrEmpty(pathAnexo))
                    System.IO.File.Delete(HttpContext.Current.Server.MapPath(pathAnexo));
                return true;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }
    }
}