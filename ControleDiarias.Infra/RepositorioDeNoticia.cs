using System;
using System.Collections.Generic;
using System.Linq;
using ControleDiarias.Dominio;
using System.Data;

namespace ControleDiarias.Infra
{
    public class RepositorioDeNoticia
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeNoticia()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(Noticias novoRegistro)
        {
            this.Contexto.Noticias.AddObject(novoRegistro);
        }

        public void Atualizar(Noticias atualizaRegistro)
        {
            try
            {
                this.Contexto.Noticias.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(Noticias apagarRegistro)
        {
            this.Contexto.Noticias.DeleteObject(apagarRegistro);
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// <summary>
        /// Busca de Notícia por Id.
        /// </summary>
        /// <param name="id">Id de Notícia</param>
        /// <returns>Um objeto do tipo Notícia</returns>
        public Noticias BuscaPorId(int id)
        {
            var objeto = (from t in Contexto.Noticias
                          where t.IdNoticias == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Lista as Notícias
        /// </summary>
        /// <param name="status">Status</param>
        /// <param name="tipoacesso">Tipo de Acesso</param>
        /// <returns>Lista de Notícias</returns>
        public List<Noticias> BuscaNoticias(int status, int tipoacesso)
        {
            var objeto = (from s in Contexto.Noticias
                          where s.Status == status && s.IdTipoAcesso == tipoacesso
                          orderby s.DataNoticias descending, s.Prioridade
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca todas as Notícias por data.
        /// </summary>
        /// <param name="opcao">data</param>
        /// <returns>Um objeto do tipo Notícia</returns>
        public List<Noticias> BuscaNoticiaData(DateTime dtini, DateTime dtfim)
        {
            IQueryable<Noticias> objeto = Contexto.Noticias;

            if (dtini != DateTime.MinValue)
                objeto = objeto.Where(s => s.DataNoticias >= dtini);

            if (dtfim != DateTime.MinValue)
                objeto = objeto.Where(s => s.DataNoticias <= dtfim);

            return objeto.OrderByDescending(p => p.DataNoticias).ToList();
        }

        /// <summary>
        /// Busca de Notícia por Título e data
        /// <param name="opcao">titulo</param>
        /// <param name="opcao">data</param>
        /// <returns>Uma lista de objetos de Notícias</returns>
        public List<Noticias> BuscaNoticiaFiltro(string titulo, DateTime dtini, DateTime dtfim)
        {
            IQueryable<Noticias> objeto = Contexto.Noticias;
            if (!string.IsNullOrEmpty(titulo))
                objeto = objeto.Where(s => s.Titulo.ToUpper().Contains(titulo.ToUpper()));

            if (dtini != DateTime.MinValue)
                objeto = objeto.Where(s => s.DataNoticias >= dtini);

            if (dtfim != DateTime.MinValue)
                objeto = objeto.Where(s => s.DataNoticias <= dtfim);

            return objeto.OrderByDescending(p => p.DataNoticias).ToList();
        }
    }
}
