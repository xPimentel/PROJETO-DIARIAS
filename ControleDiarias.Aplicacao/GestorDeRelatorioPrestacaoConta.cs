using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeRelatorioPrestacaoConta
    {
        private static RepositorioDeRelatorioPrestacaoConta DAL { get; set; }

        public GestorDeRelatorioPrestacaoConta()
        {
            DAL = new RepositorioDeRelatorioPrestacaoConta();
        }

        /// <summary>
        /// Busca dos Processos de Diárias por Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Um objeto do tipo vw_Relatorio_Prestacao_Conta</returns>
        public static vw_Relatorio_Prestacao_Conta BuscaRelatorioPrestacaoConta(int id)
        {
            DAL = new RepositorioDeRelatorioPrestacaoConta();
            return DAL.BuscaRelatorioPrestacaoConta(id);
        }

        /// <summary>
        /// Busca geral dos Processos de Diárias
        /// </summary>
        /// <returns>Uma lista de objetos do tipo vw_Relatorio_Diaria</returns>
        public static List<vw_Relatorio_Prestacao_Conta> BuscaRelatorioPrestacaoConta()
        {
            DAL = new RepositorioDeRelatorioPrestacaoConta();
            return DAL.BuscaRelatorioPrestacaoConta();
        }

        /// <summary>
        /// Busca dos Processos de Diárias
        /// </summary>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <param name="idGerencia"></param>
        /// <param name="idServidor"></param>
        /// <returns></returns>
        public static List<vw_Relatorio_Prestacao_Conta> BuscaRelatorioPrestacaoConta(DateTime dt_inicial, DateTime dt_final, int idGerencia, int idServidor, int idTipoPrestouConta, string processo)
        {
            DAL = new RepositorioDeRelatorioPrestacaoConta();
            return DAL.BuscaRelatorioPrestacaoConta(dt_inicial, dt_final, idGerencia, idServidor, idTipoPrestouConta, processo);
        }
    
        /// <summary>
        /// Relatório com a quantidade de Diárias/Processos com status na situação em análise.
        /// </summary>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <param name="idGerencia"></param>
        /// <returns></returns>
        public static List<vw_Relatorio_Prestacao_Conta> BuscaRelatorioQtdDiariaProcesso(DateTime dt_inicial, DateTime dt_final, int idGerencia, int idTpStatus)
        {
            DAL = new RepositorioDeRelatorioPrestacaoConta();
            return DAL.BuscaRelatorioQtdDiariaProcesso(dt_inicial, dt_final, idGerencia, idTpStatus);
        }

        /// <summary>
        /// Relatório com a quantidade de Diárias/Processos com status na situação em análise.
        /// </summary>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <param name="idGerencia"></param>
        /// <returns></returns>
        public static List<vw_Relatorio_Prestacao_Conta> BuscaRelatorioPrestacaoContaEmAtraso(DateTime data, int ano, int idGerencia)
        {
            DAL = new RepositorioDeRelatorioPrestacaoConta();
            return DAL.BuscaRelatorioPrestacaoContaEmAtraso(data, ano, idGerencia);
        }
    }
}
