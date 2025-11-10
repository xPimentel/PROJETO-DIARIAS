using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;

namespace ControleDiarias.Infra
{
    public class RepositorioDeTipoAcesso
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeTipoAcesso()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(TipoAcesso novoregistro)
        {
            this.Contexto.TipoAcesso.AddObject(novoregistro);
        }

        public void Atualizar(TipoAcesso atualizaRegistro)
        {
            try
            {
                this.Contexto.TipoAcesso.ApplyCurrentValues(atualizaRegistro);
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

        public void Excluir(TipoAcesso apagarRegistro)
        {
            this.Contexto.TipoAcesso.DeleteObject(apagarRegistro);
        }

        /// <summary>
        /// Busca o Tipo de Acesso do Usúario
        /// </summary>
        /// <param name="descricao">Descrição Tipo Acesso</param>
        /// <returns>Uma lista de objetos do tipo TipoAcesso</returns>
        public List<TipoAcesso> BuscaTipoAcesso(string descricao)
        {
            var objeto = (from s in Contexto.TipoAcesso
                          where s.Descricao.ToUpper().Contains(descricao.ToUpper())
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca geral  dos TipoAcesso
        /// </summary>
        /// <returns>Uma lista de objetos do tipo TipoAcesso</returns>
        public List<TipoAcesso> BuscaTipoAcesso()
        {
            return this.Contexto.TipoAcesso.ToList();
        }

        /// <summary>
        /// Busca dos Tipo de Acesso por Id
        /// </summary>
        /// <param name="id">Id do Tipo de Acesso</param>
        /// <returns>Um objeto do Tipo TipoAcesso</returns>
        public TipoAcesso BuscaTipoAcesso(int id)
        {
            var objeto = (from t in Contexto.TipoAcesso
                          where t.IdTipoAcesso == id
                          select t).FirstOrDefault();

            return objeto;
        }
    }
}
