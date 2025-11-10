using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;


namespace ControleDiarias.Infra
{
    public class RepositorioDeSubsecretaria
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeSubsecretaria()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(Subsecretaria novoRegistro)
        {
            this.Contexto.Subsecretaria.AddObject(novoRegistro);
        }

        public void Atualizar(Subsecretaria atualizaRegistro)
        {
            try
            {
                this.Contexto.Subsecretaria.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(Subsecretaria apagarRegistro)
        {
            this.Contexto.Subsecretaria.DeleteObject(apagarRegistro);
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
        /// <returns>Um objeto do tipo Subsecretaria</returns>
        public List<Subsecretaria> BuscaPorNomeEsp(string nome)
        {
            var objeto = (from s in Contexto.Subsecretaria
                          where s.Nome.ToUpper().Equals(nome.ToUpper())
                          orderby s.Nome
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Gerências por nome
        /// </summary>
        /// <param name="nome">Nome da Gerência</param>
        /// <returns>Um objeto do tipo Subsecretaria</returns>
        public List<Subsecretaria> BuscaPorNome(string nome)
        {
            var objeto = (from s in Contexto.Subsecretaria
                          where s.Nome.ToUpper().Contains(nome.ToUpper())
                          orderby s.Nome
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Gerências por Id.
        /// </summary>
        /// <param name="id">Id da Gerência</param>
        /// <returns>Um objeto do tipo Subsecretaria</returns>
        public Subsecretaria BuscaPorId(int id)
        {
            var objeto = (from t in Contexto.Subsecretaria
                          where t.IdSubsecretaria == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos objetos Subsecretaria
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<Subsecretaria> BuscaSubsecretaria()
        {
            var objeto = (from s in Contexto.Subsecretaria
                          orderby s.Nome
                          select s).ToList();

            return objeto;
        }
     }
}
