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
    public class GestorDeNoticia
    {
        private RepositorioDeNoticia DAL { get; set; }

        public GestorDeNoticia()
        {
            DAL = new RepositorioDeNoticia();
        }

        public void Inserir(Noticias novoRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeNoticia();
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

		public List<NoticiaUsuario> BuscarNoticiasLidasPeloUsuario(long idUsuario)
        {
            var DAL1 = new RepositorioDeNoticiaUsuario();
            return DAL1.BuscarNoticiasLidasPeloUsuario(idUsuario);
        }

        public void ConfirmarLeituraLidaPeloUsuario(int idNoticia, long idUsuario)
        {
            var DAL1 = new RepositorioDeNoticiaUsuario();
            var novoRegistro = new NoticiaUsuario();

            novoRegistro.IdNoticia = idNoticia;
            novoRegistro.IdUsuario = (int)idUsuario;
            novoRegistro.DataLeitura = DateTime.Now;

            DAL1.Inserir(novoRegistro);
        }
		
        public void Atualizar(Noticias atualizaRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeNoticia();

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

        public void Excluir(Noticias apagarRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeNoticia();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        /// Busca de Notícia por Id.
        /// </summary>
        /// <param name="id">Id de Notícia</param>
        /// <returns>Um objeto do tipo Notícia</returns>
        public Noticias BuscaNoticia(int id)
        {
            return DAL.BuscaPorId(id);
        }

        /// <summary>
        /// Busca todas as Notícias por data.
        /// </summary>
        /// <param name="opcao">data</param>
        /// <returns>Um objeto do tipo Notícia</returns>
        public List<Noticias> BuscaNoticiaData(DateTime dtini, DateTime dtfim)
        {
            DAL = new RepositorioDeNoticia();
            return DAL.BuscaNoticiaData(dtini, dtfim);
        }

        /// <summary>
        /// Busca de Notícia por Título e data
        /// <param name="opcao">titulo</param>
        /// <param name="opcao">data</param>
        /// <returns>Uma lista de objetos de Notícias</returns>
        public List<Noticias> BuscaNoticiaFiltro(string titulo, DateTime dtini, DateTime dtfim)
        {
            DAL = new RepositorioDeNoticia();
            return DAL.BuscaNoticiaFiltro(titulo, dtini, dtfim);
        }

        /// <summary>
        /// Lista as Notícias
        /// </summary>
        /// <param name="stauts">Status</param>
        /// <param name="tipoacesso">Tipo de Acesso</param>
        /// <returns>Lista de Notícias</returns>
        public List<Noticias> BuscaNoticias(int status, int tipoacesso)
        {
            DAL = new RepositorioDeNoticia();
            return DAL.BuscaNoticias(status, tipoacesso);
        }
    }
}
