using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeRelatorioSolicitacao
    {
        private static RepositorioDeRelatorioSolicitacao DAL { get; set; }

        public GestorDeRelatorioSolicitacao()
        {
            DAL = new RepositorioDeRelatorioSolicitacao();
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
            if (DAL == null) DAL = new RepositorioDeRelatorioSolicitacao();
            return DAL.BuscaRelatorioSolicitacao(viagem, retorno, depart, idServidor, idTpDiaria, processo);
        }

        /// <summary>
        /// Busca geral das Solicitações de Diária
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<vw_Relatorio_Solicitacao> BuscaRelatorioSolicitacao()
        {
            if (DAL == null) DAL = new RepositorioDeRelatorioSolicitacao();
            return DAL.BuscaRelatorioSolicitacao();
        }
    }
}
