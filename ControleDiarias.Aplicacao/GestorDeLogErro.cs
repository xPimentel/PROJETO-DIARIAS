using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;


namespace ControleDiarias.Aplicacao
{
    public class GestorDeLogErro
    {
        private RepositorioDeLogErro DAL { get; set; }

        public GestorDeLogErro()
        {
            DAL = new RepositorioDeLogErro();
        }

        public void Inserir(LogErro novoRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeLogErro();
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(LogErro atualizaRegistro)
        {

            if (DAL == null)
                DAL = new RepositorioDeLogErro();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(LogErro apagarRegistro)
        {
            if (DAL == null) DAL = new RepositorioDeLogErro();
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }
    }
}
