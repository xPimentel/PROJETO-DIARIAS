using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;
using System.Transactions;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeSolicitacao
    {
        private RepositorioDeSolicitacao DAL { get; set; }

        public GestorDeSolicitacao()
        {
            DAL = new RepositorioDeSolicitacao();
        }

        public void Inserir(SolicitacaoDiaria novoRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeSolicitacao();
            using (var transacao = new TransactionScope())
            {
                DAL.Inserir(novoRegistro);
                try
                {
                    DAL.Commit();
                    transacao.Complete();
                }
                catch (Exception erro)
                {
                    throw erro;
                }
            }
        }

        public void Atualizar(SolicitacaoDiaria atualizaRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeSolicitacao();

            using (var transacao = new TransactionScope())
            {
                DAL.Atualizar(atualizaRegistro);
                try
                {
                    DAL.Commit();
                    transacao.Complete();
                }
                catch (Exception erro)
                {
                    throw erro;
                }
            }

        }

        public void Excluir(SolicitacaoDiaria apagarRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeSolicitacao();
            DAL.excluirRateiosRelacionados(apagarRegistro);
            DAL.excluirServidorDiaria(apagarRegistro);
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        public void ExcluirRateios(SolicitacaoDiaria apagarRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeSolicitacao();
            this.excluirRateiosRelacionados(apagarRegistro);
            DAL.Commit();
        }



        /// Busca da Ultimo Id da Solicitação
        /// <returns>O maior ID da Solicitacao Diaria</returns>
        public int BuscaMaxIdSolicitacao()
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaMaxIdSolicitacao();
        }

        /// Busca de Solicitação por sertor(departamento do usuário)
        /// <param name="setor">Setor do Usuário</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<SolicitacaoDiaria> BuscaSolicitacaoSetor(string setor)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaSolicitacaoSetor(setor);
        }

        /// Busca das Solicitações por Id
        /// <param name="idSolicitacao">Id da Solicitação</param>
        /// <returns>Um objeto do Solicitacao Diaria</returns>
        public SolicitacaoDiaria BuscaSolicitacaoId(int idSolicitacao)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaSolicitacaoId(idSolicitacao);
        }

        /// Busca da Solicitação Desvinculada por Id 
        /// <param name="idSolicitacao">Id da Solicitação</param>
        /// <returns>Um objeto do Solicitacao Diaria</returns>
        public SolicitacaoDiaria BuscaSolicitacaoDesvId(int idSolicitacao)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaSolicitacaoDesvId(idSolicitacao);
        }

        /// Busca das Solicitações por Id
        /// <param name="idSolicitacao">Id da Solicitação</param>
        /// <returns>Um objeto do Solicitacao Diaria</returns>
        public List<RelatorioDiaria> RelatorioSolicitacao(int idSolicitacao)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.RelatorioSolicitacao(idSolicitacao);
        }

        /// Busca de Solicitação por Departamento do usuário, Situação (pode esta em aberto ou não processo vinculado), Servidor e data de viagem
        /// <param name="setor">setor do usuário</param>
        /// <param name="opcao">opcao</param>
        /// <param name="opcao">servidor</param>
        /// <param name="opcao">data</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<SolicitacaoDiaria> BuscaSolicitacao(string setor, int opcao, int idservidor, DateTime viagem, DateTime retorno)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaSolicitacao(setor, opcao, idservidor, viagem, retorno);
        }

        /// Busca de Solicitação por Departamento do usuário e se a solicitação esta em aberto ou não (Processo vinculado)
        /// <param name="setor">setor do usuário</param>
        /// <param name="opcao">opcao</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        //public List<SolicitacaoDiaria> BuscaSolicitacaoEmAberto(string setor, int opcao)
        //{
        //    DAL = new RepositorioDeSolicitacao();
        //    return DAL.BuscaSolicitacaoEmAberto(setor, opcao);
        //}

        /// Busca de Solicitação por Servidor e departamento do usuário
        /// <param name="setor">setor do usuário</param>
        /// <param name="idservidor">id do servidor</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<SolicitacaoDiaria> BuscaSolicitacaoServidor(string setor, int servidor)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaSolicitacaoServidor(setor, servidor);
        }

        /// Busca de Solicitação por Servidor
        /// <param name="idservidor">id do servidor</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<SolicitacaoDiaria> BuscaSolicitacaoServidor(int servidor)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaSolicitacaoServidor(servidor);
        }

        /// Busca de Solicitação por data da viagem e departamento do usuário
        /// <param name="setor">Setor do Usuário</param>
        /// <param name="setor">data da saída</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<SolicitacaoDiaria> BuscaSolicitacaoDtSaida(string setor, DateTime dtSaida)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaSolicitacaoDtSaida(setor, dtSaida);
        }

        /// Busca de Solicitação por data da chegada e departamento do usuário
        /// <param name="setor">Setor do Usuário</param>
        /// <param name="setor">data da chegada</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<SolicitacaoDiaria> BuscaSolicitacaoDtChegada(string setor, DateTime dtChegada)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaSolicitacaoDtChegada(setor, dtChegada);
        }

        /// <summary>
        /// Busca dos servidores relacionados a alguma solicitação de diária no mesmo período (entre a data da viagem e data de retorno)
        /// </summary>
        /// <param name="idServidor">Id do Servidor</param>
        /// <param name="DataViagemNova">Nova Data de Viagem</param>
        /// <param name="DataChegadaNova">Nova Data de Retorno</param>
        /// <returns>Um objeto do tipo ServidorDiaria</returns>
        public List<SolicitacaoDiaria> BuscaServidorConflitoDtSolicitacao(int codigoServidor, int idServidorDiaria, DateTime DataViagem, DateTime DataChegada)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaServidorConflitoDT(codigoServidor, idServidorDiaria, DataViagem, DataChegada);
        }

        /// Busca de Solicitação por Processo
        /// <param name="processo">Processo</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<SolicitacaoDiaria> BuscaSolicitacaoProcesso(string processo)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaSolicitacaoProcesso(processo);
        }

        /// Busca de Servidores Distintos das Solicitações do Processo
        /// <param name="processo">Processo</param>
        /// <param name="processo">IdServidor</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<ListaSolicitacaoServidor> BuscaSolicitacaoServidoresDist(string processo, int IdServidor)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaSolicitacaoServidoresDist(processo, IdServidor);
        }

        /// Busca de Qtd e Valores de Diárias dos Servidores Distintos das Solicitações do Processo
        /// <param name="processo">Processo</param>
        /// <param name="processo">IdServidor</param>
        /// <returns>Um objeto</returns>
        public sp_CalculaTotalDiarias_Result BuscaSolicitacaoServidoresDistQtdValor(string processo, int IdServidor)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaSolicitacaoServidoresDistQtdValor(processo, IdServidor);
        }

        /// Lista com dias
        /// <returns>Uma lista de objetos ListaItem</returns>
        public List<sp_ListaDiasMes_Result> BuscaListaDias(int Mes, int Ano)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaListaDias(Mes, Ano);
        }

        /// Insere na tabela de Solicitações um registro que foi apagado indevidamente
        /// <returns>Id Solicitação</returns>
        public int RestaurarSolicitacao(LogTransacao registro)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.RestaurarSolicitacao(registro);
        }

        /// Lista de centros de custo
        /// <returns>Uma lista de objetos ListaItem</returns>
        public List<CentroCusto> BuscaCentroCustos(List<int> valuesCheckbox)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaCentroCustos(valuesCheckbox);
        }

        /// Lista de centros de custo filtrando por nome
        /// <returns>Uma lista de objetos ListaItem</returns>
        public List<CentroCusto> BuscaCentroCustosPorNome(List<int> valuesCheckbox, string nome)
        {
            DAL = new RepositorioDeSolicitacao();
            return DAL.BuscaCentroCustosPorNome(valuesCheckbox, nome);
        }

        /// Lista de centros de custo filtrando por nome
        /// <returns>Uma lista de objetos string</returns>
        public List<string> BuscaStringCentroCustosPorNome(List<int> valuesCheckbox, string nome)
        {
            DAL = new RepositorioDeSolicitacao();
            var lista = DAL.BuscaCentroCustosPorNome(valuesCheckbox, nome);

            var retorno = new List<string>();
            foreach (var l in lista)
            {
                retorno.Add(l.Nome);
            }
            return retorno;
        }

        /// <summary>
        /// insere rateios 
        /// </summary>
        /// <param name="novoRegistro"></param>
        public void InserirRateios(List<Rateio> rateios)
        {
            if (DAL == null)
                DAL = new RepositorioDeSolicitacao();
                DAL.InserirRateios(rateios);
                try
                {
                    DAL.Commit();
                }
                catch (Exception erro)
                {
                    throw erro;
                }
        }

        /// <summary>
        /// exclui rateios de uma solicitação
        /// </summary>
        /// <param name="novoRegistro"></param>
        public void excluirRateiosRelacionados(SolicitacaoDiaria solicitacao)
        {
            if (DAL == null)
                DAL = new RepositorioDeSolicitacao();
                DAL.excluirRateiosRelacionados(solicitacao);
                try
                {
                    DAL.Commit();
                }
                catch (Exception erro)
                {
                    throw erro;
                }
        }
    }
}
