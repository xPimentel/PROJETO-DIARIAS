using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;


namespace ControleDiarias.Infra
{
    public class RepositorioDeLogTransacao
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeLogTransacao()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(LogTransacao novoRegistro)
        {
            this.Contexto.LogTransacao.AddObject(novoRegistro);
        }

        public void Atualizar(LogTransacao atualizaRegistro)
        {
            try
            {
                this.Contexto.LogTransacao.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(LogTransacao apagarRegistro)
        {
            this.Contexto.LogTransacao.DeleteObject(apagarRegistro);
            Commit();
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// <summary>
        /// Busca de Log de Transações por Id.
        /// </summary>
        /// <param name="id">Id do Log</param>
        /// <returns>Um objeto do Log de Transações</returns>
        public LogTransacao BuscaPorId(int id)
        {
            var objeto = (from t in Contexto.LogTransacao
                          where t.IdTransacao == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// Lista Solicitações que foram apagadas
        /// <returns>Id Solicitação</returns>
        public LogTransacao BuscaSolicitacaoExcluida(int idsolicitacao)
        {
            var objeto = (from s in Contexto.LogTransacao
                          where s.IdSolicitacao == idsolicitacao && s.Tabela.ToUpper().Contains("SOLICITACAODIARIA") && s.Transacao.ToUpper().Contains("EXCLUSÃO")
                          select s).FirstOrDefault();
            return objeto;
        }
    }
}
