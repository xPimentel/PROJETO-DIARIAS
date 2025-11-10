using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeTipoAcesso
    {
        private RepositorioDeTipoAcesso DAL { get; set; }

        public GestorDeTipoAcesso()
        {
            DAL = new RepositorioDeTipoAcesso();
        }

        public void Inserir(TipoAcesso novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoAcesso();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(TipoAcesso atualizaRegistro)
        {

            if (DAL == null)
                DAL = new RepositorioDeTipoAcesso();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(TipoAcesso apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoAcesso();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        /// Busca o Tipo de Acesso do Usúario
        /// </summary>
        /// <param name="descricao">Descrição Tipo Acesso</param>
        /// <returns>Uma lista de objetos do tipo TipoAcesso</returns>
        public List<TipoAcesso> BuscaTipoAcesso(string descricao)
        {

            DAL = new RepositorioDeTipoAcesso();
            return DAL.BuscaTipoAcesso(descricao);
        }

        /// <summary>
        /// Busca geral  dos TipoAcesso
        /// </summary>
        /// <returns>Uma lista de objetos do tipo TipoAcesso</returns>
        public List<TipoAcesso> BuscaTipoAcesso()
        {
            if (DAL == null) DAL = new RepositorioDeTipoAcesso();
            return DAL.BuscaTipoAcesso();
        }

        /// <summary>
        /// Busca dos Tipo de Acesso por Id
        /// </summary>
        /// <param name="id">Id do Tipo de Acesso</param>
        /// <returns>Um objeto do Tipo TipoAcesso</returns>
        public TipoAcesso BuscaTipoAcesso(int id)
        {
            if (DAL == null) DAL = new RepositorioDeTipoAcesso();
            return DAL.BuscaTipoAcesso(id);
        }
    }
}