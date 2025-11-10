using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;

namespace ControleDiarias.Infra
{
    public class RepositorioDeTipoBaixa
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeTipoBaixa()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(TipoBaixa novoregistro)
        {
            this.Contexto.TipoBaixa.AddObject(novoregistro);
        }

        public void Atualizar(TipoBaixa atualizaRegistro)
        {
            try
            {
                this.Contexto.TipoBaixa.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(TipoBaixa apagarRegistro)
        {
            this.Contexto.TipoBaixa.DeleteObject(apagarRegistro);
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// <summary>
        /// Busca do Tipo de Baixa por descrição especifica
        /// </summary>
        /// <param name="Descricao">Descrição do Tipo de Baixa</param>
        /// <returns>Um objeto do tipo TipoBaixa</returns>
        public List<TipoBaixa> BuscaTipoBaixaEsp(string descricao)
        {
            var objeto = (from s in Contexto.TipoBaixa
                          where s.Descricao.ToUpper().Equals(descricao.ToUpper())
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca do Tipo de Baixa
        /// </summary>
        /// <param name="Descricao">Descrição do Tipo de Baixa</param>
        /// <returns>Um objeto do tipo TipoBaixa</returns>
        public List<TipoBaixa> BuscaTipoBaixa(string descricao)
        {
            var objeto = (from s in Contexto.TipoBaixa
                          where s.Descricao.ToUpper().Contains(descricao.ToUpper())
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Tipo de Baixa por Id.
        /// </summary>
        /// <param name="id">Id do Tipo de Baixa</param>
        /// <returns>Um objeto do tipo TipoBaixa</returns>
        public TipoBaixa BuscaTipoBaixa(int id)
        {
            var objeto = (from t in Contexto.TipoBaixa
                          where t.IdTipoBaixa == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos objetos de Tipo Baixa
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<TipoBaixa> BuscaTipoBaixa()
        {
            return this.Contexto.TipoBaixa.ToList();
        }

    }
}
