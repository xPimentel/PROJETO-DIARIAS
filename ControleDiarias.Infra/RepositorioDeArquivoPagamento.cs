using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;


namespace ControleDiarias.Infra
{
    public class RepositorioDeArquivoPagamento
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeArquivoPagamento()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(ArquivoPagamento novoRegistro)
        {
            this.Contexto.ArquivoPagamento.AddObject(novoRegistro);
        }

        public void Atualizar(ArquivoPagamento atualizaRegistro)
        {
            try
            {
                this.Contexto.ArquivoPagamento.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(ArquivoPagamento apagarRegistro)
        {
            this.Contexto.ArquivoPagamento.DeleteObject(apagarRegistro);
            Commit();
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// <summary>
        /// Busca de todos os registros de Arquivo Pagamento
        /// </summary>
        /// <returns>Um objeto do Tipo ArquivoPagamento</returns>
        public List<ArquivoPagamento> BuscaArquivoPagamento()
        {
            return this.Contexto.ArquivoPagamento.ToList();
        }

        /// <summary>
        /// Busca do registro de Arquivo Pagamento por Id.
        /// </summary>
        /// <param name="codigoArquivoPagamento">Id da IdArquivoPagamento</param>
        /// <returns>Um objeto do Tipo ArquivoPagamento</returns>
        public ArquivoPagamento BuscaArquivoPagamentoId(int IdArquivo)
        {
            var objeto = (from t in Contexto.ArquivoPagamento
                          where t.IdArquivo == IdArquivo
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca do registro de Arquivo Pagamento por Id Usuario.
        /// </summary>
        /// <param name="codigoUsuario">Id da IdUsuario</param>
        /// <returns>Um objeto do Tipo ArquivoPagamento</returns>
        public ArquivoPagamento BuscaArquivoPagamentoUsuario(int IdUsuario)
        {
            var objeto = (from t in Contexto.ArquivoPagamento
                          where t.IdUsuario == IdUsuario
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca do registro de Arquivo Pagamento pelo código MD5.
        /// </summary>
        /// <param name="codigoMD5">MD5</param>
        /// <returns>Um objeto do Tipo ArquivoPagamento</returns>
        public ArquivoPagamento BuscaArquivoPagamentoMD5(string MD5)
        {
            var objeto = (from t in Contexto.ArquivoPagamento
                          where t.MD5.Equals(MD5)
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca do ultimo registro de Arquivo Pagamento cadastrado.
        /// </summary>
        /// <returns>Um objeto do Tipo ArquivoPagamento</returns>
        public ArquivoPagamento BuscaArquivoPagamentoData()
        {
            var objeto = (from t in Contexto.ArquivoPagamento
                          where t.DataCriacao == (Contexto.ArquivoPagamento.Max(t1 => t1.DataCriacao))
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca do registro de Arquivo Pagamento cadastrado por Mês, Ano e Ativo.
        /// </summary>
        /// <returns>Um objeto do Tipo ArquivoPagamento</returns>
        public ArquivoPagamento BuscaArquivoPagamentoMesAno(int mes, int ano)
        {
            var objeto = (from t in Contexto.ArquivoPagamento
                          where t.MesPeriodoDados == mes && t.AnoPeriodoDados == ano && t.Ativo == true
                          select t).FirstOrDefault();

            return objeto;
        }
     }
}
