using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ControleDiarias.Dominio
{
    //public enum StatusSolicitacao { Aberta = 0, EmAtendimento = 10, Fechada = 11 };
    //public enum TipoFuncao
    //{
    //    Coordenador_Escolar = 1, Diretor = 2, Pedagogo = 3, Professor = 4, Gestor = 5, Supervisor_Administrativo = 6, Superintendente_Regional = 7,
    //    Supervisor_Atividades_SRE = 8, Coordenador_Educacional = 9, Indefinido = 10, Aluno = 11, Administrativa = 12, Chefe_Gabinete_Governador = 13,
    //    Gerente = 14, Membro_Comissao = 17, Presidente_Comissao = 18, Subgerente = 19, Supervidor_Operacional_UC = 20, Repositorio_de_Conteudos = 21, Contas_de_Servicos = 22
    //};
    public enum Acesso { NaoDefinido = -1, Visualizar = 0, Administrador = 1, Pagamento = 2, PrestacaoConta = 3, Consulta = 4, Solicitante = 5 };
    public enum Status { EmAnalise = 1, Aprovada = 2, ComPendencia = 3, Reprovada = 4, Cancelada = 5 };
}
