using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;

namespace ControleDiarias.Infra
{
    public class RepositorioDeRelatorioCentroCusto
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeRelatorioCentroCusto()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();

        }

        /// <summary>
        /// Busca dos rateios de centros de custos por filtro
        /// </summary>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <param name="idCentroCusto"></param>
        /// <returns></returns>
        public List<RelatorioCentroCusto> BuscaRelatorioCentroCusto(DateTime viagem, DateTime retorno, int idCentroCusto, int ckEscolaViva)
        {
            var resultado = Contexto.Rateios.Join(
            Contexto.CentroCustos,
            r => r.CentroCusto_Id,
            cc => cc.Id,
            (r, cc) => new { r, cc })
            .Join(Contexto.SolicitacaoDiaria,
            rcc => rcc.r.SolicitacaoDiaria_IdSolicitacao,
            sd => sd.IdSolicitacao, (rcc, sd) => new { rcc, sd }
            )
            .Where(rel => rel.sd.DataViagem >= viagem)
            .Where(rel => rel.sd.DataViagem <= retorno)
            .Where(rel => rel.sd.Processo != null)
            .GroupBy(g => new { g.rcc.cc.Id, g.rcc.cc.idSRE, g.rcc.cc.SRE, g.rcc.cc.Nome, g.sd.DataViagem, g.rcc.cc.ckEscolaViva })
            .Select(rel => new RelatorioCentroCusto
            {
                IdCentroCusto = rel.Key.Id,
                SREId = rel.Key.idSRE,
                SRE = rel.Key.SRE,
                Nome = rel.Key.Nome,
                Valor = rel.Sum(g => g.rcc.r.Valor),
                ckEscolaViva = rel.Key.ckEscolaViva
            });
            if (idCentroCusto > -1)
                resultado = resultado.Where(rr => rr.IdCentroCusto == idCentroCusto);
            if (ckEscolaViva == 1)
                resultado = resultado.Where(ckev => ckev.ckEscolaViva == 1);
            return resultado.OrderBy(r5 => r5.Nome).OrderBy(r4 => r4.SRE).ToList();
        }

        /// <summary>
        /// Busca dos rateios de centros de custos detalhado por filtro
        /// </summary>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <param name="idCentroCusto"></param>
        /// <returns></returns>
        public List<vw_Relatorio_CentroCusto_Detalhado> BuscaRelatorioCentroCustoDetalhado(DateTime viagem, DateTime retorno, int idCentroCusto, int ckEscolaViva, int idServidor)
        {            
            IQueryable<vw_Relatorio_CentroCusto_Detalhado> resultado = Contexto.vw_Relatorio_CentroCusto_Detalhado
                .Where(res => res.Processo != null);
            if (idCentroCusto > -1)
                resultado = resultado.Where(idcc => idcc.Id == idCentroCusto);
            if (ckEscolaViva == 1)
                resultado = resultado.Where(ckev => ckev.ckEscolaViva == 1);
            if (idServidor > 0)
                resultado = resultado.Where(ids => ids.IdServidor == idServidor);
            return resultado
            .OrderBy(r2 => r2.DataViagem)
            .OrderBy(r1 => r1.Servidor)
            .ToList();
        }

        /// <summary>
        /// Busca um centro de custo dado um id
        /// </summary>
        /// <param name="idCentroCusto"></param>
        /// <returns></returns>
        public List<CentroCusto> BuscaCentroCustoPorId(int idCentroCusto)
        {
            return Contexto.CentroCustos.Where(cc => cc.Id == idCentroCusto).ToList();
        }
    }
}
