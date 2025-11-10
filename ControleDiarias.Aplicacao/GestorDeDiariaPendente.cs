using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;
using System.Transactions;
using System.Data.Common;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeDiariaPendente
    {
        private RepositorioDeDiariaPendente DAL { get; set; }

        public GestorDeDiariaPendente()
        {
            DAL = new RepositorioDeDiariaPendente();
        }

        public void Inserir(PendenciaDiaria novoRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeDiariaPendente();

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

        public void Atualizar(PendenciaDiaria atualizaRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeDiariaPendente();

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

        public void Excluir(PendenciaDiaria apagarRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeDiariaPendente();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        public List<PendenciaDiaria> BuscaPorServidorDiaria(int IdServidorDiaria)
        {
            if (DAL == null)
                DAL = new RepositorioDeDiariaPendente();
            return DAL.BuscaPorServidorDiaria(IdServidorDiaria);
        }

        public PendenciaDiaria BuscaPorPendenciaSemResposta(int idDiariaServidorDiaria)
        {
            if (DAL == null)
                DAL = new RepositorioDeDiariaPendente();
            return DAL.BuscaPorPendenciaSemResposta(idDiariaServidorDiaria);
        }

        public PendenciaDiaria BuscaPorPendenciaPrestacaoContaSemResposta(int idDiariaServidorDiaria)
        {
            if (DAL == null)
                DAL = new RepositorioDeDiariaPendente();
            return DAL.BuscaPorPendenciaPrestacaoContaSemResposta(idDiariaServidorDiaria);
        }

        public PendenciaDiaria BuscaServidorDiaria(int codigoServidorDiaria)
        {
            if (DAL == null)
                DAL = new RepositorioDeDiariaPendente();
            return DAL.BuscaServidorDiaria(codigoServidorDiaria);
        }

        public PendenciaDiaria BuscaPendenciaDiaria(int codigoPendenciaDiaria)
        {
            if (DAL == null)
                DAL = new RepositorioDeDiariaPendente();
            return DAL.BuscaPendenciaDiaria(codigoPendenciaDiaria);
        }

        public List<PendenciaDiaria> BuscaPorTipoPendencia(int id)
        {
            if (DAL == null)
                DAL = new RepositorioDeDiariaPendente();
            return DAL.BuscaPorTipoPendencia(id);
        }
    }
}
