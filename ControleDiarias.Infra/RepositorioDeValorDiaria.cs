using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;


namespace ControleDiarias.Infra
{
    public class RepositorioDeValorDiaria
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeValorDiaria()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(ValorDiaria novoRegistro)
        {
            this.Contexto.ValorDiaria.AddObject(novoRegistro);
        }

        public void Atualizar(ValorDiaria atualizaRegistro)
        {
            try
            {
                this.Contexto.ValorDiaria.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(ValorDiaria apagarRegistro)
        {
            this.Contexto.ValorDiaria.DeleteObject(apagarRegistro);
            Commit();
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdValorDiaria</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public ValorDiaria BuscaValorDiariaId(int IdValorDiaria)
        {
            var objeto = (from t in Contexto.ValorDiaria
                          where t.IdValorDiaria == IdValorDiaria
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdCargo</param>
        /// <param name="codigoValorDiaria">Id da IdTipoDeslocamento</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>]
        /// FOI RETIRADO A ENTRADA DE VALOR DE TIPO DE DESLOCAMENTO
        public ValorDiaria BuscaValorDiariaSolicitacao(int IdCargo, int IdTipoDeslocamento)
        {
            var objeto = (from t in Contexto.ValorDiaria
                          where t.IdCargo == IdCargo && t.IdTipoDeslocamento == IdTipoDeslocamento
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id Cargo.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdCargo</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiaria> BuscaValorDiariaCargo(int IdCargo)
        {
            var objeto = (from t in Contexto.ValorDiaria
                          where t.IdCargo == IdCargo
                          select t).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id Tipo Diaria.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdTipoDiaria</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiaria> BuscaValorDiariaTipoDiaria(int IdTipoDiaria)
        {
            var objeto = (from t in Contexto.ValorDiaria
                          where t.TipoDeslocamento.IdTipoDiaria == IdTipoDiaria
                          select t).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id Tipo Deslocamento.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdTipoDeslocamento</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiaria> BuscaValorDiariaTipoDeslocamento(int IdTipoDeslocamento)
        {
            var objeto = (from t in Contexto.ValorDiaria
                          where t.IdTipoDeslocamento == IdTipoDeslocamento
                          select t).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca do Valor da Diaria.
        /// </summary>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiaria> BuscaValorDiaria()
        {
            return this.Contexto.ValorDiaria.ToList();
        }
     }
}
