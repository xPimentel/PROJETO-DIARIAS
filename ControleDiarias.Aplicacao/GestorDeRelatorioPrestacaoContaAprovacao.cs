using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeRelatorioPrestacaoContaAprovacao
    {
        private static RepositorioDeRelatorioPrestacaoContaAprovacao DAL { get; set; }

        public GestorDeRelatorioPrestacaoContaAprovacao()
        {
            DAL = new RepositorioDeRelatorioPrestacaoContaAprovacao();
        }

        /// <summary>
        /// Busca de vw_Relatorio_Prestacao_Conta_Aprovacao para ser utilizada nas DropDownLists
        /// </summary>
        /// <param name="descricao">nome ou descrição vw_Relatorio_Diaria</param>
        /// <returns>Um objeto do tipo vw_Relatorio_Prestacao_Conta_Aprovacao</returns>
        public static vw_Relatorio_Prestacao_Conta_Aprovacao BuscaRelatorioPrestacaoContaAprovacao(int id)
        {
            // Seleciona as escolas que o professor estah alocado no periodo:
            DAL = new RepositorioDeRelatorioPrestacaoContaAprovacao();
            return DAL.BuscaRelatorioPrestacaoContaAprovacao(id);
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos objetos tbl_Escolas
        /// </summary>
        /// <returns>Uma lista de objetos do tipo vw_Relatorio_Prestacao_Conta_Aprovacao</returns>
        public static List<vw_Relatorio_Prestacao_Conta_Aprovacao> BuscaRelatorioPrestacaoContaAprovacao()
        {
            if (DAL == null) DAL = new RepositorioDeRelatorioPrestacaoContaAprovacao();
            return DAL.BuscaRelatorioPrestacaoContaAprovacao();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <param name="idGerencia"></param>
        /// <param name="idServidor"></param>
        /// <returns></returns>
        public static List<vw_Relatorio_Prestacao_Conta_Aprovacao> BuscaRelatorioPrestacaoContaAprovacao(DateTime dt_inicial, DateTime dt_final, string Processo, int idGerencia, int idServidor, int cdStatus)
        {
            if (DAL == null) DAL = new RepositorioDeRelatorioPrestacaoContaAprovacao();
            return DAL.BuscaRelatorioPrestacaoContaAprovacao(dt_inicial, dt_final, Processo, idGerencia, idServidor, cdStatus);
        }
    }
}
