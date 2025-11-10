using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;

namespace ControleDiarias.Infra
{
    public class RepositorioDeTipoPendencia
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeTipoPendencia()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(TipoPendencia novoregistro)
        {
            this.Contexto.TipoPendencia.AddObject(novoregistro);
        }

        public void Atualizar(TipoPendencia atualizaRegistro)
        {
            try
            {
                this.Contexto.TipoPendencia.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        public void Excluir(TipoPendencia apagarRegistro)
        {
            this.Contexto.TipoPendencia.DeleteObject(apagarRegistro);
        }

        /// <summary>
        /// Busca o Tipo de Pendencia
        /// </summary>
        /// <param name="descricao">Descrição Tipo Pendencia</param>
        /// <returns>Uma lista de objetos do tipo TipoPendencia</returns>
        public List<TipoPendencia> BuscaTipoPendencia(string descricao)
        {
            var objeto = (from s in Contexto.TipoPendencia
                          where s.Descricao.ToUpper().Contains(descricao.ToUpper())
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca geral  dos TipoPendencia
        /// </summary>
        /// <returns>Uma lista de objetos do tipo TipoPendencia</returns>
        public List<TipoPendencia> BuscaTipoPendencia()
        {
            return this.Contexto.TipoPendencia.ToList();
        }

        /// <summary>
        /// Busca dos Tipo de Pendencia por Id
        /// </summary>
        /// <param name="id">Id do Tipo de Pendencia</param>
        /// <returns>Um objeto do Tipo TipoPendencia</returns>
        public TipoPendencia BuscaTipoPendencia(int id)
        {
            var objeto = (from t in Contexto.TipoPendencia
                          where t.IdTipoPendencia == id
                          select t).FirstOrDefault();

            return objeto;
        }
    }
}
