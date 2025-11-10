using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeRelatorioDiaria
    {
        private static RepositorioDeRelatorioDiaria DAL { get; set; }

        public GestorDeRelatorioDiaria()
        {
            DAL = new RepositorioDeRelatorioDiaria();
        }

        /// <summary>
        /// Busca de vw_Relatorio_Diaria para ser utilizada nas DropDownLists
        /// </summary>
        /// <param name="descricao">nome ou descrição vw_Relatorio_Diaria</param>
        /// <returns>Um objeto do tipo vw_Relatorio_Diaria</returns>
        public static vw_Relatorio_Diaria BuscaRelatorioDiaria(int id)
        {
            // Seleciona as escolas que o professor estah alocado no periodo:
            DAL = new RepositorioDeRelatorioDiaria();
            return DAL.BuscaRelatorioDiaria(id);
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos objetos tbl_Escolas
        /// </summary>
        /// <returns>Uma lista de objetos do tipo vw_Relatorio_Diaria</returns>
        public static List<vw_Relatorio_Diaria> BuscaRelatorioDiaria()
        {
            if (DAL == null) DAL = new RepositorioDeRelatorioDiaria();
            return DAL.BuscaRelatorioDiaria();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <param name="idGerencia"></param>
        /// <param name="idServidor"></param>
        /// <returns></returns>
        public static List<vw_Relatorio_Diaria> BuscaRelatorioDiaria(DateTime viagem, DateTime retorno, int idGerencia, int idServidor, int idTipoDiaria, string processo)
        {
            if (DAL == null) DAL = new RepositorioDeRelatorioDiaria();
            return DAL.BuscaRelatorioDiaria(viagem, retorno, idGerencia,idServidor, idTipoDiaria, processo);
        }
    }
}
