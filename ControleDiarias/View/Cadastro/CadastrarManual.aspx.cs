using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ControleDiarias.View.Cadastro
{
    public partial class CadastrarManual : System.Web.UI.Page
    {
        #region Controle de mensagem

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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CarregarTelaEdicao();
            }
        }

        private void CarregarTelaEdicao()
        {
            LimparMensagemDeErro();
        }

        void ValidarUpload(ref FileUpload fupArquivo)
        {
            if (!fupArquivo.HasFile)
                throw new ArgumentException("Nenhum arquivo selecionado!");
            if (fupArquivo.PostedFile.ContentType != "application/pdf")
                throw new ArgumentException("O formato do Arquivo invalido, só é permitido PDF!");
            //if (fupArquivo.PostedFile.ContentLength > 512000)
            //    throw new ArgumentException("Arquivo com tamanho maximo de 500 Kb");
        }

        protected void btn_Carregar(object sender, EventArgs e)
        {
            LimparMensagemDeErro();

            if (TelaCarregarArquivo.Cancelar == 1) // Variavel para controle do evento do botão cancelar
            {
                LimparMensagemDeErro();
            }
            else
            {
                FileUpload fupArquivo = TelaCarregarArquivo.File;
                try
                {
                    ValidarUpload(ref fupArquivo);
                    string pasta_fisica = MapPath("~/View/Ajuda/Arquivos/");
                    string filename = "ManualSistemaControleDiarias.pdf";
                    if (File.Exists(pasta_fisica + filename))
                        File.Delete(pasta_fisica + filename);

                    fupArquivo.SaveAs(pasta_fisica + filename);

                    MostrarMensagemDeSucesso("Manual atualizado com Sucesso!");
                }
                catch (ArgumentException erro)
                {
                    MostrarMensagemDeErro(erro.Message);
                }
            }
        }

        protected void btnVisualizar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/View/Ajuda/Manual.aspx");
        }
    }
}