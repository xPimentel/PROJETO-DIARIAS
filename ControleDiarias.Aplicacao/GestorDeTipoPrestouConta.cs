using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeTipoPrestouConta
    {
        private RepositorioDeTipoPrestouConta DAL { get; set; }

        public GestorDeTipoPrestouConta()
        {
            DAL = new RepositorioDeTipoPrestouConta();
        }

        public void Inserir(TipoPrestouConta novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoPrestouConta();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(TipoPrestouConta atualizaRegistro)
        {

            if (DAL == null)
                DAL = new RepositorioDeTipoPrestouConta();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(TipoPrestouConta apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoPrestouConta();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        /// Busca do Tipo de Prestação de Contas por descrição específica
        /// </summary>
        /// <param name="descricao">Descricao do Tipo</param>
        /// <returns>Uma lista de objetos do tipo TipoPrestouConta</returns>
        public List<TipoPrestouConta> BuscaTipoPrestouContaEsp(string descricao)
        {
            DAL = new RepositorioDeTipoPrestouConta();
            return DAL.BuscaTipoPrestouContaEsp(descricao);
        }

        /// <summary>
        /// Busca de Tipo de Prestação de Contas para ser utilizada nas DropDownLists
        /// </summary>
        /// <param name="descricao">Descricao do Tipo</param>
        /// <returns>Uma lista de objetos do tipo TipoPrestouConta</returns>
        public List<TipoPrestouConta> BuscaTipoPrestouConta(string descricao)
        {
            DAL = new RepositorioDeTipoPrestouConta();
            return DAL.BuscaTipoPrestouConta(descricao);
        }

        /// <summary>
        /// Busca geral dos Tipos de Prestações de Contas para serem utilizadas na busca
        /// </summary>
        /// <returns>Uma lista de objetos do tipo TipoPrestouConta</returns>
        public List<TipoPrestouConta> BuscaTipoPrestouConta()
        {
            DAL = new RepositorioDeTipoPrestouConta();
            return DAL.BuscaTipoPrestouConta();
        }

        /// <summary>
        /// Busca dos Tipos de Prestações de Contas por Id
        /// </summary>
        /// <param name="codigoTipoPrestouConta">Id da Tipo de Prestação de Conta</param>
        /// <returns>Um objeto do Tipo TipoPrestouConta</returns>
        public TipoPrestouConta BuscaTipoPrestouConta(int id)
        {
            DAL = new RepositorioDeTipoPrestouConta();
            return DAL.BuscaTipoPrestouConta(id);
        }
    }
}
