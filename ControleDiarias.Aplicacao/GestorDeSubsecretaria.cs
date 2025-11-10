using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;


namespace ControleDiarias.Aplicacao
{
    public class GestorDeSubsecretaria
    {
        private RepositorioDeSubsecretaria DAL { get; set; }

        public GestorDeSubsecretaria()
        {
            DAL = new RepositorioDeSubsecretaria();
        }

        public  void Inserir(Subsecretaria novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeSubsecretaria();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(Subsecretaria atualizaRegistro)
        {

            if (DAL == null)
                DAL = new RepositorioDeSubsecretaria();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(Subsecretaria apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeSubsecretaria();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        /// Busca de Subsecretaria por nome específico.
        /// </summary>
        /// <param name="nome">nome ou Subsecretaria</param>
        /// <returns>Uma lista de objetos do tipo Subsecretaria</returns>
        public List<Subsecretaria> BuscaSubsecretariaEsp(string nome)
        {
            // Seleciona as Subsecretaria:
            DAL = new RepositorioDeSubsecretaria();
            return DAL.BuscaPorNomeEsp(nome);
        }

        /// <summary>
        /// Busca de Subsecretaria por nome.
        /// </summary>
        /// <param name="nome">nome ou Subsecretaria</param>
        /// <returns>Uma lista de objetos do tipo Subsecretaria</returns>
        public List<Subsecretaria> BuscaSubsecretaria(string nome)
        {
            // Seleciona as Subsecretaria:
            DAL = new RepositorioDeSubsecretaria();
            return DAL.BuscaPorNome(nome);
        }

        /// <summary>
        /// Busca de Subsecretaria por Id.
        /// </summary>
        /// <param name="codigoSubsecretaria">Id da Subsecretaria</param>
        /// <returns>Um objeto do Tipo Subsecretaria</returns>
        public Subsecretaria BuscaSubsecretaria(int id)
        {
            if (DAL == null) DAL = new RepositorioDeSubsecretaria();
            return DAL.BuscaPorId(id);
        }

        /// <summary>
        /// Busca de todas as Subsecretarias.
        /// </summary>
        /// <returns>Uma lista de objetos do tipo Subsecretaria</returns>
        public List<Subsecretaria> BuscaSubsecretaria()
        {
            if (DAL == null) DAL = new RepositorioDeSubsecretaria();
            return DAL.BuscaSubsecretaria();
        }
    }
}
