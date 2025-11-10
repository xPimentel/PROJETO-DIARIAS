using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;
using System.Data.Objects;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;

namespace ControleDiarias.Infra
{
    public class RepositorioDeSolicitacao
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeSolicitacao()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(SolicitacaoDiaria novoRegistro)
        {
            this.Contexto.SolicitacaoDiaria.AddObject(novoRegistro);
            Commit();
        }

        public void Atualizar(SolicitacaoDiaria atualizaRegistro)
        {
            try
            {
                this.Contexto.SolicitacaoDiaria.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(SolicitacaoDiaria apagarRegistro)
        {
            this.Contexto.SolicitacaoDiaria.DeleteObject(apagarRegistro);
        }

        public void excluirServidorDiaria(SolicitacaoDiaria apagarRegistro)
        {
            var rowsAffected = this.Contexto.ExecuteStoreCommand("DELETE FROM dbo.ServidorDiaria WHERE IdSolicitacaoDiaria = {0}", apagarRegistro.IdSolicitacao);
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// Busca da Ultimo Id da Solicitação
        /// <returns>O maior ID da Solicitacao Diaria</returns>
        public int BuscaMaxIdSolicitacao()
        {
            var objeto1 = (from t in Contexto.SolicitacaoDiaria
                           select t.IdSolicitacao).Max();

            var objeto2 = (from s in Contexto.LogTransacao
                           where s.Tabela.ToUpper().Contains("SOLICITACAODIARIA") && s.Transacao.ToUpper().Contains("EXCLUSÃO")
                           select s.IdSolicitacao).Max();

            if (objeto1 > objeto2)
                return objeto1;
            else
                return objeto2 ?? 0;
        }

        /// Busca de Solicitação por sertor(departamento do usuário)
        /// <param name="setor">Setor do Usuário</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<SolicitacaoDiaria> BuscaSolicitacaoSetor(string setor)
        {
            var objeto = (from s in Contexto.SolicitacaoDiaria
                          where (s.Usuario.Departamento.ToUpper().Contains(setor.ToUpper())) && s.IdDiaria == null
                          orderby s.DataViagem, s.Servidor.Nome
                          select s).ToList();

            return objeto;
        }

        /// Busca das Solicitações por Id
        /// <param name="idSolicitacao">Id da Solicitação</param>
        /// <returns>Um objeto do Solicitacao Diaria</returns>
        public SolicitacaoDiaria BuscaSolicitacaoId(int idSolicitacao)
        {
            var objeto = (from t in Contexto.SolicitacaoDiaria
                          where t.IdSolicitacao == idSolicitacao
                          select t).FirstOrDefault();

            return objeto;
        }

        /// Busca da Solicitação Desvinculada por Id
        /// <param name="idSolicitacao">Id da Solicitação</param>
        /// <returns>Um objeto do Solicitacao Diaria</returns>
        public SolicitacaoDiaria BuscaSolicitacaoDesvId(int idSolicitacao)
        {
            var objeto = (from t in Contexto.SolicitacaoDiaria
                          where t.IdSolicitacao == idSolicitacao && t.IdDiaria == null
                          select t).FirstOrDefault();

            return objeto;
        }

        /// Busca das Solicitações para Relatório por Id
        /// <param name="idSolicitacao">Id da Solicitação</param>
        /// <returns>Um objeto do Solicitacao Diaria</returns>
        public List<RelatorioDiaria> RelatorioSolicitacao(int idSolicitacao)
        {
            return (from sd in Contexto.SolicitacaoDiaria
                    join s in Contexto.Servidor on sd.IdServidor equals s.IdServidor
                    join u in Contexto.Usuario on sd.IdUsuario equals u.IdUsuario
                    where sd.IdSolicitacao == idSolicitacao
                    select new RelatorioDiaria
                    {
                        IdSolicitacao = sd.IdSolicitacao,
                        DepartamentoSolicitante = u.Departamento,
                        NomeSolicitante = u.Nome,
                        EmailSolicitante = u.Email,
                        NomeServidor = s.Nome,
                        MatriculaServidor = s.Matricula,
                        CargoServidor = s.Cargo,
                        CPFServidor = s.CPF,
                        EmailServidor = s.Email,
                        BancoServidor = "BANCO: " + s.Banco + "    AGÊNCIA: " + s.Agencia + "    CONTA: " + s.Conta,
                        Destino = sd.Destino,
                        DataViagem = sd.DataViagem,
                        DataChegada = sd.DataChegada,
                        HoraViagem = sd.HoraViagem,
                        HoraChegada = sd.HoraChegada,
                        Subsecretaria = sd.Subsecretaria.Nome,
                        Qtd = ((sd.CkAcrescimo == 1 && sd.IdTipoDiaria == 1) ? sd.Qtd + " +30%" :
                               (sd.CkAcrescimo == 1 && (sd.IdTipoDiaria == 2 || sd.IdTipoDiaria == 3)) ? sd.Qtd + " +20%" :
                                sd.CkAcrescimo == 2 ? sd.Qtd + " só 20%" :
                                sd.Qtd), // RedMine 310
                        //Qtd = sd.Qtd,
                        Valor = sd.Valor,
                        Motivo = sd.Motivo,
                        DataAtualizacao = sd.DataAtualizacao
                    }).ToList();
        }

        /// Busca de Solicitação por Departamento do usuário, Situação (pode esta em aberto ou não processo vinculado), Servidor e data de viagem
        /// <param name="setor">setor do usuário</param>
        /// <param name="opcao">opcao</param>
        /// <param name="opcao">servidor</param>
        /// <param name="opcao">data</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<SolicitacaoDiaria> BuscaSolicitacao(string setor, int opcao, int idservidor, DateTime viagem, DateTime retorno)
        {
            IQueryable<SolicitacaoDiaria> objeto = Contexto.SolicitacaoDiaria;
            if (!string.IsNullOrEmpty(setor))
            {
                if (opcao == 1) //Solicitações com situação em Aberto
                {
                    objeto = objeto.Where(s => s.Usuario.Departamento.ToUpper().Contains(setor.ToUpper()) && s.IdDiaria == null);
                }
                if (opcao == 2) //Solicitações com situação de Processo Vinculado
                {
                    objeto = objeto.Where(s => s.Usuario.Departamento.ToUpper().Contains(setor.ToUpper()) && s.IdDiaria != null);
                }
                else //Com Todas situação de Solicitações
                {
                    objeto = objeto.Where(s => s.Usuario.Departamento.ToUpper().Contains(setor.ToUpper()));
                }
            }
            else
            { // Se for administrador consulta todos setores
                if (opcao == 1) //Solicitações com situação em Aberto
                    objeto = objeto.Where(s => s.IdDiaria == null);

                if (opcao == 2) //Solicitações com situação de Processo Vinculado
                    objeto = objeto.Where(s => s.IdDiaria != null);
            }

            if (idservidor > 0)
                objeto = objeto.Where(s => s.IdServidor == idservidor);

            if (viagem != DateTime.MinValue)
                objeto = objeto.Where(s => s.DataViagem >= viagem);

            if (retorno != DateTime.MinValue)
                objeto = objeto.Where(s => s.DataViagem <= retorno);

            return objeto.OrderBy(p => p.DataViagem).ToList();
        }

        /// Busca de Solicitação por Departamento do usuário e se a solicitação esta em aberto ou não (Processo vinculado)
        /// <param name="setor">setor do usuário</param>
        /// <param name="opcao">opcao</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        //public List<SolicitacaoDiaria> BuscaSolicitacaoEmAberto(string setor, int opcao)
        //{
        //    IQueryable<SolicitacaoDiaria> objeto = Contexto.SolicitacaoDiaria;
        //    if (!string.IsNullOrEmpty(setor))
        //    {
        //        if (opcao == 2)//Solicitações em Aberto
        //        {
        //            objeto = objeto.Where(s => s.Usuario.Departamento.ToUpper().Contains(setor.ToUpper()) && s.IdDiaria == null);
        //        }
        //        else //Solicitações com Processo Vinculado
        //        {
        //            objeto = objeto.Where(s => s.Usuario.Departamento.ToUpper().Contains(setor.ToUpper()) && s.IdDiaria != null);
        //        }

        //        return objeto.OrderBy(p => p.DataViagem).ToList();
        //    }
        //    else
        //    { // Se for administrador consulta todos setores
        //        if (opcao == 1)//Solicitações em Aberto
        //        {
        //            objeto = objeto.Where(s => s.IdDiaria == null);
        //        }
        //        else //Solicitações com Processo Vinculado
        //        {
        //            objeto = objeto.Where(s => s.IdDiaria != null);
        //        }

        //        return objeto.OrderBy(p => p.DataViagem).ToList();
        //    }
        //}

        /// Busca de Solicitação por Servidor e departamento do usuário
        /// <param name="setor">setor do usuário</param>
        /// <param name="idservidor">id do servidor</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<SolicitacaoDiaria> BuscaSolicitacaoServidor(string setor, int idservidor)
        {
            if (!string.IsNullOrEmpty(setor))
            {
                var objeto = (from s in Contexto.SolicitacaoDiaria
                              where (s.Usuario.Departamento.ToUpper().Contains(setor.ToUpper())) && (s.IdServidor == idservidor) && s.IdDiaria == null
                              orderby s.DataViagem
                              select s).ToList();
                return objeto;
            }
            else
            { // Se for administrador consulta todos setores
                var objeto1 = (from s in Contexto.SolicitacaoDiaria
                               where (s.IdServidor == idservidor) //&& s.IdDiaria == null
                               orderby s.DataViagem
                               select s).ToList();
                return objeto1;
            }
        }

        /// Busca de Solicitação por Servidor
        /// <param name="idservidor">id do servidor</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<SolicitacaoDiaria> BuscaSolicitacaoServidor(int idservidor)
        {
            var objeto = (from s in Contexto.SolicitacaoDiaria
                          where (s.IdServidor == idservidor) && s.IdDiaria == null
                          orderby s.DataViagem
                          select s).ToList();

            return objeto;
        }

        /// Busca de Solicitação por data da viagem e departamento do usuário
        /// <param name="setor">Setor do Usuário</param>
        /// <param name="setor">data da saída</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<SolicitacaoDiaria> BuscaSolicitacaoDtSaida(string setor, DateTime dtSaida)
        {
            if (!string.IsNullOrEmpty(setor))
            {
                var objeto = (from s in Contexto.SolicitacaoDiaria
                              where (s.Usuario.Departamento.ToUpper().Contains(setor.ToUpper())) && s.DataViagem == dtSaida.Date && s.IdDiaria == null
                              orderby s.DataViagem
                              select s).ToList();

                return objeto;
            }
            else
            { // Se for administrador consulta todos setores
                var objeto1 = (from s in Contexto.SolicitacaoDiaria
                               where (s.DataViagem == dtSaida.Date) //&& s.IdDiaria == null
                               orderby s.DataViagem
                               select s).ToList();
                return objeto1;
            }
        }

        /// Busca de Solicitação por data da chegada e departamento do usuário
        /// <param name="setor">Setor do Usuário</param>
        /// <param name="setor">data da chegada</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<SolicitacaoDiaria> BuscaSolicitacaoDtChegada(string setor, DateTime dtChegada)
        {
            if (!string.IsNullOrEmpty(setor))
            {
                var objeto = (from s in Contexto.SolicitacaoDiaria
                              where (s.Usuario.Departamento.ToUpper().Contains(setor.ToUpper())) && s.DataChegada == dtChegada.Date && s.IdDiaria == null
                              orderby s.DataViagem
                              select s).ToList();

                return objeto;
            }
            else
            { // Se for administrador consulta todos setores
                var objeto1 = (from s in Contexto.SolicitacaoDiaria
                               where (s.DataChegada == dtChegada.Date) //&& s.IdDiaria == null
                               orderby s.DataViagem
                               select s).ToList();
                return objeto1;
            }
        }

        /// <summary>
        /// Busca dos servidores relacionados a alguma solicitação de diária no mesmo período (entre a data da viagem e data de retorno)
        /// </summary>
        /// <param name="idServidor">Id do Servidor</param>
        /// <param name="DataViagemNova">Nova Data de Viagem</param>
        /// <param name="DataChegadaNova">Nova Data de Retorno</param>
        /// <returns>Um objeto do tipo ServidorDiaria</returns>
        public List<SolicitacaoDiaria> BuscaServidorConflitoDT(int idServidor, int idSolicitacao, DateTime DataViagemNova, DateTime DataChegadaNova)
        {
            var objeto = (from t in Contexto.SolicitacaoDiaria
                          join sd in Contexto.ServidorDiaria on t.IdSolicitacao equals sd.IdSolicitacaoDiaria into p_sd
                          from sd in p_sd.DefaultIfEmpty()
                          where ((t.IdSolicitacao != idSolicitacao) && (t.IdServidor == idServidor) && (t.DataViagem != null && t.DataChegada != null) &&
                                 (((sd.IdTipoPrestouConta != 4) && (sd.IdTipoPrestouConta != 6)) || (sd.IdTipoPrestouConta == null)) && // Permitir solicitar diária em uma data em que ja houve uma solicitação, mas a mesma foi cancelada ou Sim, com devolução. RedMine #317
                                 ((t.DataViagem >= DataViagemNova.Date && t.DataViagem <= DataChegadaNova.Date) ||
                                 (t.DataViagem <= DataViagemNova.Date && t.DataChegada >= DataChegadaNova.Date) ||
                                 (t.DataChegada >= DataViagemNova.Date && t.DataChegada <= DataChegadaNova.Date)))
                          orderby t.DataViagem
                          select t).ToList();//FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca dos servidores relacionados a alguma solicitação de diária no mesmo período (entre a data da viagem e data de retorno)
        /// </summary>
        /// <param name="idServidor">Id do Servidor</param>
        /// <param name="DataViagemNova">Nova Data de Viagem</param>
        /// <param name="DataChegadaNova">Nova Data de Retorno</param>
        /// <returns>Um objeto do tipo ServidorDiaria</returns>
        //public SolicitacaoDiaria BuscaServidorConflitoDT(int idServidor, int idSolicitacao, DateTime DataViagemNova, DateTime DataChegadaNova)
        //{

        //    var objeto = (from t in Contexto.SolicitacaoDiaria
        //                  join sd in Contexto.ServidorDiaria on t.IdSolicitacao equals sd.IdSolicitacaoDiaria into p_sd
        //                  from sd in p_sd.DefaultIfEmpty()
        //                  where ((t.IdSolicitacao != idSolicitacao) && (t.IdServidor == idServidor) && (t.DataViagem != null && t.DataChegada != null) &&
        //                         ((sd.IdTipoPrestouConta != 4) || (sd.IdTipoPrestouConta == null))) // Permitir solicitar diária em uma data em que ja houve uma solicitação, mas a mesma foi cancelada 
        //                  select t);

        //    if (DataViagemNova >= DateTime.Parse("2014-09-01"))
        //    {
        //        int totalDias = DataChegadaNova.Subtract(DataViagemNova).Days;

        //        if (totalDias > 1)
        //            objeto = objeto.Where(t => (t.DataViagem >= (t.HoraViagem != "08:00" ? DataViagemNova.AddDays(1).Date : DataViagemNova.Date) && t.DataViagem <= (t.HoraChegada != "18:00" ? DataChegadaNova.AddDays(-1).Date : DataChegadaNova.Date)) ||
        //                                      (t.DataViagem <= (t.HoraViagem != "08:00" ? DataViagemNova.AddDays(1).Date : DataViagemNova.Date) && t.DataChegada >= (t.HoraChegada != "18:00" ? DataChegadaNova.AddDays(-1).Date : DataChegadaNova.Date)) ||
        //                                      (t.DataChegada >= (t.HoraViagem != "08:00" ? DataViagemNova.AddDays(1).Date : DataViagemNova.Date) && t.DataChegada <= (t.HoraChegada != "18:00" ? DataChegadaNova.AddDays(-1).Date : DataChegadaNova.Date)));
        //        else
        //            objeto = objeto.Where(t => (t.DataViagem >= DataViagemNova.Date && t.DataViagem <= DataChegadaNova.Date) ||
        //                                       (t.DataViagem <= DataViagemNova.Date && t.DataChegada >= DataChegadaNova.Date) ||
        //                                       (t.DataChegada >= DataViagemNova.Date && t.DataChegada <= DataChegadaNova.Date));
        //    }
        //    else
        //        objeto = objeto.Where(t => (t.DataViagem >= DataViagemNova.Date && t.DataViagem <= DataChegadaNova.Date) ||
        //                                   (t.DataViagem <= DataViagemNova.Date && t.DataChegada >= DataChegadaNova.Date) ||
        //                                   (t.DataChegada >= DataViagemNova.Date && t.DataChegada <= DataChegadaNova.Date));

        //    return objeto.FirstOrDefault();
        //}

        /// Busca de Solicitação por Processo
        /// <param name="processo">Processo</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<SolicitacaoDiaria> BuscaSolicitacaoProcesso(string processo)
        {
            var objeto = (from s in Contexto.SolicitacaoDiaria
                          where (s.Processo == processo) && s.IdDiaria != null
                          orderby s.DataChegada, s.HoraChegada, s.HoraViagem
                          select s).ToList();

            return objeto;
        }

        /// Busca de Servidores Distintos das Solicitações do Processo
        /// <param name="processo">Processo</param>
        /// <param name="processo">IdServidor</param>
        /// <returns>Uma lista de objetos do Solicitacao Diaria</returns>
        public List<ListaSolicitacaoServidor> BuscaSolicitacaoServidoresDist(string processo, int IdServidor)
        {
            var objeto = (from s in Contexto.SolicitacaoDiaria
                          where s.IdDiaria != null
                          select new ListaSolicitacaoServidor
                          {
                              Processo = s.Processo,
                              IdServidor = s.IdServidor,
                              Nome = s.Servidor.Nome,
                              CPF = s.Servidor.CPF,
                              Email = s.Servidor.Email,
                              Cargo = s.Servidor.Cargo,
                          });

            if (IdServidor > 0)
                objeto = objeto.Where(p => p.IdServidor == IdServidor);

            if (!string.IsNullOrEmpty(processo))
                objeto = objeto.Where(p => p.Processo == processo);

            return objeto.Distinct().OrderBy(r => r.Nome).ToList();
        }

        /// Busca de Qtd e Valores de Diárias dos Servidores Distintos das Solicitações do Processo
        /// <param name="processo">Processo</param>
        /// <param name="processo">IdServidor</param>
        /// <returns>Umbjeto</returns>
        public sp_CalculaTotalDiarias_Result BuscaSolicitacaoServidoresDistQtdValor(string processo, int IdServidor)
        {
            //ALTERADO EM 13/12/2018
            //var objeto = (from s in Contexto.func_CalculaTotalDiarias(processo, IdServidor)
            //              select s).FirstOrDefault();
            var objeto = (from s in Contexto.sp_CalculaTotalDiarias(processo, IdServidor)
                          select s).FirstOrDefault();

            return objeto;
        }

        /// Lista com dias
        /// <returns>Uma lista de objetos ListaItem</returns>
        public List<sp_ListaDiasMes_Result> BuscaListaDias(int Mes, int Ano)
        {
            //ALTERADO EM 13/12/2018
            //var objeto = (from s in Contexto.func_ListaDiasMes(Mes, Ano)
            //              select s).ToList();
            var objeto = (from s in Contexto.sp_ListaDiasMes(Mes, Ano)
                          select s).ToList();
            return objeto;
        }

        /// Insere na tabela de Solicitações um registro que foi apagado indevidamente
        /// <returns>Id Solicitação</returns>
        public int RestaurarSolicitacao(LogTransacao registro)
        {
            try
            {
                //ALTERADO EM 13/12/2018
                //Efetuar a contagem das colunas do registro.
                //Os logs de solicitacoes antigos contem menos colunas que os atuais, o que causa erro na recuperação.
                //Isso ocorre pois a tabele deve ter sido atualizada com mais campos.
                var m1 = Regex.Matches(registro.Registro, @"\bId\S+(?=:)|(?<=\| )\s*(\w+)(?=:)").Cast<Match>().Select(a => a.Value).ToArray();

                this.Contexto = new ControleDiarias_Entities();
                StringBuilder sqlStatement = new StringBuilder();

                if (m1.Length > 23)
                {
                    sqlStatement.Append("INSERT [dbo].[SolicitacaoDiaria] ([IdSolicitacao],[IdUsuario],[IdServidor],[IdCargo],[Banco],[Agencia],[Conta],[Processo],[IdDiaria],[Destino],[HoraViagem],");
                    sqlStatement.Append("[HoraChegada],[IdTipoDiaria],[IdTipoDeslocamento],[CkAcrescimo],[Qtd],[Valor],[Motivo],[IdSubsecretaria],[ValorDevolucao],[DataDevolucao],[MotivoDevolucao],[ValorAlterado],[DataViagem],[DataChegada],[DataAtualizacao],[DataCriacao]) ");
                    sqlStatement.AppendFormat("VALUES ({0} @DataViagem, @DataChegada, @DataAtualizacao, @DataCriacao); ", registro.ValoresColunas);
                }
                else {                  
                    //sqlStatement.Append("BEGIN TRAN T; ");
                    //sqlStatement.Append("SET IDENTITY_INSERT [dbo].[SolicitacaoDiaria] ON;");
                    sqlStatement.Append("INSERT [dbo].[SolicitacaoDiaria] ([IdSolicitacao],[IdUsuario],[IdServidor],[IdCargo],[Banco],[Agencia],[Conta],[Processo],[IdDiaria],[Destino],[HoraViagem],");
                    sqlStatement.Append("[HoraChegada],[IdTipoDiaria],[IdTipoDeslocamento],[CkAcrescimo],[Qtd],[Valor],[Motivo],[IdSubsecretaria],[DataViagem],[DataChegada],[DataAtualizacao],[DataCriacao]) ");
                    sqlStatement.AppendFormat("VALUES ({0} @DataViagem, @DataChegada, @DataAtualizacao, @DataCriacao); ", registro.ValoresColunas);
                    //sqlStatement.Append("SET IDENTITY_INSERT [dbo].[SolicitacaoDiaria] OFF;");
                    //sqlStatement.Append("ROLLBACK TRAN T;");
                }

                var args = new DbParameter[] {
                        new SqlParameter { ParameterName = "@DataViagem", Value = registro.DataViagem, DbType = DbType.DateTime },
                        new SqlParameter { ParameterName = "@DataChegada", Value = registro.DataChegada, DbType = DbType.DateTime },
                        new SqlParameter { ParameterName = "@DataAtualizacao", Value = registro.DataAtualizacao, DbType = DbType.DateTime },
                        new SqlParameter { ParameterName = "@DataCriacao", Value = registro.DataCriacao, DbType = DbType.DateTime }
                };

                var rowsAffected = Contexto.ExecuteStoreCommand(sqlStatement.ToString(), args);
                return rowsAffected;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        /// Lista de centro de custos
        /// <returns>Uma lista de objetos CentroCusto</returns>
        public List<CentroCusto> BuscaCentroCustos(List<int> valuesCheckbox)
        {
            List<CentroCusto> objeto = null;
            if ((valuesCheckbox != null) && (!valuesCheckbox.Any()))
                objeto = Contexto.CentroCustos.Where(cc => !valuesCheckbox.Contains(cc.Id)).ToList();
            else
                objeto = Contexto.CentroCustos.ToList();
            return objeto;
        }

        /// Busca de Centro de Custo para ser utilizada nas DropDownLists
        /// <param name="nome">Nome da Escola</param>
        /// <returns>Uma lista de objetos do tipo CentroCusto</returns>
        public List<CentroCusto> BuscaCentroCustosPorNome(List<int> valuesCheckbox, string nome)
        {
            List<CentroCusto> objeto = null;
            if ((valuesCheckbox != null) && (!valuesCheckbox.Any()))
                objeto = Contexto.CentroCustos.Where(cc => !valuesCheckbox.Contains(cc.Id)).Where(cc => cc.Nome.ToUpper().Contains(nome.ToUpper())).ToList();
            else
                objeto = Contexto.CentroCustos.Where(cc => cc.Nome.ToUpper().Contains(nome.ToUpper())).ToList();
            return objeto;
        }

        /// <summary>
        /// insere rateios a uma solicitação
        /// </summary>
        /// <param name="solicitacao"></param>
        public void InserirRateios(List<Rateio> rateios)
        {
            foreach (var r in rateios)
                this.Contexto.Rateios.AddObject(r);
        }

        /// <summary>
        /// exclui rateios de uma solicitação
        /// </summary>
        /// <param name="solicitacao"></param>
        public void excluirRateiosRelacionados(SolicitacaoDiaria solicitacao)
        {
            //foreach (var r in solicitacao.Rateios)
            //{
            //    this.Contexto.Rateios.DeleteObject(r);
            //}
            var rowsAffected = this.Contexto.ExecuteStoreCommand("DELETE FROM dbo.Rateios WHERE SolicitacaoDiaria_IdSolicitacao = {0}", solicitacao.IdSolicitacao);


        }
    }
}
