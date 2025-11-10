using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;


namespace ControleDiarias.Infra
{
    public class RepositorioDeTipoDeslocamento
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeTipoDeslocamento()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(TipoDeslocamento novoRegistro)
        {
            this.Contexto.TipoDeslocamento.AddObject(novoRegistro);
        }

        public void Atualizar(TipoDeslocamento atualizaRegistro)
        {
            try
            {
                this.Contexto.TipoDeslocamento.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(TipoDeslocamento apagarRegistro)
        {
            this.Contexto.TipoDeslocamento.DeleteObject(apagarRegistro);
            Commit();
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// <summary>
        /// Busca de TipoDeslocamentos por nome específico.
        /// </summary>
        /// <param name="nome">Nome do TipoDeslocamento</param>
        /// <returns>Um objeto do tipo TipoDeslocamento</returns>
        public List<TipoDeslocamento> BuscaPorNomeEsp(string nome)
        {
            var objeto = (from s in Contexto.TipoDeslocamento
                          where s.Descricao.ToUpper().Equals(nome.ToUpper())
                          orderby s.Descricao
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de TipoDeslocamentos por nome
        /// </summary>
        /// <param name="nome">Nome do TipoDeslocamento</param>
        /// <returns>Um objeto do tipo TipoDeslocamento</returns>
        public List<TipoDeslocamento> BuscaPorNome(string nome)
        {
            var objeto = (from s in Contexto.TipoDeslocamento
                          where s.Descricao.ToUpper().Contains(nome.ToUpper())
                          orderby s.Descricao
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de TipoDeslocamentos por Id.
        /// </summary>
        /// <param name="id">Id do TipoDeslocamento</param>
        /// <returns>Um objeto do tipo TipoDeslocamento</returns>
        public TipoDeslocamento BuscaPorId(int id)
        {
            var objeto = (from t in Contexto.TipoDeslocamento
                          where t.IdTipoDeslocamento == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos objetos TipoDeslocamento
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<TipoDeslocamento> BuscaTipoDeslocamento()
        {
            var objeto = (from s in Contexto.TipoDeslocamento
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de todas os TipoDeslocamentos.
        /// </summary>
        /// <param name="codigoTipoDeslocamento">Id do TipoDiaria</param>
        /// <returns>Uma lista de objetos do tipo TipoDeslocamento</returns>
        public List<TipoDeslocamento> BuscaTipoDeslocamentoIdTipoDiaria(int id)
        {
            var objeto = (from t in Contexto.TipoDeslocamento
                          where t.IdTipoDiaria == id
                          select t).ToList();

            return objeto;
        }

     }
}
