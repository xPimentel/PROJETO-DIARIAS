using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;


namespace ControleDiarias.Aplicacao
{
    public class GestorDeCargo
    {
        private RepositorioDeCargo DAL { get; set; }

        public GestorDeCargo()
        {
            DAL = new RepositorioDeCargo();
        }

        public  void Inserir(Cargo novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeCargo();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(Cargo atualizaRegistro)
        {

            if (DAL == null)
                DAL = new RepositorioDeCargo();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(Cargo apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeCargo();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        /// Busca de Cargo por nome específico.
        /// </summary>
        /// <param name="nome">Cargo</param>
        /// <returns>Uma lista de objetos do tipo Cargo</returns>
        public List<Cargo> BuscaCargoEsp(string nome)
        {
            // Seleciona os Cargos:
            DAL = new RepositorioDeCargo();
            return DAL.BuscaPorNomeEsp(nome);
        }

        /// <summary>
        /// Busca de Cargo por nome.
        /// </summary>
        /// <param name="nome">Cargo</param>
        /// <returns>Uma lista de objetos do tipo Cargo</returns>
        public List<Cargo> BuscaCargo(string nome)
        {
            // Seleciona os Cargos:
            DAL = new RepositorioDeCargo();
            return DAL.BuscaPorNome(nome);
        }

        /// <summary>
        /// Busca do Cargo por Id.
        /// </summary>
        /// <param name="codigoCargo">Id do Cargo</param>
        /// <returns>Um objeto do Tipo Cargo</returns>
        public Cargo BuscaCargo(int id)
        {
            if (DAL == null) DAL = new RepositorioDeCargo();
            return DAL.BuscaPorId(id);
        }

        /// <summary>
        /// Busca de todas os Cargos.
        /// </summary>
        /// <returns>Uma lista de objetos do tipo Cargo</returns>
        public List<Cargo> BuscaCargo()
        {
            if (DAL == null) DAL = new RepositorioDeCargo();
            return DAL.BuscaCargo();
        }
    }
}
