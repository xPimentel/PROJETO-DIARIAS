using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;


namespace ControleDiarias.Infra
{
    public class RepositorioDeGerencia
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeGerencia()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(Gerencia novoRegistro)
        {
            this.Contexto.Gerencia.AddObject(novoRegistro);
        }

        public void Atualizar(Gerencia atualizaRegistro)
        {
            try
            {
                this.Contexto.Gerencia.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(Gerencia apagarRegistro)
        {
            this.Contexto.Gerencia.DeleteObject(apagarRegistro);
            Commit();
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// <summary>
        /// Busca de Gerências por nome específico.
        /// </summary>
        /// <param name="nome">Nome da Gerência</param>
        /// <returns>Um objeto do tipo Gerencia</returns>
        public List<Gerencia> BuscaPorNomeEsp(string nome)
        {
            var objeto = (from s in Contexto.Gerencia
                          where s.Nome.ToUpper().Equals(nome.ToUpper())
                          orderby s.Nome
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Gerências por nome
        /// </summary>
        /// <param name="nome">Nome da Gerência</param>
        /// <returns>Um objeto do tipo Gerencia</returns>
        public List<Gerencia> BuscaPorNome(string nome)
        {
            var objeto = (from s in Contexto.Gerencia
                          where s.Nome.ToUpper().Contains(nome.ToUpper())
                          orderby s.Nome
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Gerências por Id.
        /// </summary>
        /// <param name="id">Id da Gerência</param>
        /// <returns>Um objeto do tipo Gerencia</returns>
        public Gerencia BuscaPorId(int id)
        {
            var objeto = (from t in Contexto.Gerencia
                          where t.IdGerencia == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos objetos Gerencia
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<Gerencia> BuscaGerencia()
        {
            var objeto = (from s in Contexto.Gerencia
                          orderby s.Nome
                          select s).ToList();

            return objeto;
        }
     }
}
