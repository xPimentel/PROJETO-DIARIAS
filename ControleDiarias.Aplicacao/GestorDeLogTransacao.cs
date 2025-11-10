using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;


namespace ControleDiarias.Aplicacao
{
    public class GestorDeLogTransacao
    {
        private RepositorioDeLogTransacao DAL { get; set; }

        public GestorDeLogTransacao()
        {
            DAL = new RepositorioDeLogTransacao();
        }

        public void Inserir(LogTransacao novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeLogTransacao();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(LogTransacao atualizaRegistro)
        {

            if (DAL == null)
                DAL = new RepositorioDeLogTransacao();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(LogTransacao apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeLogTransacao();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        /// Busca de Log de Transações por Id.
        /// </summary>
        /// <param name="id">Id do Log</param>
        /// <returns>Um objeto do Log de Transações</returns>
        public LogTransacao BuscaPorId(int id)
        {
            DAL = new RepositorioDeLogTransacao();
            return DAL.BuscaPorId(id);
        }

        /// Lista Solicitações que foram apagadas
        /// <returns>Id Solicitação</returns>
        public LogTransacao BuscaSolicitacaoExcluida(int idsolicitacao)
        {
            DAL = new RepositorioDeLogTransacao();
            return DAL.BuscaSolicitacaoExcluida(idsolicitacao);
        }
    }
}
