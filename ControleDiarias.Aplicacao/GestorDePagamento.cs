using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;


namespace ControleDiarias.Aplicacao
{
    public class GestorDePagamento
    {
        private RepositorioDePagamento DAL { get; set; }

        public GestorDePagamento()
        {
            DAL = new RepositorioDePagamento();
        }

        public void Inserir(Pagamento novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDePagamento();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(Pagamento atualizaRegistro)
        {

            if (DAL == null)
                DAL = new RepositorioDePagamento();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(Pagamento apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDePagamento();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        /// Busca de todos os registros de Pagamento
        /// </summary>
        /// <returns>Um objeto do Tipo Pagamento</returns>
        public List<Pagamento> BuscaPagamento()
        {
            DAL = new RepositorioDePagamento();
            return DAL.BuscaPagamento();
        }

        /// <summary>
        /// Busca do registro de Pagamento por Id Arquivo.
        /// </summary>
        /// <param name="codigoArquivoPagamento">Id da IdArquivo</param>
        /// <returns>Um objeto do Tipo Pagamento</returns>
        public List<Pagamento> BuscaPagamentoIdArquivo(int IdArquivo)
        {
            if (DAL == null) DAL = new RepositorioDePagamento();
            return DAL.BuscaPagamentoIdArquivo(IdArquivo);
        }

        /// <summary>
        /// Busca do registro de Pagamento por Id Pagamento.
        /// </summary>
        /// <param name="codigoUsuario">Id da IdPagamento</param>
        /// <returns>Um objeto do Tipo Pagamento</returns>
        public Pagamento BuscaPagamentoIdPagamento(int IdPagamento)
        {
            if (DAL == null) DAL = new RepositorioDePagamento();
            return DAL.BuscaPagamentoIdPagamento(IdPagamento);
        }

        /// Retorna os regitros de Pagamento importados do SIGEFES que estão com o IdSolicitacao duplicado, erro ao lançar no SIGEFES
        /// <returns>Uma lista</returns>
        public List<Pagamento> BuscaPagamentoIdSolicitacaoDuplicado(int id)
        {
            if (DAL == null) DAL = new RepositorioDePagamento();
            return DAL.BuscaPagamentoIdSolicitacaoDuplicado(id);
        }

        public List<Pagamento> BuscaPagamentoSemSolicitacao()
        {
            if (this.DAL == null)
                this.DAL = new RepositorioDePagamento();
            return this.DAL.BuscaPagamentoSemSolicitacao();
        }

        public List<Pagamento> BuscaPagamentoProcessoSigefes()
        {
            if (this.DAL == null)
                this.DAL = new RepositorioDePagamento();
            return this.DAL.BuscaPagamentoProcessoSigefes();
        }
    }
}
