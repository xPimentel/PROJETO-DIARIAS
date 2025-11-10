using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using ControleDiarias.Dominio;

namespace ControleDiarias.Infra
{
    public class RepositorioDeTipoDiaria
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeTipoDiaria()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(TipoDiaria novoregistro)
        {
            this.Contexto.TipoDiaria.AddObject(novoregistro);
        }

        public void Atualizar(TipoDiaria atualizaRegistro)
        {
            try
            {
                this.Contexto.TipoDiaria.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(TipoDiaria apagarRegistro)
        {
            this.Contexto.TipoDiaria.DeleteObject(apagarRegistro);
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// <summary>
        /// Busca as Tipos de Diárias com nomes específicos
        /// </summary>
        /// <param name="Descricao">Descrição do Tipo de Diária</param>
        /// <returns>Um objeto do tipo TipoDiaria</returns>
        public List<TipoDiaria> BuscaTipoDiariaEsp(string descricao)
        {
            var objeto = (from s in Contexto.TipoDiaria
                          where s.Descricao.ToUpper().Equals(descricao.ToUpper())
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca as Tipos de Diárias para ser utilizada nas DropDownLists
        /// </summary>
        /// <param name="Descricao">Descrição do Tipo de Diária</param>
        /// <returns>Um objeto do tipo TipoDiaria</returns>
        public List<TipoDiaria> BuscaTipoDiaria(string descricao)
        {
            var objeto = (from s in Contexto.TipoDiaria
                          where s.Descricao.ToUpper().Contains(descricao.ToUpper())
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca do Tipo de Diária por Id.
        /// </summary>
        /// <param name="id">Id do Tipo de Diária</param>
        /// <returns>Um objeto do tipo TipoDiaria</returns>
        public TipoDiaria BuscaTipoDiaria(int id)
        {
            var objeto = (from t in Contexto.TipoDiaria
                          where t.IdTipoDiaria == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca geral de Tipo de Diária para ser utilizada na busca
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<TipoDiaria> BuscaTipoDiaria()
        {
            return this.Contexto.TipoDiaria.ToList();
        }

        public List<ValorDiariaModificador> ListaModificadorTipoDiaria(TpDiaria id)
        {
            IQueryable<ValorDiariaModificador> source = this.Contexto.ValorDiariaModificador.Join((IEnumerable<TipoDiariaModificador>)this.Contexto.TipoDiariaModificador, (Expression<Func<ValorDiariaModificador, int>>)(dm => dm.IdValorDiariaMod), (Expression<Func<TipoDiariaModificador, int>>)(vm => vm.IdValorDiariaMod), (dm, vm) => new
            {
                dm = dm,
                vm = vm
            }).Where(data => data.vm.IdTipoDiaria == (int)id).Select(data => data.dm);
            (source as ObjectQuery).ToTraceString();
            return source.ToList<ValorDiariaModificador>();
        }

        public ValorDiariaModificador BuscaModificadorDiaria(TpDiaria tipo, int acrescimo) => this.Contexto.ValorDiariaModificador.Join((IEnumerable<TipoDiariaModificador>)this.Contexto.TipoDiariaModificador, (Expression<Func<ValorDiariaModificador, int>>)(dm => dm.IdValorDiariaMod), (Expression<Func<TipoDiariaModificador, int>>)(vm => vm.IdValorDiariaMod), (dm, vm) => new
        {
            dm = dm,
            vm = vm
        }).Where(data => data.vm.IdTipoDiaria == (int)tipo && data.vm.CkAcrescimo == (int?)acrescimo).Select(data => data.dm).FirstOrDefault<ValorDiariaModificador>();

        public ValorDiariaModificador BuscaModificadorDiaria(int id) => this.Contexto.ValorDiariaModificador.Where<ValorDiariaModificador>((Expression<Func<ValorDiariaModificador, bool>>)(dm => dm.IdValorDiariaMod == id)).FirstOrDefault<ValorDiariaModificador>();
    }
}
