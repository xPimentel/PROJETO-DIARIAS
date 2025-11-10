using System;
using System.Collections.Generic;
using System.Linq;
using ControleDiarias.Dominio;
using System.Data;

namespace ControleDiarias.Infra
{
    public class RepositorioDeTipoFaq
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeTipoFaq()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(TipoFaq novoRegistro)
        {
            this.Contexto.TipoFaqs.AddObject(novoRegistro);
        }

        public void Atualizar(TipoFaq atualizaRegistro)
        {
            try
            {
                this.Contexto.TipoFaqs.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
                //Response.Write("<script>alert(\"" + erro.Message + "\")</script>");
            }
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        public void Excluir(TipoFaq apagarRegistro)
        {
            this.Contexto.TipoFaqs.DeleteObject(apagarRegistro);
        }

        public List<TipoFaq> ListarTipoFaq()
        {
            var objeto = (from s in Contexto.TipoFaqs
                          select s).ToList();

            return objeto;
        }

    }
}
