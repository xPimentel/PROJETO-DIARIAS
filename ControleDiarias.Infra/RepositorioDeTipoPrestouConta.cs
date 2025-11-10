using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;

namespace ControleDiarias.Infra
{
    public class RepositorioDeTipoPrestouConta
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeTipoPrestouConta()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(TipoPrestouConta novoRegistro)
        {
            this.Contexto.TipoPrestouConta.AddObject(novoRegistro);
        }

        public void Atualizar(TipoPrestouConta atualizaRegistro)
        {
            try
            {
                this.Contexto.TipoPrestouConta.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(TipoPrestouConta apagarRegistro)
        {
            this.Contexto.TipoPrestouConta.DeleteObject(apagarRegistro);
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// <summary>
        /// Busca do Tipo de Prestação de Contas por descrição específica
        /// </summary>
        /// <param name="descricao">Descricao do Tipo</param>
        /// <returns>Uma lista de objetos do tipo TipoPrestouConta</returns>
        public List<TipoPrestouConta> BuscaTipoPrestouContaEsp(string descricao)
        {
            var objeto = (from s in Contexto.TipoPrestouConta
                          where s.Descricao.ToUpper().Equals(descricao.ToUpper())
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Tipo de Prestação de Contas para ser utilizada nas DropDownLists
        /// </summary>
        /// <param name="descricao">Descricao do Tipo</param>
        /// <returns>Uma lista de objetos do tipo TipoPrestouConta</returns>
        public List<TipoPrestouConta> BuscaTipoPrestouConta(string descricao)
        {
            var objeto = (from s in Contexto.TipoPrestouConta
                          where s.Descricao.ToUpper().Contains(descricao.ToUpper())
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca geral dos Tipos de Prestações de Contas para serem utilizadas na busca
        /// </summary>
        /// <returns>Uma lista de objetos do tipo TipoPrestouConta</returns>
        public TipoPrestouConta BuscaTipoPrestouConta(int id)
        {
            var objeto = (from t in Contexto.TipoPrestouConta
                          where t.IdTipoPrestouConta == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca dos Tipos de Prestações de Contas por Id
        /// </summary>
        /// <param name="codigoTipoPrestouConta">Id da Tipo de Prestação de Conta</param>
        /// <returns>Um objeto do Tipo TipoPrestouConta</returns>
        public List<TipoPrestouConta> BuscaTipoPrestouConta()
        {
            return this.Contexto.TipoPrestouConta.ToList();
        }
    }
}
