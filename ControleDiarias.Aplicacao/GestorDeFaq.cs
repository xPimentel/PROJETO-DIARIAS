using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;
using System.Transactions;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeFaq
    {
        private RepositorioDeFaq DAL { get; set; }

        public GestorDeFaq()
        {
            DAL = new RepositorioDeFaq();
        }

        public void Inserir(Faq novoRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeFaq();
            using (var transacao = new TransactionScope())
            {
                DAL.Inserir(novoRegistro);
                try
                {
                    DAL.Commit();
                    transacao.Complete();
                }
                catch (Exception erro)
                {
                    throw erro;
                }
            }
        }

        public void Atualizar(Faq atualizaRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeFaq();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(Faq apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeFaq();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        public List<Faq> ListarFaq()
        {
            if (DAL == null) DAL = new RepositorioDeFaq();
            return DAL.ListarFaq();
        }

        public List<Faq> BuscaFaqCategoria(int categoria_id)
        {
            if (DAL == null) DAL = new RepositorioDeFaq();
            return DAL.BuscaFaqCategoria(categoria_id);
        }

        public Faq BuscaPorId(int id)
        {
            if (DAL == null) DAL = new RepositorioDeFaq();
            return DAL.BuscaPorId(id);
        }

        public List<Faq> BuscaFaqCategoria(int categoria_id, string texto)
        {
            if (DAL == null) DAL = new RepositorioDeFaq();
            return DAL.BuscaFaqCategoria(categoria_id, texto);
        }
    }
}
