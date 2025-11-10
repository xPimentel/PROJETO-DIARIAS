using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;


namespace ControleDiarias.Infra
{
    public class RepositorioDeLogErro
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeLogErro()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(LogErro novoRegistro)
        {
            this.Contexto.LogErro.AddObject(novoRegistro);
        }

        public void Atualizar(LogErro atualizaRegistro)
        {
            try
            {
                this.Contexto.LogErro.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(LogErro apagarRegistro)
        {
            this.Contexto.LogErro.DeleteObject(apagarRegistro);
            Commit();
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }
    }
}
