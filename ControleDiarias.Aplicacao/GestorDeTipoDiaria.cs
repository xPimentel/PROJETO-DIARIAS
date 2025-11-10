using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeTipoDiaria
    {
        private RepositorioDeTipoDiaria DAL { get; set; }

        public GestorDeTipoDiaria()
        {
            DAL = new RepositorioDeTipoDiaria();
        }

        public void Inserir(TipoDiaria novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoDiaria();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(TipoDiaria atualizaRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeTipoDiaria();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(TipoDiaria apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoDiaria();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        public List<ValorDiariaModificador> ListaModificadorTipoDiaria(TpDiaria id)
        {
            this.DAL = new RepositorioDeTipoDiaria();
            return this.DAL.ListaModificadorTipoDiaria(id);
        }

        public ValorDiariaModificador BuscaModificadorDiaria(TpDiaria tipo, int acrescimo)
        {
            this.DAL = new RepositorioDeTipoDiaria();
            return this.DAL.BuscaModificadorDiaria(tipo, acrescimo);
        }

        public ValorDiariaModificador BuscaModificadorDiaria(int id)
        {
            this.DAL = new RepositorioDeTipoDiaria();
            return this.DAL.BuscaModificadorDiaria(id);
        }

        /// <summary>
        /// Busca as Tipos de Diárias para ser utilizada nas DropDownLists
        /// </summary>
        /// <param name="Descricao">Descrição do Tipo de Diária</param>
        /// <returns>Um objeto do tipo TipoDiaria</returns>
        public List<TipoDiaria> BuscaTipoDiaria(string descricao)
        {
            DAL = new RepositorioDeTipoDiaria();
            return DAL.BuscaTipoDiaria(descricao);
        }

        /// <summary>
        /// Busca os Tipos de Diárias com nomes específicos
        /// </summary>
        /// <param name="Descricao">Descrição do Tipo de Diária</param>
        /// <returns>Um objeto do tipo TipoDiaria</returns>
        public List<TipoDiaria> BuscaTipoDiariaEsp(string descricao)
        {
            DAL = new RepositorioDeTipoDiaria();
            return DAL.BuscaTipoDiariaEsp(descricao);
        }

        /// <summary>
        /// Busca do Tipo de Diária por Id.
        /// </summary>
        /// <param name="id">Id do Tipo de Diária</param>
        /// <returns>Um objeto do tipo TipoDiaria</returns>
        public TipoDiaria BuscaTipoDiaria(int id)
        {
            DAL = new RepositorioDeTipoDiaria();
            return DAL.BuscaTipoDiaria(id);
        }

        /// <summary>
        /// Busca geral de Tipo de Diária para ser utilizada na busca
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<TipoDiaria> BuscaTipoDiaria()
        {
            DAL = new RepositorioDeTipoDiaria();
            return DAL.BuscaTipoDiaria();
        }
    }
}
