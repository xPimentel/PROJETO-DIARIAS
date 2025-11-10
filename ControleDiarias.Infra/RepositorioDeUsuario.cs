using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;

namespace ControleDiarias.Infra
{
    public class RepositorioDeUsuario
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeUsuario()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(Usuario novoRegistro)
        {
            this.Contexto.Usuario.AddObject(novoRegistro);
        }

        public void Atualizar(Usuario atualizaRegistro)
        {
            try
            {
                this.Contexto.Usuario.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
                //Response.Write("<script>alert(\"" + erro.Message + "\")</script>");
            }
        }

        public void Excluir(Usuario apagarRegistro)
        {
            this.Contexto.Usuario.DeleteObject(apagarRegistro);
            Commit();
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();

        }

        /// <summary>
        /// Busca de Usuário para ser utilizada nos DropDownLists
        /// </summary>
        /// <param name="nome">Login do Usuário</param>
        /// <returns>Um objeto do tipo Usuario</returns>
        public Usuario BuscaPorNome(string nome)
        {
            var objeto = (from s in Contexto.Usuario
                          where s.Login.ToUpper() == nome.ToUpper()
                          orderby s.Login
                          select s).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca de Usuários para ser utilizada nos DropDownLists
        /// </summary>
        /// <param name="nome">Login do Usuário</param>
        /// <returns>Um objeto do tipo Usuario</returns>
        public List<Usuario> BuscaPorLogin(string login)
        {
            var objeto = (from s in Contexto.Usuario
                          where s.Login.ToUpper().Contains(login.ToUpper())
                          orderby s.Login
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Usuários por Id.
        /// </summary>
        /// <param name="id">Id do Usuário</param>
        /// <returns>Um objeto do tipo Usuario</returns>
        public Usuario BuscaPorId(int id)
        {
            var objeto = (from t in Contexto.Usuario
                          where t.IdUsuario == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos objetos Usuario
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<Usuario> BuscaUsuario()
        {
            var objeto = (from s in Contexto.Usuario
                          orderby s.Login
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Usuários Ativos para ser utilizada nos DropDownLists
        /// </summary>
        /// <param name="nome">Login do Usuário</param>
        /// <returns>Um objeto do tipo Usuario</returns>
        public List<Usuario> BuscaUsuarioAtivo(string login)
        {
            var objeto = (from s in Contexto.Usuario
                          where s.Login.ToUpper().Equals(login.ToUpper()) && s.IdSituacao == 1 // RedMine #481
                          orderby s.Login
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Usuários Ativos por Departamento
        /// </summary>
        /// <param name="dep">Departamento</param>
        /// <returns>Um objeto do tipo Usuario</returns>
        public List<Usuario> BuscaUsuarioAtivoDepartamento(string dep, int tipoacesso)
        {
            IQueryable<Usuario> objeto = Contexto.Usuario;

            objeto = objeto.Where(p => p.IdSituacao == 1);

            if (tipoacesso > 0) // Filtra o Tipo de Acesso    
                objeto = objeto.Where(p => p.IdTipoAcesso == tipoacesso);

            if (dep != null) // Fitra pelo Departamento
                objeto = objeto.Where(p => p.Departamento.Contains(dep));

            return objeto.OrderBy(p => p.Login).ToList();
        }

        /// <summary>
        /// Busca de Usuário por Tipo de Acesso
        /// </summary>
        /// <param name="codigoUsuario">Tipo de Acesso</param>
        /// <returns>Um objeto do Tipo Usuario</returns>
        public List<Usuario> BuscaUsuarioTipo(int tipo)
        {
            var objeto = (from t in Contexto.Usuario
                          where t.IdTipoAcesso == tipo
                          select t).ToList();

            return objeto;
        }

        /// <summary>
        /// criado para chamado 7031
        /// usado em filtro de cadastro de usuário
        /// </summary>
        /// <param name="txtEmailPesquisa"></param>
        /// <param name="ddlGerenciaPesquisa"></param>
        /// <param name="ddlTipoAcessoPesquisa"></param>
        /// <param name="rblSituacaoPesquisa"></param>
        /// <returns></returns>
        public List<Usuario> BuscaUsuarioFiltro(string txtEmailPesquisa, string ddlGerenciaPesquisa, string ddlTipoAcessoPesquisa, string rblSituacaoPesquisa)
        {
            IQueryable<Usuario> retorno = Contexto.Usuario;

            //filtro por Email
            if (!string.IsNullOrEmpty(txtEmailPesquisa))
            {
                retorno = retorno.Where(l => l.Login.ToUpper().Contains(txtEmailPesquisa.ToUpper()));
            }

            //filtro por Gerência
            if ((!string.IsNullOrEmpty(ddlGerenciaPesquisa)) && (!ddlGerenciaPesquisa.Equals("SELECIONE UM DEPARTAMENTO")))
            {
                retorno = retorno.Where(d => d.Departamento.Contains(ddlGerenciaPesquisa));

            }

            //filtro por Tipo de Acesso
            if ((!string.IsNullOrEmpty(ddlTipoAcessoPesquisa)) && (!ddlTipoAcessoPesquisa.Equals("0")))
            {
                int aux = int.Parse(ddlTipoAcessoPesquisa);
                retorno = retorno.Where(t => t.IdTipoAcesso.Equals(aux));
            }

            //filtro por Situação
            if (!string.IsNullOrEmpty(rblSituacaoPesquisa))
            {
                int aux = int.Parse(rblSituacaoPesquisa);
                retorno = retorno.Where(s => s.IdSituacao.Equals(aux));
            }

            return retorno.OrderBy(l => l.Login).ToList();
        }

        /// <summary>
        /// Busca de Usuário por Situação
        /// </summary>
        /// <param name="codigoUsuario">Situação</param>
        /// <returns>Um objeto do Tipo Usuario</returns>
        public List<Usuario> BuscaUsuarioSituacao(int sit)
        {
            var objeto = (from t in Contexto.Usuario
                          where t.IdSituacao == sit
                          select t).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Departamento com Usuários Ativos
        /// </summary>
        /// <param name="tipo">Tipo Acesso</param>
        /// <returns>Um objeto do tipo Usuario</returns>
        public List<Setor> BuscaDepartamento(int tipo)
        {
            var objeto = (from s in Contexto.Usuario
                          where s.IdSituacao == 1
                          select new Setor
                          {
                              Departamento = s.Departamento,
                              IdTipoAcesso = s.IdTipoAcesso
                          });

            if (tipo > 0) // Fitra pelo tipo de acesso
                objeto = objeto.Where(p => p.IdTipoAcesso == tipo);

            return objeto.Distinct().OrderBy(r => r.Departamento).ToList();
        }
    }
}
