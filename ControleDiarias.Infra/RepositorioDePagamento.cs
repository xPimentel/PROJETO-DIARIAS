using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using ControleDiarias.Dominio;


namespace ControleDiarias.Infra
{
    public class RepositorioDePagamento
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDePagamento() => this.Contexto = new ControleDiarias_Entities();

        public void Inserir(Pagamento novoRegistro) => this.Contexto.Pagamento.AddObject(novoRegistro);

        public void Atualizar(Pagamento atualizaRegistro)
        {
            try
            {
                this.Contexto.Pagamento.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Excluir(Pagamento apagarRegistro)
        {
            this.Contexto.Pagamento.DeleteObject(apagarRegistro);
            this.Commit();
        }

        public void Commit() => this.Contexto.SaveChanges();

        public List<Pagamento> BuscaPagamento() => this.Contexto.Pagamento.ToList<Pagamento>();

        public List<Pagamento> BuscaPagamentoIdArquivo(int IdArquivo) => this.Contexto.Pagamento.Where<Pagamento>((Expression<Func<Pagamento, bool>>)(t => t.IdArquivo == IdArquivo)).ToList<Pagamento>();

        public Pagamento BuscaPagamentoIdPagamento(int IdPagamento) => this.Contexto.Pagamento.Where<Pagamento>((Expression<Func<Pagamento, bool>>)(t => t.IdPagamento == IdPagamento)).FirstOrDefault<Pagamento>();

        public List<Pagamento> BuscaPagamentoIdSolicitacaoDuplicado(int id) => id > 0 ? this.Contexto.sp_PagamentoIdSolicitacaoDuplicado().Where<Pagamento>((Func<Pagamento, bool>)(s => s.IdPagamento == id)).ToList<Pagamento>() : this.Contexto.sp_PagamentoIdSolicitacaoDuplicado().Select<Pagamento, Pagamento>((Func<Pagamento, Pagamento>)(s => s)).ToList<Pagamento>();

        public List<Pagamento> BuscaPagamentoSemSolicitacao() => this.Contexto.sp_PagamentoSemSolicitacao().Select<Pagamento, Pagamento>((Func<Pagamento, Pagamento>)(s => s)).ToList<Pagamento>();

        public List<Pagamento> BuscaPagamentoProcessoSigefes() => this.Contexto.Pagamento.Select<Pagamento, Pagamento>((Expression<Func<Pagamento, Pagamento>>)(s => s)).Where<Pagamento>((Expression<Func<Pagamento, bool>>)(r => r.Processo.Length > 12)).ToList<Pagamento>();
    }
}
