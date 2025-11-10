using System;
using System.Collections.Generic;
using System.Linq;
using ControleDiarias.Dominio;
using System.Data;

namespace ControleDiarias.Infra
{
    public class RepositorioDeFaq
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeFaq()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(Faq novoRegistro)
        {
            //this.Contexto.Faqs.AddObject(novoRegistro);
            Contexto.Faqs.AddObject(novoRegistro);

            //using (var contexto = new ControleDiarias_Entities())
            //{
            //    StringBuilder sql = new StringBuilder();
            //    sql.Append("INSERT INTO Faqs (IdTipoFaq, Pergunta, Resposta) ");
            //    sql.Append("VALUES (@IdTipoFaq, @Pergunta, @Resposta);");

            //    var @params = new[]{
            //        new SqlParameter("IdTipoFaq", novoRegistro.IdTipoFaq),
            //        new SqlParameter("Pergunta", novoRegistro.Pergunta),
            //        new SqlParameter("Resposta", novoRegistro.Resposta)
            //    };

            //    // Executar
            //    contexto.ExecuteStoreQuery<object>(sql.ToString(), @params);
            //}
        }

        public void Atualizar(Faq atualizaRegistro)
        {
            try
            {
                this.Contexto.Faqs.ApplyCurrentValues(atualizaRegistro);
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

        public void Excluir(Faq apagarRegistro)
        {
            this.Contexto.Faqs.DeleteObject(apagarRegistro);
        }

        public List<Faq> ListarFaq()
        {
            var objeto = (from s in Contexto.Faqs
                          select s).ToList();

            return objeto;
        }

        public List<Faq> BuscaFaqCategoria(int categoria_id)
        {
            var objeto = (from t in Contexto.Faqs
                          where t.IdTipoFaq == categoria_id
                          select t).ToList();

            return objeto;
        }

        public List<Faq> BuscaFaqCategoria(int categoria_id, string texto)
        {
            var objeto = (from t in Contexto.Faqs
                          where ((categoria_id == 0) || (t.IdTipoFaq == categoria_id)) &&
                          (t.Pergunta.Contains(texto) || t.Resposta.Contains(texto))
                          select t).ToList();

            return objeto;
        }

        public Faq BuscaPorId(int id)
        {
            var objeto = (from t in Contexto.Faqs
                          where t.IdFaq == id
                          select t).FirstOrDefault();

            return objeto;
        }
    }
}
