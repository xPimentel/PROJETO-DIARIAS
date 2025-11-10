using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;


namespace ControleDiarias.Aplicacao
{
    public class GestorDeGerencia
    {
        private RepositorioDeGerencia DAL { get; set; }

        public GestorDeGerencia()
        {
            DAL = new RepositorioDeGerencia();
        }

        public  void Inserir(Gerencia novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeGerencia();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(Gerencia atualizaRegistro)
        {

            if (DAL == null)
                DAL = new RepositorioDeGerencia();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(Gerencia apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeGerencia();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }


        /// <summary>
        /// Busca de Gerência por nome específico.
        /// </summary>
        /// <param name="nome">nome ou Gerência</param>
        /// <returns>Uma lista de objetos do tipo Gerencia</returns>
        public List<Gerencia> BuscaGerenciaEsp(string nome)
        {
            // Seleciona as Gerências:
            DAL = new RepositorioDeGerencia();
            return DAL.BuscaPorNomeEsp(nome);
        }

        /// <summary>
        /// Busca de Gerência por nome.
        /// </summary>
        /// <param name="nome">nome ou Gerência</param>
        /// <returns>Uma lista de objetos do tipo Gerencia</returns>
        public List<Gerencia> BuscaGerencia(string nome)
        {
            // Seleciona as Gerências:
            DAL = new RepositorioDeGerencia();
            return DAL.BuscaPorNome(nome);
        }

        /// <summary>
        /// Busca de Gerência por Id.
        /// </summary>
        /// <param name="codigoGerencia">Id da Gerência</param>
        /// <returns>Um objeto do Tipo Gerencia</returns>
        public Gerencia BuscaGerencia(int id)
        {
            if (DAL == null) DAL = new RepositorioDeGerencia();
            return DAL.BuscaPorId(id);
        }

        /// <summary>
        /// Busca de todas as Gerências.
        /// </summary>
        /// <returns>Uma lista de objetos do tipo Gerencia</returns>
        public List<Gerencia> BuscaGerencia()
        {
            if (DAL == null) DAL = new RepositorioDeGerencia();
            return DAL.BuscaGerencia();
        }
    }
}
