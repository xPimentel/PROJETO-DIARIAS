using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;


namespace ControleDiarias.Infra
{
    public class RepositorioDeCargo
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeCargo()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(Cargo novoRegistro)
        {
            this.Contexto.Cargo.AddObject(novoRegistro);
        }

        public void Atualizar(Cargo atualizaRegistro)
        {
            try
            {
                this.Contexto.Cargo.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(Cargo apagarRegistro)
        {
            this.Contexto.Cargo.DeleteObject(apagarRegistro);
            Commit();
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// <summary>
        /// Busca de Cargos por nome específico.
        /// </summary>
        /// <param name="nome">Nome do Cargo</param>
        /// <returns>Um objeto do tipo Cargo</returns>
        public List<Cargo> BuscaPorNomeEsp(string nome)
        {
            var objeto = (from s in Contexto.Cargo
                          where s.Descricao.ToUpper().Equals(nome.ToUpper())
                          orderby s.Descricao
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Cargos por nome
        /// </summary>
        /// <param name="nome">Nome do Cargo</param>
        /// <returns>Um objeto do tipo Cargo</returns>
        public List<Cargo> BuscaPorNome(string nome)
        {
            var objeto = (from s in Contexto.Cargo
                          where s.Descricao.ToUpper().Contains(nome.ToUpper())
                          orderby s.Descricao
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Cargos por Id.
        /// </summary>
        /// <param name="id">Id do Cargo</param>
        /// <returns>Um objeto do tipo Cargo</returns>
        public Cargo BuscaPorId(int id)
        {
            var objeto = (from t in Contexto.Cargo
                          where t.IdCargo == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos objetos Cargo
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<Cargo> BuscaCargo()
        {
            var objeto = (from s in Contexto.Cargo
                          select s).ToList();

            return objeto;
        }
     }
}
