using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;
using System.Transactions;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeDiaria
    {
        private RepositorioDeDiaria DAL { get; set; }

        public GestorDeDiaria()
        {
            DAL = new RepositorioDeDiaria();
        }

        public void Inserir(ServidorDiaria novoRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeDiaria();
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

        public void Atualizar(ServidorDiaria atualizaRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeDiaria();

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

            //Database db = DatabaseFactory.CreateDatabase("Database1ConnectionString");
            //int ans = -1;

            //using (DbConnection connection = db.CreateConnection())
            //{
            //    connection.Open();
            //    DbTransaction transaction = connection.BeginTransaction();

            //    try
            //    {
            //        if (DAL == null)
            //            DAL = new RepositorioDeDiaria();

            //        ans = DAL.Atualizar(atualizaRegistro, transaction, db);

            //        transaction.Commit();
            //    }
            //    catch (Exception) //erro
            //    {
            //        transaction.Rollback();
            //        throw new Exception("Erro ao atualizar servidor.");
            //    }
            //    finally
            //    {
            //        connection.Close();
            //    }
            //}
            //return ans;
        }

        public void Excluir(ServidorDiaria apagarRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeDiaria();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        public List<ServidorDiaria> BuscaPorDiaria(int idDiaria)
        {
            DAL = new RepositorioDeDiaria();
            return DAL.BuscaPorDiaria(idDiaria);
        }

        public List<ServidorDiaria> BuscaServidorDiaria()
        {
            DAL = new RepositorioDeDiaria();
            return DAL.BuscaServidorDiaria();
        }

        public ServidorDiaria BuscaServidorDiaria(int codigoServidorDiaria)
        {
            DAL = new RepositorioDeDiaria();
            return DAL.BuscaServidorDiaria(codigoServidorDiaria);
        }

        public List<ServidorDiaria> BuscaPorServidorEmAberto(int idServidor)
        {
            DAL = new RepositorioDeDiaria();
            return DAL.BuscaPorServidorEmAberto(idServidor);
        }

        public List<ServidorDiaria> BuscaPorServidorEmAbertos(int idServidor)
        {
            DAL = new RepositorioDeDiaria();
            return DAL.BuscaPorServidorEmAbertos(idServidor);
        }

        public ServidorDiaria BuscaServidorDiariaIdServIdDia(int codigoServidorDiaria, int codigoServidor)
        {
            DAL = new RepositorioDeDiaria();
            return DAL.BuscaServidorDiariaIdServIdDia(codigoServidorDiaria, codigoServidor);
        }

        public List<ServidorDiaria> BuscaPorServidorEmAbertoMaisQ15Dias(int idServidor) //(Alterado para 15 Dias conforme RedMine #477)
        {
            DAL = new RepositorioDeDiaria();
            return DAL.BuscaPorServidorEmAbertoMaisQ15Dias(idServidor);
        }

        public ServidorDiaria BuscaServidorConflitoDtDiaria(int codigoServidor, int idServidorDiaria, DateTime DataViagem, DateTime DataRetorno)
        {
            DAL = new RepositorioDeDiaria();
            return DAL.BuscaServidorConflitoDT(codigoServidor, idServidorDiaria, DataViagem, DataRetorno);
        }

        public ServidorDiaria bsd(int codigoServidorDiaria, int codigoServidor, DateTime DataViagem)
        {
            DAL = new RepositorioDeDiaria();
            return DAL.bsd(codigoServidorDiaria, codigoServidor, DataViagem);
        }

        public List<ServidorDiaria> BuscaPorBaixa(int idtipoBaixa, int idServidor)
        {
            DAL = new RepositorioDeDiaria();
            return DAL.BuscaPorBaixa(idtipoBaixa, idServidor);
        }

        /// <summary>
        /// Busca se o Tipo de Baixa tem registro em uma Diária
        /// </summary>
        /// <param name="idTipo">Id do Tipo de Baixa</param>
        /// <returns>Um objeto</returns>
        public ServidorDiaria BuscaBaixa(int idTipoBaixa)
        {
            DAL = new RepositorioDeDiaria();
            return DAL.BuscaBaixa(idTipoBaixa);
        }

        /// <summary>
        /// Busca se o Tipo de Prestação de Contas tem registro em uma Diária
        /// </summary>
        /// <param name="idTipo">Id do Tipo de Prestação de Contas</param>
        /// <returns>Um objeto</returns>
        public ServidorDiaria BuscaPrestacaoConta(int idTipo)
        {
            DAL = new RepositorioDeDiaria();
            return DAL.BuscaPrestacaoConta(idTipo);
        }

        /// <summary>
        /// Busca Quantidade de Diárias(dias) de um Servidor por Mês
        /// </summary>
        /// <param name="idTipo">Id do Servidor</param>
        /// <param name="idTipo">Mês</param>
        /// <param name="idTipo">Ano</param>
        /// <returns>Qtd de Diária</returns>
        public int BuscaQtdDiariaMesServidor(int idServidor, int mes, int ano, int idServidorDiaria, int idsolicitacao)
        {
            DAL = new RepositorioDeDiaria();
            return DAL.BuscaQtdDiariaMesServidor(idServidor, mes, ano, idServidorDiaria, idsolicitacao);
        }

        /// <summary>
        /// Busca se o Servidor já tem Diárias e Solicitãções na Data de DataViagem
        /// </summary>
        /// <param name="DataViagem">Data de Viagem</param>
        /// <param name="idTipo">Id do Servidor</param>
        /// <param name="idSolicitcao">Id da Solicitcao</param>
        /// <returns>True ou false</returns>
        public bool BuscaDiariaPorDataViagem(int idServidor, DateTime DataViagem, int idSolicitcao)
        {
            DAL = new RepositorioDeDiaria();
            return DAL.BuscaDiariaPorDataViagem(idServidor, DataViagem, idSolicitcao);
        }

        /// <summary>
        /// Busca se o Servidor já tem Diárias e Solicitãções na Data de DataChegada
        /// </summary>
        /// <param name="DataViagem">Data de Chegada</param>
        /// <param name="idTipo">Id do Servidor</param>
        /// <param name="idSolicitcao">Id da Solicitcao</param>
        /// <returns>True ou false</returns>
        public bool BuscaDiariaPorDataChegada(int idServidor, DateTime DataChegada, int idSolicitcao)
        {
            DAL = new RepositorioDeDiaria();
            return DAL.BuscaDiariaPorDataChegada(idServidor, DataChegada, idSolicitcao);
        }
    }
}
