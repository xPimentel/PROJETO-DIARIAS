using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;
using System.Data.Objects;

namespace ControleDiarias.Infra
{
    public class RepositorioDeRelatorioPagamento
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeRelatorioPagamento()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// <summary>
        /// Busca de vw_Relatorio_Pagamento por Id.
        /// </summary>
        /// <param name="id">Id do vw_Relatorio_Pagamento</param>
        /// <returns>Um objeto do tipo vw_Relatorio_Pagamento</returns>
        public vw_Relatorio_Pagamento BuscaRelatorioPagamento(int id)
        {
            var objeto = (from t in Contexto.vw_Relatorio_Pagamento
                          where t.IdPagamento == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca geral dos Pagamentos
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<vw_Relatorio_Pagamento> BuscaRelatorioPagamento()
        {
            return this.Contexto.vw_Relatorio_Pagamento.ToList();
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
            var objeto = (from p in Contexto.Pagamento
                          join sd in Contexto.SolicitacaoDiaria on p.IdSolicitacao equals sd.IdSolicitacao into p_sd
                          from sd in p_sd.DefaultIfEmpty()
                          join u in Contexto.Usuario on sd.IdUsuario equals u.IdUsuario into sd_u
                          from u in sd_u.DefaultIfEmpty()
                          join pa in Contexto.ArquivoPagamento on p.IdArquivo equals pa.IdArquivo into p_pa
                          from pa in p_pa.DefaultIfEmpty()
                          //incluso duas linhas abaixo
                          join ser in Contexto.ServidorDiaria on p.IdSolicitacao equals ser.IdSolicitacaoDiaria into p_ser
                          from ser in p_ser.DefaultIfEmpty()
                              //join di in Contexto.Diaria on p.Processo equals di.Processo into di_sd
                          join di in Contexto.Diaria on ser.IdDiaria equals di.IdDiaria into di_sd
                          from di in di_sd.DefaultIfEmpty()
                          join g in Contexto.Gerencia on di.IdGerencia equals g.IdGerencia into g_di
                          from g in g_di.DefaultIfEmpty()

                          //where p.IdSolicitacao != 0
                          select new RelatorioPagamento
                          {
                              IdPagamento = p.IdPagamento,
                              IdArquivo = p.IdArquivo,
                              IdSolicitacao = p.IdSolicitacao,
                              NomeSolicitante = u.Nome,
                              DepartSolicitante = g.Nome,
                              IdTipoDiaria = sd.IdTipoDiaria,
                              Processo = p.Processo,
                              IdServidor = sd.IdServidor,
                              CPF = p.CPF,
                              Favorecido = p.Favorecido,
                              CPFFavorecido = p.CPF + " - " + p.Favorecido,
                              BancoServidor = sd.Banco,
                              Destino = sd.Destino,
                              Motivo = sd.Motivo,
                              OBSNota = p.OBSNota,
                              DataViagem = sd.DataViagem,
                              DataChegada = sd.DataChegada,
                              HoraViagem = sd.HoraViagem,
                              HoraChegada = sd.HoraChegada,
                              Classificacao = p.Classificacao,
                              NumeroEmpenho = p.NumeroEmpenho,
                              NumeroLiquidacao = p.NumeroLiquidacao,
                              NumeroOB = p.NumeroOB,
                              DataEmissao = p.DataEmissao,
                              Valor = p.Valor,
                              AnoPeriodoDados = pa.AnoPeriodoDados,
                              MesPeriodoDados = pa.MesPeriodoDados,
                          });

            if (idServidor > 0)
                objeto = objeto.Where(p => p.IdServidor == idServidor);

            if (idTpDiaria > 0)
                objeto = objeto.Where(p => p.IdTipoDiaria == idTpDiaria);

            if (!string.IsNullOrEmpty(depart))
                objeto = objeto.Where(p => p.DepartSolicitante.ToUpper().Contains(depart.ToUpper()));

            if (dtini != DateTime.MinValue && dtfim != DateTime.MinValue)
            {
                objeto = objeto.Where(p => p.AnoPeriodoDados >= dtini.Year && p.AnoPeriodoDados <= dtfim.Year);
                objeto = objeto.Where(p => p.MesPeriodoDados >= dtini.Month && p.MesPeriodoDados <= dtfim.Month);
            }

            //if (dtfim != DateTime.MinValue)
            //    objeto = objeto.Where(p => p.MesPeriodoDados >= dtini.Month && p.MesPeriodoDados <= dtfim.Month);

            //if (dtini != DateTime.MinValue)
            //    objeto = objeto.Where(p => p.DataEmissao >= dtini);

            //if (dtfim != DateTime.MinValue)
            //    objeto = objeto.Where(p => p.DataEmissao <= dtfim);

            string strQuery = (objeto as ObjectQuery).ToTraceString();

            return objeto.ToList();
        }

        /// <summary>
        /// Relatório de Pagamento de Diárias.
        /// </summary>
        /// <param name="idServidor"></param>
        /// <param name="processo"></param>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <returns></returns>
        public List<vw_Relatorio_Pagamento> BuscaRelatorioPagamento(int idServidor, string processo, string depart, int idTpDiaria, DateTime viagem, DateTime retorno, Boolean valor)
        {
            IQueryable<vw_Relatorio_Pagamento> objeto = Contexto.vw_Relatorio_Pagamento;

            if (idServidor > 0)
                objeto = objeto.Where(p => p.IdServidor == idServidor);

            if (!string.IsNullOrEmpty(processo))
                objeto = objeto.Where(p => p.Processo == processo);

            //if (viagem != DateTime.MinValue)
            //    objeto = objeto.Where(p => p.DataViagem >= viagem);

            //if (retorno != DateTime.MinValue)
            //    objeto = objeto.Where(p => p.DataViagem <= retorno);


            if (viagem != DateTime.MinValue && retorno != DateTime.MinValue)
            {
                objeto = objeto.Where(p => p.AnoPeriodoDados >= viagem.Year && p.AnoPeriodoDados <= retorno.Year);
                objeto = objeto.Where(p => p.MesPeriodoDados >= viagem.Month && p.MesPeriodoDados <= retorno.Month);
            }


            if (!string.IsNullOrEmpty(depart))
                objeto = objeto.Where(p => p.DepartSolicitante.ToUpper().Contains(depart.ToUpper()));

            if (idTpDiaria > 0)
                objeto = objeto.Where(p => p.IdTipoDiaria == idTpDiaria);

            if (valor) // Apenas Valores de diárias negativas
                objeto = objeto.Where(p => p.Valor < 0);

            //objeto = objeto.Where(p => p.IdSolicitacao != 0); // Apenas diárias de solicitações online

            objeto = objeto.Where(p => p.Valor != 0); // Excluir do relatório as diárias canceladas (valor = 0)

            return objeto.OrderBy(p => p.DataViagem).ToList();
        }
    }
}
