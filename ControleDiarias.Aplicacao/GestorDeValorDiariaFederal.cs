using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;


namespace ControleDiarias.Aplicacao
{
    public class GestorDeValorDiariaFederal
    {
        private RepositorioDeValorDiariaFederal DAL { get; set; }

        public GestorDeValorDiariaFederal()
        {
            DAL = new RepositorioDeValorDiariaFederal();
        }

        public  void Inserir(ValorDiariaFederal novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeValorDiariaFederal();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(ValorDiariaFederal atualizaRegistro)
        {

            if (DAL == null)
                DAL = new RepositorioDeValorDiariaFederal();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(ValorDiariaFederal apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeValorDiariaFederal();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdValorDiaria</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public ValorDiariaFederal BuscaValorDiariaId(int IdValorDiaria)
        {
            if (DAL == null) DAL = new RepositorioDeValorDiariaFederal();
            return DAL.BuscaValorDiariaId(IdValorDiaria);
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdCargo</param>
        /// <param name="codigoValorDiaria">Id da IdTipoDeslocamento</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        /// FOI RETIRADO A ENTRADA DE VARIAVEL DE TIPO DE DESLOCAMENTO
        public ValorDiariaFederal BuscaValorDiariaSolicitacao(int IdCargo, int IdTipoDeslocamento)
        {
            if (DAL == null) DAL = new RepositorioDeValorDiariaFederal();
            return DAL.BuscaValorDiariaSolicitacao(IdCargo, IdTipoDeslocamento);
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id Cargo.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdCargo</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiariaFederal> BuscaValorDiariaCargo(int IdCargo)
        {
            if (DAL == null) DAL = new RepositorioDeValorDiariaFederal();
            return DAL.BuscaValorDiariaCargo(IdCargo);
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id Tipo Diária.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdTipoDiaria</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiariaFederal> BuscaValorDiariaTipoDiaria(int IdTipoDiaria)
        {
            if (DAL == null) DAL = new RepositorioDeValorDiariaFederal();
            return DAL.BuscaValorDiariaTipoDiaria(IdTipoDiaria);
        }

        /// <summary>
        /// Busca do Valor da Diaria por Id Tipo Deslocamento.
        /// </summary>
        /// <param name="codigoValorDiaria">Id da IdTipoDeslocamento</param>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiariaFederal> BuscaValorDiariaTipoDeslocamento(int IdTipoDeslocamento)
        {
            if (DAL == null) DAL = new RepositorioDeValorDiariaFederal();
            return DAL.BuscaValorDiariaTipoDeslocamento(IdTipoDeslocamento);
        }

        /// <summary>
        /// Busca do Valor da Diaria.
        /// </summary>
        /// <returns>Um objeto do Tipo ValorDiaria</returns>
        public List<ValorDiariaFederal> BuscaValorDiaria()
        {
            DAL = new RepositorioDeValorDiariaFederal();
            return DAL.BuscaValorDiaria();
        }

    }
}
