using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Infra;
using ControleDiarias.Dominio;

namespace ControleDiarias.Aplicacao
{
    public class GestorDeUsuario
    {
        private RepositorioDeUsuario DAL { get; set; }

        public GestorDeUsuario()
        {
            DAL = new RepositorioDeUsuario();
        }

        public void Inserir(Usuario novoRegistro)
        {
            DAL.Inserir(novoRegistro);
            DAL.Commit();
        }

        public void Atualizar(Usuario atualizaRegistro)
        {
            if (DAL == null)
                DAL = new RepositorioDeUsuario();

            DAL.Atualizar(atualizaRegistro);
            DAL.Commit();
        }

        public void Excluir(Usuario apagarRegistro)
        {
            DAL.Excluir(apagarRegistro);
            DAL.Commit();
        }

        /// <summary>
        /// Busca de Usuário para ser utilizada nos DropDownLists
        /// </summary>
        /// <param name="login">Login do Usuário</param>
        /// <returns>Uma lista de objetos do tipo Usuario</returns>
        public Usuario BuscaUsuarioPorNome(string nome)
        {
            // Seleciona o Usuários:
            DAL = new RepositorioDeUsuario();
            return DAL.BuscaPorNome(nome);
        }

        /// <summary>
        /// Busca dos Usuários por Id
        /// </summary>
        /// <param name="codigoUsuario">Id do Usuário</param>
        /// <returns>Um objeto do Tipo Usuario</returns>
        public Usuario BuscaUsuario(int id)
        {
            return DAL.BuscaPorId(id);
        }

        /// <summary>
        /// Busca de Usuário para ser utilizada nos DropDownLists
        /// </summary>
        /// <param name="login">Login do Usuário</param>
        /// <returns>Uma lista de objetos do tipo Usuario</returns>
        public List<Usuario> BuscaUsuario(string login)
        {
            // Seleciona o Usuário:
            DAL = new RepositorioDeUsuario();
            return DAL.BuscaPorLogin(login);
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca dos objetos
        /// </summary>
        /// <returns>Uma lista de objetos do tipo Usuario</returns>
        public List<Usuario> BuscaUsuario()
        {
            DAL = new RepositorioDeUsuario();
            return DAL.BuscaUsuario();
        }

        /// <summary>
        /// Busca de usuarios ativos para ser utilizada na busca dos objetos
        /// </summary>
        /// <param name="login">Login do Usuário</param>
        /// <returns>Uma lista de objetos do tipo Usuario</returns>
        public List<Usuario> BuscaUsuarioAtivo(string login)
        {
            // Seleciona o Usuário:
            DAL = new RepositorioDeUsuario();
            return DAL.BuscaUsuarioAtivo(login);
        }

        /// <summary>
        /// Busca de Usuários Ativos por Departamento
        /// </summary>
        /// <param name="dep">Departamento</param>
        /// <returns>Um objeto do tipo Usuario</returns>
        public List<Usuario> BuscaUsuarioAtivoDepartamento(string dep, int tipoacesso)
        {
            DAL = new RepositorioDeUsuario();
            return DAL.BuscaUsuarioAtivoDepartamento(dep, tipoacesso);
        }

        /// <summary>
        /// Busca de Usuário por Tipo de Acesso
        /// </summary>
        /// <param name="codigoUsuario">Tipo de Acesso</param>
        /// <returns>Um objeto do Tipo Usuario</returns>
        public List<Usuario> BuscaUsuarioTipo(int tipo)
        {
            DAL = new RepositorioDeUsuario();
            return DAL.BuscaUsuarioTipo(tipo);
        }

        /// <summary>
        /// Busca de Usuário por Situação
        /// </summary>
        /// <param name="codigoUsuario">Situação</param>
        /// <returns>Um objeto do Tipo Usuario</returns>
        public List<Usuario> BuscaUsuarioSituacao(int sit)
        {
            DAL = new RepositorioDeUsuario();
            return DAL.BuscaUsuarioSituacao(sit);
        }

        /// <summary>
        /// Busca de Departamento com Usuários Ativos
        /// </summary>
        /// <param name="tipo">Tipo Acesso</param>
        /// <returns>Um objeto do tipo Usuario</returns>
        public List<Setor> BuscaDepartamento(int tipo)
        {
            DAL = new RepositorioDeUsuario();
            return DAL.BuscaDepartamento(tipo);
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
            DAL = new RepositorioDeUsuario();
            return DAL.BuscaUsuarioFiltro(txtEmailPesquisa, ddlGerenciaPesquisa, ddlTipoAcessoPesquisa, rblSituacaoPesquisa);            
        }
    }
}
