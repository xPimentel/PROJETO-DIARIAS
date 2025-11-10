using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace ControleDiarias
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {

        }

        protected void Session_Start(object sender, EventArgs e)
        {
            // Código que é executado quando uma nova sessão é iniciada
            Session["LastErrorCode"] = null;
            Session["LastErrorType"] = null;
            Session["LastErrorMsg"] = null;
            Session["LastErrorPage"] = null;
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception LastError = Server.GetLastError();
            HttpContext context = HttpContext.Current;

            if (context == null || context.Session == null) return;

            if (LastError != null)
            {
                if (LastError.GetBaseException() is ArgumentException)
                {
                    //Erro customisado:
                    string[] valores = (LastError.GetBaseException() as ArgumentException).Message.Split(new char[] { '\n' });
                    context.Session["LastErrorMsg"] = valores.Length > 0 ? valores[0] : string.Empty;
                    context.Session["LastErrorType"] = (LastError.GetBaseException() as ArgumentException).ParamName;
                    context.Session["LastErrorPage"] = Request.Url.ToString();
                    context.Session["LastErrorCode"] = "-1";
                }
                else
                {
                    //Erro desconhecido:
                    context.Session["LastErrorMsg"] = LastError.GetBaseException().Message;
                    context.Session["LastErrorType"] = "????";
                    context.Session["LastErrorPage"] = Request.Url.ToString();
                    context.Session["LastErrorCode"] = string.Format("{0:X}", LastError.GetBaseException().Message.Trim().GetHashCode());
                }
            }
            else
            {
                context.Session["LastErrorPage"] = null;
                context.Session["LastErrorType"] = null;
                context.Session["LastErrorCode"] = null;
                context.Session["LastErrorMsg"] = null;
            }
            Server.ClearError();

            Response.Redirect("~/Erro.aspx");
        }

        protected void Session_End(object sender, EventArgs e)
        {
            // Forçando o abandono de sessão.
            //Session.Abandon();
        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}