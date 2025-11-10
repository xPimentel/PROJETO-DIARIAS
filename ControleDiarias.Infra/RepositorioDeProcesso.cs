using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ControleDiarias.Dominio;

namespace ControleDiarias.Infra
{
    public class RepositorioDeProcesso
    {
        private ControleDiarias_Entities Contexto { get; set; }

        public RepositorioDeProcesso()
        {
            this.Contexto = new ControleDiarias_Entities();
        }

        public void Inserir(Diaria novoRegistro)
        {
            try
            {
                Contexto.Diaria.AddObject(novoRegistro);

            }
            catch (ArgumentException erro)
            {
                throw erro;
            }
        }

        public void Atualizar(Diaria atualizaRegistro)
        {
            try
            {
                this.Contexto.Diaria.ApplyCurrentValues(atualizaRegistro);
            }
            catch (ArgumentException erro)
            {
                throw erro;
            }
        }

        public void Excluir(Diaria apagarRegistro)
        {
            this.Contexto.Diaria.DeleteObject(apagarRegistro);
        }

        public void Commit()
        {
            this.Contexto.SaveChanges();
        }

        /// <summary>
        /// Busca de Processo de Diárias para ser utilizada nas DropDownLists
        /// </summary>
        /// <param name="idGerencia">Id da Gerência</param>
        /// <returns>Uma lista de objetos do tipo Diaria</returns>
        public List<Diaria> BuscaPorGerencia(int idGerencia)
        {
            var objeto = (from s in Contexto.Diaria
                          where s.IdGerencia == idGerencia
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Processo de Diárias para ser utilizada nas DropDownLists
        /// </summary>
        /// <param name="idServidor">Id do Tipo de Diária</param>
        /// <returns>Uma lista de objetos do tipo Diaria</returns>
        public List<Diaria> BuscaPorTipoDiaria(int idTipoDiaria)
        {
            var objeto = (from s in Contexto.Diaria
                          where s.IdTipoDiaria == idTipoDiaria
                          select s).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Processo de Diárias para ser utilizada nas DropDownLists
        /// </summary>
        /// <param name="idServidor">Id do Servidor</param>
        /// <returns>Uma lista de objetos do tipo Diaria</returns>
        public List<Diaria> BuscaPorServidor(int idServidor)
        {
            var objeto = (from d in Contexto.Diaria
                          join s in Contexto.ServidorDiaria on d.IdDiaria equals s.IdDiaria
                          where s.IdServidor == idServidor
                          select d).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca geral para ser utilizada na busca de Processo de Diárias
        /// </summary>
        /// <returns>Uma lista de objetos</returns>
        public List<Diaria> BuscaDiarias()
        {
            return this.Contexto.Diaria.ToList();
        }

        /// <summary>
        /// Busca de Processo de Diárias por período
        /// </summary>
        /// <param name="viagem"></param>
        /// <param name="retorno"></param>
        /// <returns>Um lista contendo objetos do tipo Diaria</returns>
        public List<Diaria> BuscaPorDatas(DateTime viagem, DateTime retorno)
        {
            IQueryable<Diaria> objeto = Contexto.Diaria;
            if (viagem != DateTime.MinValue)
                objeto = objeto.Where(p => p.DataViagem == viagem);
            if (retorno != DateTime.MinValue)
                objeto = objeto.Where(p => p.DataRetorno == retorno);

            return objeto.ToList();
        }

        /// <summary>
        /// Busca de Processo de Diária pelo número do Processo.
        /// </summary>
        /// <param name="processo">Nº do Processo</param>
        /// <returns>Um objeto do tipo Diaria</returns>
        public List<Diaria> BuscaPorProcesso(string processo)
        {
            var objeto = (from t in Contexto.Diaria
                          where t.Processo.Contains(processo)
                          select t).ToList();

            return objeto;
        }

        /// <summary>
        /// Busca de Processo de Diárias por Id.
        /// </summary>
        /// <param name="id">Id do Processo</param>
        /// <returns>Um objeto do tipo Diaria</returns>
        public Diaria BuscaPorId(int id)
        {
            var objeto = (from t in Contexto.Diaria
                          where t.IdDiaria == id
                          select t).FirstOrDefault();

            return objeto;
        }

        /// <summary>
        /// Busca de todos os Processo de Diárias para ser utilizada nas DropDownLists
        /// </summary>
        /// <returns>Uma lista de objetos do tipo Diaria</returns>
        public List<Diaria> ListAll()
        {
            var objeto = (from d in Contexto.Diaria
                          join s in Contexto.ServidorDiaria on d.IdDiaria equals s.IdDiaria
                          select d).ToList();

            return objeto;
        }
    }
}
