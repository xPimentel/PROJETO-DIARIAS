using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;
using System.Transactions;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeProcesso
    {
        private RepositorioDeProcesso DAL { get; set; }

        public GestorDeProcesso()
        {
            DAL = new RepositorioDeProcesso();
        }

        public void Inserir(Diaria novoRegistro)
        {
            if (DAL == null) 
                DAL = new RepositorioDeProcesso();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(Diaria atualizaRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeProcesso();
            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(Diaria apagarRegistro)
        {
            if (DAL == null) 
                DAL = new RepositorioDeProcesso();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        /// Busca de Processo de Diárias para ser utilizada nas DropDownLists
        /// </summary>
        /// <param name="idGerencia">Id da Gerência</param>
        /// <returns>Uma lista de objetos do tipo Diaria</returns>
        public List<Diaria> BuscaPorGerencia(int idGerencia)
        {
                DAL = new RepositorioDeProcesso();
            return DAL.BuscaPorGerencia(idGerencia);
        }

        /// <summary>
        /// Busca de Processo de Diárias para ser utilizada nas DropDownLists
        /// </summary>
        /// <param name="idServidor">Id do Tipo de Diária</param>
        /// <returns>Uma lista de objetos do tipo Diaria</returns>
        public List<Diaria> BuscaPorTipoDiaria(int idGerencia)
        {
            DAL = new RepositorioDeProcesso();
            return DAL.BuscaPorTipoDiaria(idGerencia);
        }

        /// <summary>
        /// Busca de Processo de Diárias para ser utilizada nas DropDownLists
        /// </summary>
        /// <param name="idServidor">Id do Servidor</param>
        /// <returns>Uma lista de objetos do tipo Diaria</returns>
        public List<Diaria> BuscaPorServidor(int idServidor)
        {
                DAL = new RepositorioDeProcesso();
            return DAL.BuscaPorServidor(idServidor);
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca de Processo de Diárias
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<Diaria> BuscaDiarias()
        {
            DAL = new RepositorioDeProcesso();
            return DAL.BuscaDiarias();
        }

        /// <summary>
        /// Busca de Processo de Diárias por período
        /// </summary>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <returns>Um lista contendo objetos do tipo Diaria</returns>
        public List<Diaria> BuscaPorDatas(DateTime viagem, DateTime retorno)
        {
            DAL = new RepositorioDeProcesso();
            return DAL.BuscaPorDatas(viagem, retorno);
        }

        /// <summary>
        /// Busca de Processo de Diária pelo número do Processo.
        /// </summary>
        /// <param name="processo">Nº do Processo</param>
        /// <returns>Um objeto do tipo Diaria</returns>
        public List<Diaria> BuscaPorProcesso(string processo)
        {
            DAL = new RepositorioDeProcesso();
            return DAL.BuscaPorProcesso(processo);
        }

        /// <summary>
        /// Busca de Processo de Diárias por Id.
        /// </summary>
        /// <param name="id">Id do Processo</param>
        /// <returns>Um objeto do tipo Diaria</returns>
        public Diaria BuscaPorId(int codigoDiaria)
        {
            DAL = new RepositorioDeProcesso();
            return DAL.BuscaPorId(codigoDiaria);
        }
    }
}
