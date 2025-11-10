using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;

namespace ControleDiarias.Infra
{
    public class RepositorioDeDiariaPendente
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeDiariaPendente()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(PendenciaDiaria novoRegistro)
        {
            this.Contexto.PendenciaDiaria.AddObject(novoRegistro);
        }

        public void Atualizar(PendenciaDiaria atualizaRegistro)
        {
            try
            {
                this.Contexto.PendenciaDiaria.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
                //Response.Write("<script>alert(\"" + erro.Message + "\")</script>");
            }
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();

        }

        public void Excluir(PendenciaDiaria apagarRegistro)
        {
            this.Contexto.PendenciaDiaria.DeleteObject(apagarRegistro);
        }

        public List<PendenciaDiaria> BuscaPorServidorDiaria(int idDiariaServidorDiaria)
        {
            var objeto = (from s in Contexto.PendenciaDiaria
                          where s.IdServidorDiaria == idDiariaServidorDiaria
                          select s).ToList();

            return objeto;
        }

        public PendenciaDiaria BuscaPorPendenciaSemResposta(int idDiariaServidorDiaria)
        {
            var objeto = (from s in Contexto.PendenciaDiaria
                          where (s.IdServidorDiaria == idDiariaServidorDiaria) && (s.DataResposta == null) 
                          select s).OrderBy(p => p.DataSolicitacao).FirstOrDefault();

            return objeto;
        }

        public PendenciaDiaria BuscaPorPendenciaPrestacaoContaSemResposta(int idDiariaServidorDiaria)
        {
            var objeto = (from s in Contexto.PendenciaDiaria
                          where (s.IdServidorDiaria == idDiariaServidorDiaria) && (s.DataResposta == null) && (s.idTipoPendencia == 1)
                          select s).OrderBy(p => p.DataSolicitacao).FirstOrDefault();

            return objeto;
        }

        public PendenciaDiaria BuscaServidorDiaria(int codigoServidorDiaria)
        {
            throw new NotImplementedException();
        }

        public PendenciaDiaria BuscaPendenciaDiaria(int id)
        {
            var objeto = (from t in Contexto.PendenciaDiaria
                          where t.IdPendenciaDiaria == id
                          select t).FirstOrDefault();
            return objeto;
        }

        public List<PendenciaDiaria> BuscaPorTipoPendencia(int id)
        {
            var objeto = (from t in Contexto.PendenciaDiaria
                          where t.idTipoPendencia == id
                          select t).ToList();
            return objeto;
        }
    }
}
