using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;


namespace ControleDiarias.Infra
{
    public class RepositorioDeValorDiariaFederal
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeValorDiariaFederal()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(ValorDiariaFederal novoRegistro)
        {
            this.Contexto.ValorDiariaFederal.AddObject(novoRegistro);
        }

        public void Atualizar(ValorDiariaFederal atualizaRegistro)
        {
            try
            {
                this.Contexto.ValorDiariaFederal.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(ValorDiariaFederal apagarRegistro)
        {
            this.Contexto.ValorDiariaFederal.DeleteObject(apagarRegistro);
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
        public ValorDiariaFederal BuscaValorDiariaId(int IdValorDiaria)
        {
            var objeto = (from t in Contexto.ValorDiariaFederal
                          where t.IdValorDiariaFederal == IdValorDiaria
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id.
        /// </summary>
        /// <param name="codigoValorDiariaFederal">Id da IdCargo</param>
        /// <param name="codigoValorDiariaFederal">Id da IdTipoDeslocamento</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>]
        /// FOI RETIRADO A ENTRADA DE VALOR DE TIPO DE DESLOCAMENTO
        public ValorDiariaFederal BuscaValorDiariaSolicitacao(int IdCargo, int IdTipoDeslocamento)
        {
            var objeto = (from t in Contexto.ValorDiariaFederal
                          where t.IdCargo == IdCargo && t.IdTipoDeslocamento == IdTipoDeslocamento
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id Cargo.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdCargo</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiariaFederal> BuscaValorDiariaCargo(int IdCargo)
        {
            var objeto = (from t in Contexto.ValorDiariaFederal
                          where t.IdCargo == IdCargo
                          select t).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id Tipo Diaria.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdTipoDiaria</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiariaFederal> BuscaValorDiariaTipoDiaria(int IdTipoDiaria)
        {
            var objeto = (from t in Contexto.ValorDiariaFederal
                          where t.TipoDeslocamento.IdTipoDiaria == IdTipoDiaria
                          select t).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id Tipo Deslocamento.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdTipoDeslocamento</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiariaFederal> BuscaValorDiariaTipoDeslocamento(int IdTipoDeslocamento)
        {
            var objeto = (from t in Contexto.ValorDiariaFederal
                          where t.IdTipoDeslocamento == IdTipoDeslocamento
                          select t).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca do Valor da Diaria.
        /// </summary>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiariaFederal> BuscaValorDiaria()
        {
            return this.Contexto.ValorDiariaFederal.ToList();
        }
     }
}
