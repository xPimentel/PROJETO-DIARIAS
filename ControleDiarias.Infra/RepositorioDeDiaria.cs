using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;
using System.Data;
using System.Data.SqlClient;

namespace ControleDiarias.Infra
{
    public class RepositorioDeDiaria
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeDiaria()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(ServidorDiaria novoRegistro)
        {
            this.Contexto.ServidorDiaria.AddObject(novoRegistro);
        }

        public void Atualizar2(ServidorDiaria atualizaRegistro)
        {
            using (var contexto = new ControleDiarias_Entities())
            {
                StringBuilder sql = new StringBuilder();
                sql.Append("Update ServidorDiaria ");
                sql.Append("Set IdServidor = @IdServidor, ");
                sql.Append("IdTipoBaixa = @IdTipoBaixa, ");
                sql.Append("IdTipoPrestouConta = @IdTipoPrestouConta, ");
                sql.Append("DataPrestacao = @DataPrestacao, ");
                sql.Append("DataAprovacao = @DataAprovacao, ");
                sql.Append("DataEntrada = @DataEntrada, ");
                sql.Append("DataSaida = @DataSaida, ");
                sql.Append("Observacao = @Observacao, ");
                sql.Append("Status = @Status, ");
                sql.Append("DataViagem = @DataViagem, ");
                sql.Append("DataRetorno = @DataRetorno, ");
                sql.Append("DataAtualizacao = @DataAtualizacao, ");
                sql.Append("DataReprovacao = @DataReprovacao ");
                sql.Append("Where IdServidorDiaria = @IdServidorDiaria ");

                var @params = new[]{  
                    new SqlParameter("IdServidorDiaria", atualizaRegistro.IdServidorDiaria),
                    new SqlParameter("IdServidor", atualizaRegistro.IdServidor),
                    new SqlParameter("IdTipoBaixa", atualizaRegistro.IdTipoBaixa),
                    new SqlParameter("IdTipoPrestouConta", atualizaRegistro.IdTipoPrestouConta),
                    new SqlParameter("DataPrestacao",atualizaRegistro.DataPrestacao),
                    new SqlParameter("DataAprovacao",atualizaRegistro.DataAprovacao),
                    new SqlParameter("DataEntrada", DateTime.Now),// atualizaRegistro.DataEntrada),
                    new SqlParameter("DataSaida", DateTime.Now),//atualizaRegistro.DataSaida),
                    new SqlParameter("Observacao", atualizaRegistro.Observacao),
                    new SqlParameter("Status", atualizaRegistro.Status),
                    new SqlParameter("DataViagem", DateTime.Now),//atualizaRegistro.DataViagem),
                    new SqlParameter("DataRetorno", DateTime.Now),//atualizaRegistro.DataRetorno)
                    new SqlParameter("DataAtualizacao", DateTime.Now),//atualizaRegistro.DataAtualizacao)
                    new SqlParameter("DataReprovacao", DateTime.Now)//atualizaRegistro.DataReprovacao)
                };

                // Executar
                contexto.ExecuteStoreQuery<ServidorDiaria>(sql.ToString(), @params);
            }
        }

        //public int Atualizar(ServidorDiaria atualizaRegistr, DbTransaction transaction, Database db)
        //{
        //    int ans = -1;

        //    StringBuilder sql = new StringBuilder();
        //    sql.Append("Update ServidorDiaria ");
        //    sql.Append("Set IdServidor = @IdServidor, ");
        //    sql.Append("IdTipoBaixa = @IdTipoBaixa, ");
        //    sql.Append("IdTipoPrestouConta = @IdTipoPrestouConta, ");
        //    sql.Append("DataPrestacao = @DataPrestacao, ");
        //    sql.Append("DataAprovacao = @DataAprovacao, ");
        //    sql.Append("DataEntrada = @DataEntrada, ");
        //    sql.Append("DataSaida = @DataSaida, ");
        //    sql.Append("Observacao = @Observacao, ");
        //    sql.Append("Status = @Status, ");
        //    sql.Append("DataViagem = @DataViagem, ");
        //    sql.Append("DataRetorno = @DataRetorno, ");
        //    sql.Append("DataAtualizacao = @DataAtualizacao, ");
        //    sql.Append("DataReprovacao = @DataReprovacao ");
        //    sql.Append("Where IdServidorDiaria = @id ");

        //    DbCommand dbCommand = db.GetSqlStringCommand(sql.ToString());

        //    db.AddInParameter(dbCommand, "@id", DbType.Int32, atualizaRegistr.IdServidorDiaria);
        //    db.AddInParameter(dbCommand, "@IdServidor", DbType.Int32, atualizaRegistr.IdServidor);
        //    db.AddInParameter(dbCommand, "@IdTipoBaixa", DbType.Int32, atualizaRegistr.IdTipoBaixa);
        //    db.AddInParameter(dbCommand, "@IdTipoPrestouConta", DbType.Int32, atualizaRegistr.IdTipoPrestouConta);
        //    db.AddInParameter(dbCommand, "@DataPrestacao", DbType.DateTime, atualizaRegistr.DataPrestacao);
        //    db.AddInParameter(dbCommand, "@DataAprovacao", DbType.DateTime, atualizaRegistr.DataAprovacao);
        //    db.AddInParameter(dbCommand, "@DataEntrada", DbType.DateTime, atualizaRegistr.DataEntrada);
        //    db.AddInParameter(dbCommand, "@DataSaida", DbType.DateTime, atualizaRegistr.DataSaida);
        //    db.AddInParameter(dbCommand, "@Observacao", DbType.AnsiString, atualizaRegistr.Observacao);
        //    db.AddInParameter(dbCommand, "@Status", DbType.Int32, atualizaRegistr.Status);
        //    db.AddInParameter(dbCommand, "@DataViagem", DbType.DateTime, atualizaRegistr.DataViagem);
        //    db.AddInParameter(dbCommand, "@DataRetorno", DbType.DateTime, atualizaRegistr.DataRetorno);
        //    db.AddInParameter(dbCommand, "@DataAtualizacao", DbType.DateTime, atualizaRegistr.DataAtualizacao);
        //    db.AddInParameter(dbCommand, "@DataReprovacao", DbType.DateTime, atualizaRegistr.DataReprovacao);

        //    // Executar
        //    if (db.ExecuteNonQuery(dbCommand, transaction) > 0)
        //        ans = 10; //Ok Sucesso

        //    return ans;
        //}

        public void Atualizar(ServidorDiaria atualizaRegistro)
        {
            try
            {
                this.Contexto.ServidorDiaria.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
                //Response.Write("<script>alert(\"" + erro.Message + "\")</script>");
            }
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        public void Excluir(ServidorDiaria apagarRegistro)
        {
            this.Contexto.ServidorDiaria.DeleteObject(apagarRegistro);
        }

        /// <summary>
        /// Busca de ServidorDiaria para ser utilizada nas DropDownLists
        /// </summary>
        /// <param name="nome">Nome do ServidorDiaria</param>
        /// <returns>Um objeto do tipo ServidorDiaria</returns>
        public List<ServidorDiaria> BuscaPorDiaria(int idDiaria)
        {
            var objeto = (from s in Contexto.ServidorDiaria
                          where s.IdDiaria == idDiaria
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca geral
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<ServidorDiaria> BuscaServidorDiaria()
        {
            var objeto = (from s in Contexto.ServidorDiaria
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de ServidorDiariaes por Id.
        /// </summary>
        /// <param name="id">Id do ServidorDiaria</param>
        /// <returns>Um objeto do tipo ServidorDiaria</returns>
        public ServidorDiaria BuscaServidorDiaria(int id)
        {
            var objeto = (from t in Contexto.ServidorDiaria
                          where t.IdServidorDiaria == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos servidores relacionados a alguma diária que esteja em aberto
        /// </summary>
        /// <param name="idServidor">Id do Servidor</param>
        /// <returns>Uma lista de objetos</returns>
        public List<ServidorDiaria> BuscaPorServidorEmAberto(int idServidor)
        {
            //IdTipoPrestouConta: Sim = 1 , Não = 2

            var objeto = (from s in Contexto.ServidorDiaria
                          where s.IdTipoPrestouConta == 2 && s.IdServidor == idServidor
                          select s).ToList();

            return objeto;
        }

        public List<ServidorDiaria> BuscaPorServidorEmAbertos(int idServidor)
        {
            //IdTipoPrestouConta: Sim = 1 , Não = 2
            //IdTipoBaixa: Sim = 1,  Não = 2

            var objeto = (from s in Contexto.ServidorDiaria
                          where s.IdTipoBaixa == 2 && s.IdTipoPrestouConta == 1 && s.IdServidor == idServidor
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de ServidorDiariaes por Id.
        /// </summary>
        /// <param name="id">Id do ServidorDiaria</param>
        /// <returns>Um objeto do tipo ServidorDiaria</returns>
        public ServidorDiaria BuscaServidorDiariaIdServIdDia(int idServidorDiaria, int idServidor)
        {
            var objeto = (from t in Contexto.ServidorDiaria
                          where (t.IdDiaria == idServidorDiaria) && (t.IdServidor == idServidor)
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos servidores relacionados a alguma diária que esteja em aberto e sem prestar conta a mais de 15 dias
        /// </summary>
        /// <param name="idServidor">Id do Servidor</param>
        /// <returns>Uma lista de objetos</returns>
        public List<ServidorDiaria> BuscaPorServidorEmAbertoMaisQ15Dias(int idServidor) //(Alterado para 15 Dias conforme RedMine #477)
        {
            //IdTipoPrestouConta: Sim = 1 , Não = 2
            //Status: EmAnalise = 1, Aprovada = 2, ComPendencia = 3, Reprovada = 4, Cancelada = 5

            // Este metodo verificar se não houve prestação de conta (2) e se passou 15 dias, após a data de retorno da viagem OU Status da diária Reprovado
            DateTime dt = DateTime.Today.Date.AddDays(-15).Date; //(Alterado de 30 para 15 Dias conforme RedMine #477)

            var objeto = (from s in Contexto.ServidorDiaria
                          where (s.IdServidor == idServidor) && 
                                (((s.IdTipoPrestouConta == 2) && (s.DataRetorno != null && s.DataRetorno < dt)) || //(s.DataCriacao != null && s.DataCriacao < dt) Há caso do processo ser criado há mais de 15 antes da data de retorno.
                                (s.Status == 4)) // Status da diária Reprovado
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos servidores relacionados a alguma diária no mesmo período (entre a data da viagem e data de retorno)
        /// </summary>
        /// <param name="idServidor">Id do Servidor</param>
        /// <param name="DataViagemNova">Nova Data de Viagem</param>
        /// <param name="DataRetornoNova">Nova Data de Retorno</param>
        /// <returns>Um objeto do tipo ServidorDiaria</returns>
        public ServidorDiaria BuscaServidorConflitoDT(int idServidor, int idServidorDiaria, DateTime DataViagemNova, DateTime DataRetornoNova)
        {
            var objeto = (from t in Contexto.ServidorDiaria
                          where ((t.IdServidorDiaria != idServidorDiaria) && (t.IdServidor == idServidor) && (t.DataViagem != null && t.DataRetorno != null) &&
                                 ((t.IdTipoPrestouConta != 4) && (t.IdTipoPrestouConta != 6)) && // Permitir solicitar diária em uma data em que ja houve uma solicitação, mas a mesma foi cancelada ou Sim, com devolução. RedMine #317
                                 ((t.DataViagem >= DataViagemNova.Date && t.DataViagem <= DataRetornoNova.Date) ||
                                 (t.DataViagem <= DataViagemNova.Date && t.DataRetorno >= DataRetornoNova.Date) ||
                                 (t.DataRetorno >= DataViagemNova.Date && t.DataRetorno <= DataRetornoNova.Date)))
                          select t).FirstOrDefault();

            return objeto;
        }

        public ServidorDiaria bsd(int idServidorDiaria, int idServidor, DateTime DataViagem)
        {
            var objeto = (from t in Contexto.ServidorDiaria
                          where (t.IdDiaria == idServidorDiaria) && (t.IdServidor == idServidor) && (t.DataViagem == DataViagem)
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos servidores que não tenham prestado contas.
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<ServidorDiaria> BuscaPorBaixa(int idTipoBaixa, int idServidor)
        {
            var objeto = (from s in Contexto.ServidorDiaria
                          where s.IdTipoBaixa == idTipoBaixa && s.IdServidor == idServidor && s.IdTipoPrestouConta != 4 && s.IdTipoPrestouConta != 16 //Cancelado
                          //&& s.IdTipoPrestouConta != 2 //não -- Solicitação da Mirella em 28/01/2013
                          select s).ToList();
            return objeto;
        }

        /// <summary>
        /// Busca se o Tipo de Baixa tem registro em uma Diária
        /// </summary>
        /// <param name="idTipo">Id do Tipo de Baixa</param>
        /// <returns>Um objeto</returns>
        public ServidorDiaria BuscaBaixa(int idTipoBaixa)
        {
            var objeto = (from s in Contexto.ServidorDiaria
                          where s.IdTipoBaixa == idTipoBaixa
                          select s).FirstOrDefault();
            return objeto;
        }

        /// <summary>
        /// Busca se o Tipo de Prestação de Contas tem registro em uma Diária
        /// </summary>
        /// <param name="idTipo">Id do Tipo de Prestação de Contas</param>
        /// <returns>Um objeto</returns>
        public ServidorDiaria BuscaPrestacaoConta(int idTipo)
        {
            var objeto = (from s in Contexto.ServidorDiaria
                          where s.IdTipoPrestouConta == idTipo
                          select s).FirstOrDefault();

            return objeto;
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
            var objeto = // Verifica qnt de diárias na tabela ServidorDiaria
                (from s in Contexto.ServidorDiaria
                 where s.IdServidorDiaria != idServidorDiaria && s.IdServidor == idServidor && s.DataViagem.Value.Month == mes && s.DataViagem.Value.Year == ano
                 && (s.IdTipoPrestouConta != 4) // Permitir solicitar diária em uma data em que ja houve uma solicitação, mas a mesma foi cancelada //&& s.IdSolicitacaoDiaria == null
                 select (int?)s.DataRetorno.Value.Day - s.DataViagem.Value.Day + 1).Sum() ?? 0;

            objeto = objeto + // Verifica qnt de diárias na tabela de Solicitações, que não tem processo vinculados
                (from s in Contexto.SolicitacaoDiaria
                 where s.IdSolicitacao != idsolicitacao && s.IdServidor == idServidor && s.DataViagem.Month == mes && s.DataViagem.Year == ano && s.IdDiaria == null
                 select (int?)s.DataChegada.Day - s.DataViagem.Day + 1).Sum() ?? 0;

            return objeto;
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
            var objeto = // Verifica qnt de diárias na tabela de Diárias
                (from s in Contexto.ServidorDiaria
                 where s.IdSolicitacaoDiaria == null && s.IdServidor == idServidor && ((s.DataRetorno >= DataViagem.Date && s.DataViagem <= DataViagem.Date))
                 select s).Count();

            if (objeto == 0) // Verifica qnt de diárias na tabela de Solicitações
                objeto = (from s in Contexto.SolicitacaoDiaria
                          where s.IdSolicitacao != idSolicitcao && s.IdServidor == idServidor && ((s.DataChegada >= DataViagem.Date && s.DataViagem <= DataViagem.Date))
                          select s).Count();

            if (objeto != 0)
                return false;
            else
                return true;
        }

        /// <summary>
        /// Busca se o Servidor já tem Diárias e Solicitãções na Data de DataChegada
        /// </summary>
        /// <param name="DataChegada">Data de Chegada</param>
        /// <param name="idTipo">Id do Servidor</param>
        /// <param name="idSolicitcao">Id da Solicitcao</param>
        /// <returns>True ou false</returns>
        public bool BuscaDiariaPorDataChegada(int idServidor, DateTime DataChegada, int idSolicitcao)
        {
            var objeto = // Verifica qnt de diárias na tabela de Diárias
                (from s in Contexto.ServidorDiaria
                 where s.IdSolicitacaoDiaria == null && s.IdServidor == idServidor && ((s.DataRetorno >= DataChegada.Date && s.DataViagem <= DataChegada.Date))
                 select s).Count();

            if (objeto == 0) // Verifica qnt de diárias na tabela de Solicitações
                objeto = (from s in Contexto.SolicitacaoDiaria
                          where s.IdSolicitacao != idSolicitcao && s.IdServidor == idServidor && ((s.DataChegada >= DataChegada.Date && s.DataViagem <= DataChegada.Date))
                          select s).Count();

            if (objeto != 0)
                return false;
            else
                return true;
        }
    }
}
