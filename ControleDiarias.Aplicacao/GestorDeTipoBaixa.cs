using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeTipoBaixa
    {
        private RepositorioDeTipoBaixa DAL { get; set; }

        public GestorDeTipoBaixa()
        {
            DAL = new RepositorioDeTipoBaixa();
        }

        public void Inserir(TipoBaixa novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoBaixa();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(TipoBaixa atualizaRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeTipoBaixa();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(TipoBaixa apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoBaixa();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        ///  Busca do Tipo de Baixa por descrição especifica
        /// </summary>
        /// <param name="Descricao">Descrição do Tipo de Baixa</param>
        /// <returns>Um objeto do tipo TipoBaixa</returns>
        public List<TipoBaixa> BuscaTipoBaixaEsp(string descricao)
        {
            DAL = new RepositorioDeTipoBaixa();
            return DAL.BuscaTipoBaixaEsp(descricao);
        }

        /// <summary>
        /// Busca do Tipo de Baixa para por descrição
        /// </summary>
        /// <param name="Descricao">Descrição do Tipo de Baixa</param>
        /// <returns>Um objeto do tipo TipoBaixa</returns>
        public List<TipoBaixa> BuscaTipoBaixa(string descricao)
        {
            DAL = new RepositorioDeTipoBaixa();
            return DAL.BuscaTipoBaixa(descricao);
        }

        /// <summary>
        /// Busca de Tipo de Baixa por Id.
        /// </summary>
        /// <param name="id">Id do Tipo de Baixa</param>
        /// <returns>Um objeto do tipo TipoBaixa</returns>
        public List<TipoBaixa> BuscaTipoBaixa()
        {
            DAL = new RepositorioDeTipoBaixa();
            return DAL.BuscaTipoBaixa();
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos objetos de Tipo Baixa
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public TipoBaixa BuscaTipoBaixa(int id)
        {
            DAL = new RepositorioDeTipoBaixa();
            return DAL.BuscaTipoBaixa(id);
        }
    }
}
