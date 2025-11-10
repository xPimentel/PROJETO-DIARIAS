using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;


namespace ControleDiarias.Aplicacao
{
    public class GestorDeArquivoPagamento
    {
        private RepositorioDeArquivoPagamento DAL { get; set; }

        public GestorDeArquivoPagamento()
        {
            DAL = new RepositorioDeArquivoPagamento();
        }

        public void Inserir(ArquivoPagamento novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeArquivoPagamento();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Inserir(ArquivoPagamento novoRegistro, List<Pagamento> listaPagamento)
        {
            if (DAL == null) DAL = new RepositorioDeArquivoPagamento();

            foreach (var item in listaPagamento)
            {
                novoRegistro.Pagamento.Add(item);
            }
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(ArquivoPagamento atualizaRegistro)
        {

            if (DAL == null)
                DAL = new RepositorioDeArquivoPagamento();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(ArquivoPagamento apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeArquivoPagamento();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        /// Busca de todos os registros de Arquivo Pagamento
        /// </summary>
        /// <returns>Um objeto do Tipo ArquivoPagamento</returns>
        public List<ArquivoPagamento> BuscaArquivoPagamento()
        {
            DAL = new RepositorioDeArquivoPagamento();
            return DAL.BuscaArquivoPagamento();
        }

        /// <summary>
        /// Busca do registro de Arquivo Pagamento por Id.
        /// </summary>
        /// <param name="codigoArquivoPagamento">Id da IdArquivoPagamento</param>
        /// <returns>Um objeto do Tipo ArquivoPagamento</returns>
        public ArquivoPagamento BuscaArquivoPagamentoId(int IdArquivo)
        {
            if (DAL == null) DAL = new RepositorioDeArquivoPagamento();
            return DAL.BuscaArquivoPagamentoId(IdArquivo);
        }

        /// <summary>
        /// Busca do registro de Arquivo Pagamento por Id Usuario.
        /// </summary>
        /// <param name="codigoUsuario">Id da IdUsuario</param>
        /// <returns>Um objeto do Tipo ArquivoPagamento</returns>
        public ArquivoPagamento BuscaArquivoPagamentoUsuario(int IdUsuario)
        {
            if (DAL == null) DAL = new RepositorioDeArquivoPagamento();
            return DAL.BuscaArquivoPagamentoUsuario(IdUsuario);
        }

        /// <summary>
        /// Busca do registro de Arquivo Pagamento pelo código MD5.
        /// </summary>
        /// <param name="codigoMD5">MD5</param>
        /// <returns>Um objeto do Tipo ArquivoPagamento</returns>
        public ArquivoPagamento BuscaArquivoPagamentoMD5(string MD5)
        {
            if (DAL == null) DAL = new RepositorioDeArquivoPagamento();
            return DAL.BuscaArquivoPagamentoMD5(MD5);
        }

        /// <summary>
        /// Busca do ultimo registro de Arquivo Pagamento cadastrado.
        /// </summary>
        /// <returns>Um objeto do Tipo ArquivoPagamento</returns>
        public ArquivoPagamento BuscaArquivoPagamentoData()
        {
            if (DAL == null) DAL = new RepositorioDeArquivoPagamento();
            return DAL.BuscaArquivoPagamentoData();
        }

        /// <summary>
        /// Busca do registro de Arquivo Pagamento cadastrado por Mês, Ano e Ativo.
        /// </summary>
        /// <returns>Um objeto do Tipo ArquivoPagamento</returns>
        public ArquivoPagamento BuscaArquivoPagamentoMesAno(int mes, int ano)
        {
            if (DAL == null) DAL = new RepositorioDeArquivoPagamento();
            return DAL.BuscaArquivoPagamentoMesAno(mes, ano);
        }


    }
}
