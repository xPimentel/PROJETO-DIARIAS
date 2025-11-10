using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeRelatorioPagamento
    {
        private static RepositorioDeRelatorioPagamento DAL { get; set; }

        public GestorDeRelatorioPagamento()
        {
            DAL = new RepositorioDeRelatorioPagamento();
        }

        /// <summary>
        /// Busca de vw_Relatorio_Pagamento por Id.
        /// </summary>
        /// <param name="id">Id do vw_Relatorio_Pagamento</param>
        /// <returns>Um objeto do tipo vw_Relatorio_Pagamento</returns>
        public static vw_Relatorio_Pagamento BuscaRelatorioPagamento(int id)
        {
            DAL = new RepositorioDeRelatorioPagamento();
            return DAL.BuscaRelatorioPagamento(id);
        }

        /// <summary>
        /// Busca geral dos Pagamentos
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public static List<vw_Relatorio_Pagamento> BuscaRelatorioPagamento()
        {
            if (DAL == null) DAL = new RepositorioDeRelatorioPagamento();
            return DAL.BuscaRelatorioPagamento();
        }

        /// <summary>
        /// Relatório Estatístico de Pagamento de Diárias.
        /// </summary>
        /// <param name="idServidor"></param>
        /// <param name="processo"></param>
        /// <param name="viagem"></param>
        /// <param name="dtfim"></param>
        /// <returns></returns>
        public List<RelatorioPagamento> BuscaRelatorioPagamentoEstat(int idServidor, string processo, string depart, int idTpDiaria, DateTime dtini, DateTime dtfim)
        {
            if (DAL == null) DAL = new RepositorioDeRelatorioPagamento();
            return DAL.BuscaRelatorioPagamentoEstat(idServidor, processo, depart, idTpDiaria, dtini, dtfim);
        }

        /// <summary>
        /// Relatório de Pagamento de Diárias.
        /// </summary>
        /// <param name="idServidor"></param>
        /// <param name="processo"></param>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <returns></returns>
        public static List<vw_Relatorio_Pagamento> BuscaRelatorioPagamento(int idServidor, string processo, string depart, int idTpDiaria, DateTime viagem, DateTime retorno, Boolean valor)
        {
            if (DAL == null) DAL = new RepositorioDeRelatorioPagamento();
            return DAL.BuscaRelatorioPagamento(idServidor, processo, depart, idTpDiaria, viagem, retorno, valor);
        }
    }
}
