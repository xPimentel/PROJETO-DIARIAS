using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;

namespace ControleDiarias.Infra
{
    public class RepositorioDeRelatorioPrestacaoContaAprovacao
    { 
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeRelatorioPrestacaoContaAprovacao()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();

        }

        /// <summary>
        /// Busca de vw_Relatorio_Prestacao_Conta_Aprovacao por Id.
        /// </summary>
        /// <param name="id">Id do vw_Relatorio_Prestacao_Conta_Aprovacao</param>
        /// <returns>Um objeto do tipo vw_Relatorio_Prestacao_Conta_Aprovacao</returns>
        public vw_Relatorio_Prestacao_Conta_Aprovacao BuscaRelatorioPrestacaoContaAprovacao(int id)
        {
            var objeto = (from t in Contexto.vw_Relatorio_Prestacao_Conta_Aprovacao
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
        ///  <param name="cdStatus"></param>
        /// <returns></returns>
        public List<vw_Relatorio_Prestacao_Conta_Aprovacao> BuscaRelatorioPrestacaoContaAprovacao(DateTime dt_inicial, DateTime dt_final, string Processo, int idGerencia, int idServidor, int cdStatus)
        {
            using (var contexto_prest = new ControleDiarias_Entities()) // A variavel de contexto e criada no momento da execução para ter sempre os dados atualizados do banco.
            {
                IQueryable<vw_Relatorio_Prestacao_Conta_Aprovacao> objeto = contexto_prest.vw_Relatorio_Prestacao_Conta_Aprovacao;
                if (dt_inicial != DateTime.MinValue)
                    objeto = objeto.Where(p => p.DataViagem >= dt_inicial);
                if (dt_final != DateTime.MinValue)
                    objeto = objeto.Where(p => p.DataViagem <= dt_final);
                if (!string.IsNullOrEmpty(Processo))
                    objeto = objeto.Where(p => p.Processo == Processo);
                if (idGerencia > 0)
                    objeto = objeto.Where(p => p.IdGerencia == idGerencia);
                if (idServidor > 0)
                    objeto = objeto.Where(p => p.IdServidor == idServidor);
                if (cdStatus > 0)
                    objeto = objeto.Where(p => p.CdStatus == cdStatus);

                return objeto.OrderBy(p => p.DataViagem).ToList();
            }

        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos objetos
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<vw_Relatorio_Prestacao_Conta_Aprovacao> BuscaRelatorioPrestacaoContaAprovacao()
        {
            return this.Contexto.vw_Relatorio_Prestacao_Conta_Aprovacao.ToList();
        }
    }
}
