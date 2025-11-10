using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;


namespace ControleDiarias.Aplicacao
{
    public class GestorDeTipoFaq
    {
        private RepositorioDeTipoFaq DAL { get; set; }

        public GestorDeTipoFaq()
        {
            DAL = new RepositorioDeTipoFaq();
        }

        public void Inserir(TipoFaq novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoFaq();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(TipoFaq atualizaRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoFaq();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(TipoFaq apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeTipoFaq();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        public List<TipoFaq> ListarTipoFaq()
        {
            if (DAL == null) DAL = new RepositorioDeTipoFaq();
            return DAL.ListarTipoFaq();
        }
    }
}
