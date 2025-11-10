using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;

namespace ControleDiarias.Infra
{
    public class RepositorioDeRelatorioSolicitacao
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeRelatorioSolicitacao()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();

        }

        /// <summary>
        /// Busca das Solicitações de Diária por Filtros
        /// </summary>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <param name="depart"></param>
        /// <param name="idServidor"></param>
        /// <returns></returns>
        public List<vw_Relatorio_Solicitacao> BuscaRelatorioSolicitacao(DateTime viagem, DateTime retorno, string depart, int idServidor, int idTpDiaria, string processo)
        {
            IQueryable<vw_Relatorio_Solicitacao> objeto = Contexto.vw_Relatorio_Solicitacao;
            if (viagem != DateTime.MinValue)
                objeto = objeto.Where(p => p.DataViagem >= viagem);
            if (retorno != DateTime.MinValue)
                objeto = objeto.Where(p => p.DataViagem <= retorno);
            if (!string.IsNullOrEmpty(depart))
                objeto = objeto.Where(p => p.DepartSolicitante.ToUpper().Contains(depart.ToUpper()));
            if (!string.IsNullOrEmpty(processo))
                objeto = objeto.Where(p => p.Processo == processo);
            if (idServidor > 0)
                objeto = objeto.Where(p => p.IdServidor == idServidor);
            if (idTpDiaria > 0)
                objeto = objeto.Where(p => p.IdTipoDiaria == idTpDiaria);

            return objeto.OrderBy(p => p.DataViagem).ToList();
        }

        /// <summary>
        /// Busca geral das Solicitações de Diária
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<vw_Relatorio_Solicitacao> BuscaRelatorioSolicitacao()
        {
            return this.Contexto.vw_Relatorio_Solicitacao.ToList();
        }
    }
}
