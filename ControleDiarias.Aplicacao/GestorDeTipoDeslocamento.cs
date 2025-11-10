using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;


namespace ControleDiarias.Aplicacao
{
    public class GestorDeTipoDeslocamento
    {
        private RepositorioDeTipoDeslocamento DAL { get; set; }

        public GestorDeTipoDeslocamento()
        {
            DAL = new RepositorioDeTipoDeslocamento();
        }

        public  void Inserir(TipoDeslocamento novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoDeslocamento();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(TipoDeslocamento atualizaRegistro)
        {

            if (DAL == null)
                DAL = new RepositorioDeTipoDeslocamento();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(TipoDeslocamento apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoDeslocamento();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        /// Busca de TipoDeslocamento por nome específico.
        /// </summary>
        /// <param name="nome">TipoDeslocamento</param>
        /// <returns>Uma lista de objetos do tipo TipoDeslocamento</returns>
        public List<TipoDeslocamento> BuscaTipoDeslocamentoEsp(string nome)
        {
            // Seleciona os TipoDeslocamentos:
            DAL = new RepositorioDeTipoDeslocamento();
            return DAL.BuscaPorNomeEsp(nome);
        }

        /// <summary>
        /// Busca de TipoDeslocamento por nome.
        /// </summary>
        /// <param name="nome">TipoDeslocamento</param>
        /// <returns>Uma lista de objetos do tipo TipoDeslocamento</returns>
        public List<TipoDeslocamento> BuscaTipoDeslocamento(string nome)
        {
            // Seleciona os TipoDeslocamentos:
            DAL = new RepositorioDeTipoDeslocamento();
            return DAL.BuscaPorNome(nome);
        }

        /// <summary>
        /// Busca do TipoDeslocamento por Id.
        /// </summary>
        /// <param name="codigoTipoDeslocamento">Id do TipoDeslocamento</param>
        /// <returns>Um objeto do Tipo TipoDeslocamento</returns>
        public TipoDeslocamento BuscaTipoDeslocamento(int id)
        {
            if (DAL == null) DAL = new RepositorioDeTipoDeslocamento();
            return DAL.BuscaPorId(id);
        }

        /// <summary>
        /// Busca de todas os TipoDeslocamentos.
        /// </summary>
        /// <returns>Uma lista de objetos do tipo TipoDeslocamento</returns>
        public List<TipoDeslocamento> BuscaTipoDeslocamento()
        {
            if (DAL == null) DAL = new RepositorioDeTipoDeslocamento();
            return DAL.BuscaTipoDeslocamento();
        }

        /// <summary>
        /// Busca de todas os TipoDeslocamentos.
        /// </summary>
        /// <param name="codigoTipoDeslocamento">Id do TipoDiaria</param>
        /// <returns>Uma lista de objetos do tipo TipoDeslocamento</returns>
        public List<TipoDeslocamento> BuscaTipoDeslocamentoIdTipoDiaria(int id)
        {
            if (DAL == null) DAL = new RepositorioDeTipoDeslocamento();
            return DAL.BuscaTipoDeslocamentoIdTipoDiaria(id);
        }

    }
}
