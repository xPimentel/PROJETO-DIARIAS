using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeRelatorioCentroCusto
    {
        private static RepositorioDeRelatorioCentroCusto DAL { get; set; }

        public GestorDeRelatorioCentroCusto()
        {
            DAL = new RepositorioDeRelatorioCentroCusto();
        }

        /// <summary>
        /// Busca valores de centro de custo
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<RelatorioCentroCusto> BuscaRelatorioCentroCusto(DateTime DataInicial, DateTime DataFinal, int idCentroCusto, int ckEscolaViva)
        {
            if (DAL == null) DAL = new RepositorioDeRelatorioCentroCusto();
            return DAL.BuscaRelatorioCentroCusto(DataInicial, DataFinal, idCentroCusto, ckEscolaViva);
        }

        /// <summary>
        /// Busca valores de centro de custo de forma detalhada
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<vw_Relatorio_CentroCusto_Detalhado> BuscaRelatorioCentroCustoDetalhado(DateTime DataInicial, DateTime DataFinal, int idCentroCusto, int ckEscolaViva, int idServidor)
        {
            if (DAL == null) DAL = new RepositorioDeRelatorioCentroCusto();
            return DAL.BuscaRelatorioCentroCustoDetalhado(DataInicial, DataFinal, idCentroCusto, ckEscolaViva, idServidor);
        }

        /// <summary>
        /// Busca um Centro de Custo por seu Id
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<CentroCusto> BuscaCentroCustoPorId(int idCentroCusto)
        {
            if (DAL == null) DAL = new RepositorioDeRelatorioCentroCusto();
            return DAL.BuscaCentroCustoPorId(idCentroCusto);
        }
    }
}
