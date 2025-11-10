using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;

namespace ControleDiarias.Infra
{
    public class RepositorioDeRelatorioDiaria
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeRelatorioDiaria()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();

        }

        /// <summary>
        /// Busca de vw_Relatorio_Diaria por Id.
        /// </summary>
        /// <param name="id">Id do vw_Relatorio_Diaria</param>
        /// <returns>Um objeto do tipo vw_Relatorio_Diaria</returns>
        public vw_Relatorio_Diaria BuscaRelatorioDiaria(int id)
        {
            var objeto = (from t in Contexto.vw_Relatorio_Diaria
                          where t.IdDiaria == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <param name="idGerencia"></param>
        /// <param name="idServidor"></param>
        /// <returns></returns>
        public List<vw_Relatorio_Diaria> BuscaRelatorioDiaria(DateTime viagem, DateTime retorno, int idGerencia, int idServidor, int idTipoDiaria, string processo)
        {
            IQueryable<vw_Relatorio_Diaria> objeto = Contexto.vw_Relatorio_Diaria;
            if (viagem != DateTime.MinValue)
                objeto = objeto.Where(p => p.DataViagem >= viagem);
            if (retorno != DateTime.MinValue)
                objeto = objeto.Where(p => p.DataViagem <= retorno);
            if (!string.IsNullOrEmpty(processo))
                objeto = objeto.Where(p => p.Processo == processo);
            if (idGerencia > 0)
                objeto = objeto.Where(p => p.IdGerencia == idGerencia);
            if (idServidor > 0)
                objeto = objeto.Where(p => p.IdServidor == idServidor);
            if (idTipoDiaria > 0)
                objeto = objeto.Where(p => p.IdTipoDiaria == idTipoDiaria);

            return objeto.OrderBy(p => p.DataViagem).ToList();
        }

        /// <summary>
        /// Busca geral das Diárias
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<vw_Relatorio_Diaria> BuscaRelatorioDiaria()
        {
            return this.Contexto.vw_Relatorio_Diaria.ToList();
        }
    }
}
