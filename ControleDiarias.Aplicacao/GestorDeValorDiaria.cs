using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;


namespace ControleDiarias.Aplicacao
{
    public class GestorDeValorDiaria
    {
        private RepositorioDeValorDiaria DAL { get; set; }

        public GestorDeValorDiaria()
        {
            DAL = new RepositorioDeValorDiaria();
        }

        public  void Inserir(ValorDiaria novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeValorDiaria();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(ValorDiaria atualizaRegistro)
        {

            if (DAL == null)
                DAL = new RepositorioDeValorDiaria();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(ValorDiaria apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeValorDiaria();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdValorDiaria</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public ValorDiaria BuscaValorDiariaId(int IdValorDiaria)
        {
            if (DAL == null) DAL = new RepositorioDeValorDiaria();
            return DAL.BuscaValorDiariaId(IdValorDiaria);
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdCargo</param>
        /// <param name="codigoValorDiaria">Id da IdTipoDeslocamento</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        /// FOI RETIRADO A ENTRADA DE VARIAVEL DE TIPO DE DESLOCAMENTO
        public ValorDiaria BuscaValorDiariaSolicitacao(int IdCargo, int IdTipoDeslocamento)
        {
            if (DAL == null) DAL = new RepositorioDeValorDiaria();
            return DAL.BuscaValorDiariaSolicitacao(IdCargo, IdTipoDeslocamento);
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id Cargo.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdCargo</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiaria> BuscaValorDiariaCargo(int IdCargo)
        {
            if (DAL == null) DAL = new RepositorioDeValorDiaria();
            return DAL.BuscaValorDiariaCargo(IdCargo);
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id Tipo Diária.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdTipoDiaria</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiaria> BuscaValorDiariaTipoDiaria(int IdTipoDiaria)
        {
            if (DAL == null) DAL = new RepositorioDeValorDiaria();
            return DAL.BuscaValorDiariaTipoDiaria(IdTipoDiaria);
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id Tipo Deslocamento.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdTipoDeslocamento</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiaria> BuscaValorDiariaTipoDeslocamento(int IdTipoDeslocamento)
        {
            if (DAL == null) DAL = new RepositorioDeValorDiaria();
            return DAL.BuscaValorDiariaTipoDeslocamento(IdTipoDeslocamento);
        }

        /// <summary>
        /// Busca do Valor da Diaria.
        /// </summary>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiaria> BuscaValorDiaria()
        {
            DAL = new RepositorioDeValorDiaria();
            return DAL.BuscaValorDiaria();
        }

    }
}
