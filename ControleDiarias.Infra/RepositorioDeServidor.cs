using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;

namespace ControleDiarias.Infra
{
    public class RepositorioDeServidor
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeServidor()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(Servidor novoRegistro)
        {
            this.Contexto.Servidor.AddObject(novoRegistro);
            Commit();
        }

        public void Atualizar(Servidor atualizaRegistro)
        {
            try
            {
                this.Contexto.Servidor.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
   
        public void Excluir(Servidor apagarRegistro)
        {
            this.Contexto.Servidor.DeleteObject(apagarRegistro);
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// Busca de Servidor para ser utilizada nas DropDownLists
        /// <param name="nome">Nome ou Servidor</param>
        /// <returns>Uma lista de objetos do tipo Servidor</returns>
        public List<Servidor> BuscaPorNome(string nome)
        {
            var objeto = (from s in Contexto.Servidor
                          where s.Nome.ToUpper().Contains(nome.ToUpper())
                          orderby s.Nome
                          select s).ToList();

            return objeto;
        }

        /// Busca geral de Servidores
        /// <returns>Uma lista de objetos do tipo Servidor</returns>
        public List<Servidor> BuscaServidor()
        {
            var objeto = (from s in Contexto.Servidor
                          //orderby s.CPF
                          select s).ToList();
            return objeto.OrderBy(p => p.CPF).ToList();
        }

        /// Busca das Séries por Id
        /// <param name="codigoServidor">Id da Série</param>
        /// <returns>Um objeto do Tipo Servidor</returns>
        public Servidor BuscaServidor(int id)
        {
            var objeto = (from t in Contexto.Servidor
                          where t.IdServidor == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// Busca por CPF
        /// <param name="cpf">CPF do Servidor</param>
        /// <returns>Um objeto do Tipo Servidor</returns>
        public Servidor BuscaPorCPF(string cpf)
        {
            var objeto = (from t in Contexto.Servidor
                          where t.CPF == cpf
                          select t).FirstOrDefault();

            return objeto;
        }
    }
}
