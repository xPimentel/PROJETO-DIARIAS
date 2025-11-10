using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeTipoPendencia
    {
        private RepositorioDeTipoPendencia DAL { get; set; }

        public GestorDeTipoPendencia()
        {
            DAL = new RepositorioDeTipoPendencia();
        }

        public void Inserir(TipoPendencia novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoPendencia();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(TipoPendencia atualizaRegistro)
        {

            if (DAL == null)
                DAL = new RepositorioDeTipoPendencia();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(TipoPendencia apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoPendencia();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        /// Busca o Tipo de Pendencia do Usúario
        /// </summary>
        /// <param name="descricao">Descrição Tipo Pendencia</param>
        /// <returns>Uma lista de objetos do tipo TipoPendencia</returns>
        public List<TipoPendencia> BuscaTipoPendencia(string descricao)
        {

            DAL = new RepositorioDeTipoPendencia();
            return DAL.BuscaTipoPendencia(descricao);
        }

        /// <summary>
        /// Busca geral  dos TipoPendencia
        /// </summary>
        /// <returns>Uma lista de objetos do tipo TipoPendencia</returns>
        public List<TipoPendencia> BuscaTipoPendencia()
        {
            if (DAL == null) DAL = new RepositorioDeTipoPendencia();
            return DAL.BuscaTipoPendencia();
        }

        /// <summary>
        /// Busca dos Tipo de Pendencia por Id
        /// </summary>
        /// <param name="id">Id do Tipo de Pendencia</param>
        /// <returns>Um objeto do Tipo TipoPendencia</returns>
        public TipoPendencia BuscaTipoPendencia(int id)
        {
            if (DAL == null) DAL = new RepositorioDeTipoPendencia();
            return DAL.BuscaTipoPendencia(id);
        }
    }
}