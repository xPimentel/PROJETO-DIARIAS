using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;
using System.Transactions;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeServidor
    {
        private RepositorioDeServidor DAL { get; set; }

        public GestorDeServidor()
        {
            DAL = new RepositorioDeServidor();
        }

        public void Inserir(Servidor novoRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeServidor();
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

        public void Atualizar(Servidor atualizaRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeServidor();
            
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

        public void Excluir(Servidor apagarRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeServidor();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// Busca de Servidor para ser utilizada nas DropDownLists
        /// <param name="nome">Nome ou Servidor</param>
        /// <returns>Uma lista de objetos do tipo Servidor</returns>
        public List<Servidor> BuscaServidor(string nome)
        {
            if (DAL == null)
                DAL = new RepositorioDeServidor();
            return DAL.BuscaPorNome(nome);
        }

        /// Busca geral de Servidores
        /// <returns>Uma lista de objetos do tipo Servidor</returns>
        public List<Servidor> BuscaServidor()
        {
            if (DAL == null)
                DAL = new RepositorioDeServidor();
            return DAL.BuscaServidor();
        }

        /// Busca das Séries por Id
        /// <param name="codigoServidor">Id da Série</param>
        /// <returns>Um objeto do Tipo Servidor</returns>
        public Servidor BuscaServidor(int codigoServidor)
        {
            if (DAL == null)
                DAL = new RepositorioDeServidor();
            return DAL.BuscaServidor(codigoServidor);
        }

        /// Busca por CPF
        /// <param name="cpf">CPF do Servidor</param>
        /// <returns>Um objeto do Tipo Servidor</returns>
        public Servidor BuscaServidorPorCPF(string cpf)
        {
            if (DAL == null)
                DAL = new RepositorioDeServidor();
            return DAL.BuscaPorCPF(cpf);
        }
    }
}
