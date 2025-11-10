using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;
using System.Data;
using System.Data.SqlClient;

namespace ControleDiarias.Infra
{
    public class RepositorioDeNoticiaUsuario
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeNoticiaUsuario()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(NoticiaUsuario novoRegistro)
        {
            //this.Contexto.NoticiaUsuario.AddObject(novoRegistro);

            using (var contexto = new ControleDiarias_Entities())
            {
                StringBuilder sql = new StringBuilder();
                sql.Append("INSERT INTO NoticiaUsuario (IdNoticia, IdUsuario, DataLeitura) ");
                sql.Append("VALUES (@IdNoticia, @IdUsuario, @DataLeitura);");

                var @params = new[]{
                    new SqlParameter("IdNoticia", novoRegistro.IdNoticia),
                    new SqlParameter("IdUsuario", novoRegistro.IdUsuario),
                    new SqlParameter("DataLeitura", novoRegistro.DataLeitura)
                };

                // Executar
                contexto.ExecuteStoreQuery<object>(sql.ToString(), @params);
            }
        }

        public void Atualizar(NoticiaUsuario atualizaRegistro)
        {
            try
            {
                this.Contexto.NoticiaUsuario.ApplyCurrentValues(atualizaRegistro);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir(NoticiaUsuario apagarRegistro)
        {
            this.Contexto.NoticiaUsuario.DeleteObject(apagarRegistro);
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// <summary>
        /// Busca de Notícia por Id.
        /// </summary>
        /// <param name="id">Id de Notícia</param>
        /// <returns>Um objeto do tipo Notícia</returns>
        public NoticiaUsuario BuscaPorId(int id)
        {
            var objeto = (from t in Contexto.NoticiaUsuario
                          where t.IdNoticiaUsuario == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Lista as Notícias Lidas pelo Usuario
        /// </summary>
        /// <param name="idUsuario">Status</param>
        /// <returns>Lista de Notícias Lidas pelo Usuario</returns>
        public List<NoticiaUsuario> BuscarNoticiasLidasPeloUsuario(long idUsuario)
        {
            var objeto = (from s in Contexto.NoticiaUsuario
                          where s.IdUsuario == idUsuario
                          select s).ToList();

            return objeto;
        }
    }
}
