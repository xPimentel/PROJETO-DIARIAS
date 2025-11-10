using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;

namespace ControleDiarias.Infra
{
    public class RepositorioDeRelatorioPrestacaoConta
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeRelatorioPrestacaoConta()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();

        }

        /// <summary>
        /// Busca dos Processos de Diárias por Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Um objeto do tipo vw_Relatorio_Prestacao_Conta</returns>
        public vw_Relatorio_Prestacao_Conta BuscaRelatorioPrestacaoConta(int id)
        {
            var objeto = (from t in Contexto.vw_Relatorio_Prestacao_Conta
                          where t.IdDiaria == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca geral dos Processos de Diárias
        /// </summary>
        /// <returns>Uma lista de objetos do tipo vw_Relatorio_Diaria</returns>
        public List<vw_Relatorio_Prestacao_Conta> BuscaRelatorioPrestacaoConta()
        {
            return this.Contexto.vw_Relatorio_Prestacao_Conta.ToList();
        }

        /// <summary>
        /// Busca dos Processos de Diárias por filtros
        /// </summary>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <param name="idGerencia"></param>
        /// <param name="idServidor"></param>
        /// <returns></returns>
        public List<vw_Relatorio_Prestacao_Conta> BuscaRelatorioPrestacaoConta(DateTime dt_inicial, DateTime dt_final, int idGerencia, int idServidor, int idTipoPrestouConta, string processo)
        {
            using (var contexto_prest = new ControleDiarias_Entities()) // A variavel de contexto e criada no momento da execução para ter sempre os dados atualizados do banco.
            {

                IQueryable<vw_Relatorio_Prestacao_Conta> objeto = contexto_prest.vw_Relatorio_Prestacao_Conta;
                if (dt_inicial != DateTime.MinValue)
                    objeto = objeto.Where(p => p.DataViagem >= dt_inicial);
                if (dt_final != DateTime.MinValue)
                    objeto = objeto.Where(p => p.DataViagem <= dt_final);
                if (!string.IsNullOrEmpty(processo))
                    objeto = objeto.Where(p => p.Processo == processo);
                if (idGerencia > 0)
                    objeto = objeto.Where(p => p.IdGerencia == idGerencia);
                if (idServidor > 0)
                    objeto = objeto.Where(p => p.IdServidor == idServidor);
                if (idTipoPrestouConta > 0)
                    objeto = objeto.Where(p => p.IdTipoPrestouConta == idTipoPrestouConta);

                return objeto.OrderBy(p => p.DataViagem).ToList();
            }
        }

        /// <summary>
        /// Relatório com a quantidade de Diárias/Processos com status na situação em análise.
        /// </summary>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <param name="idGerencia"></param>
        /// <returns></returns>
        public List<vw_Relatorio_Prestacao_Conta> BuscaRelatorioQtdDiariaProcesso(DateTime dt_inicial, DateTime dt_final, int idGerencia, int idTpStatus)
        {
            using (var contexto_prest = new ControleDiarias_Entities()) // A variavel de contexto e criada no momento da execução para ter sempre os dados atualizados do banco.
            {
                IQueryable<vw_Relatorio_Prestacao_Conta> objeto = contexto_prest.vw_Relatorio_Prestacao_Conta;

                if (dt_inicial != DateTime.MinValue)
                    objeto = objeto.Where(p => p.DataViagem >= dt_inicial);
                if (dt_final != DateTime.MinValue)
                    objeto = objeto.Where(p => p.DataViagem <= dt_final);
                if (idGerencia > 0)
                    objeto = objeto.Where(p => p.IdGerencia == idGerencia);
                if (idTpStatus > 0)
                    objeto = objeto.Where(p => p.Status == idTpStatus);

                return objeto.OrderBy(p => p.NomeGerencia).ToList();
            }
        }

        /// <summary>
        /// Relatório com os Servidores que não prestaram conta nos ultimos X dias no Ano Atual
        /// </summary>
        /// <param name="data"></param>
        /// <param name="ano"></param>
        /// <param name="idGerencia"></param>
        /// <returns></returns>
        public List<vw_Relatorio_Prestacao_Conta> BuscaRelatorioPrestacaoContaEmAtraso(DateTime data, int ano, int idGerencia)
        {
            using (var contexto_prest = new ControleDiarias_Entities()) // A variavel de contexto e criada no momento da execução para ter sempre os dados atualizados do banco.
            {
                IQueryable<vw_Relatorio_Prestacao_Conta> objeto = contexto_prest.vw_Relatorio_Prestacao_Conta;

                if (idGerencia > 0)
                    objeto = objeto.Where(p => p.IdGerencia == idGerencia);

                objeto = objeto.Where(p => p.DataViagem.Year == ano);

                objeto = objeto.Where(p => p.DataViagem < data);

                objeto = objeto.Where(p => new[] {2,3,5}.Contains(p.IdTipoPrestouConta)); // Sim, Restrição, Corregedoria

                return objeto.OrderBy(p => p.NomeGerencia).ToList();
            }
        }
    }
}
