using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ControleDiarias.Dominio
{
    public class Email
    {
        public string Assunto;
        public string Descricao;
        public string EmailDestinatario;
        public string NomeDestinatario;
        public string Servidor;
        public string EmailRemetente;
        public string NomeRemetente;
        public string DataRegistro;
        public string Processo;
    }

    public class RelatorioDiaria
    {
        public int IdSolicitacao
        {
            get;
            set;
        }
        public string DepartamentoSolicitante
        {
            get;
            set;
        }
        public string NomeSolicitante
        {
            get;
            set;
        }
        public string EmailSolicitante
        {
            get;
            set;
        }
        public string NomeServidor
        {
            get;
            set;
        }
        public string MatriculaServidor
        {
            get;
            set;
        }
        public string CargoServidor
        {
            get;
            set;
        }
        public string CPFServidor
        {
            get;
            set;
        }
        public string EmailServidor
        {
            get;
            set;
        }
        public string BancoServidor
        {
            get;
            set;
        }
        public string Destino
        {
            get;
            set;
        }
        public DateTime DataViagem
        {
            get;
            set;
        }
        public DateTime DataChegada
        {
            get;
            set;
        }
        public string HoraViagem
        {
            get;
            set;
        }
        public string HoraChegada
        {
            get;
            set;
        }
        public string Subsecretaria
        {
            get;
            set;
        }
        public string Qtd
        {
            get;
            set;
        }
        public string Valor
        {
            get;
            set;
        }
        public string Motivo
        {
            get;
            set;
        }
        public Nullable<DateTime> DataAtualizacao
        {
            get;
            set;
        }
    }

    public partial class RelatorioPagamento
    {
        public virtual int IdPagamento
        {
            get;
            set;
        }
        public virtual int IdArquivo
        {
            get;
            set;
        }
        public virtual int IdSolicitacao
        {
            get;
            set;
        }
        public virtual string NomeSolicitante
        {
            get;
            set;
        }
        public virtual string DepartSolicitante
        {
            get;
            set;
        }
        public virtual Nullable<int> IdTipoDiaria
        {
            get;
            set;
        }
        public virtual string Processo
        {
            get;
            set;
        }
        public virtual Nullable<int> IdServidor
        {
            get;
            set;
        }
        public virtual string CPF
        {
            get;
            set;
        }
        public virtual string Favorecido
        {
            get;
            set;
        }
        public virtual string CPFFavorecido
        {
            get;
            set;
        }
        public virtual string BancoServidor
        {
            get;
            set;
        }
        public virtual string Destino
        {
            get;
            set;
        }
        public virtual string Motivo
        {
            get;
            set;
        }
        public virtual string OBSNota
        {
            get;
            set;
        }
        public virtual Nullable<System.DateTime> DataViagem
        {
            get;
            set;
        }
        public virtual Nullable<System.DateTime> DataChegada
        {
            get;
            set;
        }
        public virtual string HoraViagem
        {
            get;
            set;
        }
        public virtual string HoraChegada
        {
            get;
            set;
        }
        public virtual decimal Classificacao
        {
            get;
            set;
        }
        public virtual string NumeroEmpenho
        {
            get;
            set;
        }
        public virtual string NumeroLiquidacao
        {
            get;
            set;
        }
        public virtual string NumeroOB
        {
            get;
            set;
        }
        public virtual System.DateTime DataEmissao
        {
            get;
            set;
        }
        public virtual double Valor
        {
            get;
            set;
        }
        public virtual int AnoPeriodoDados
        {
            get;
            set;
        }
        public virtual int MesPeriodoDados
        {
            get;
            set;
        }
    }

    public class DadosPagamento
    {
        public int IdSolicitacao
        {
            get;
            set;
        }
        public string CPF
        {
            get;
            set;
        }
        public string Favorecido
        {
            get;
            set;
        }
        public int Classificacao
        {
            get;
            set;
        }
        public string NumeroEmpenho
        {
            get;
            set;
        }
        public string NumeroLiquidacao
        {
            get;
            set;
        }
        public string NumeroOB
        {
            get;
            set;
        }
        public string Processo
        {
            get;
            set;
        }
        public string OBSNota
        {
            get;
            set;
        }
        public DateTime DataEmissao
        {
            get;
            set;
        }
        public double Valor
        {
            get;
            set;
        }
    }

    public class InfoArquivo
    {
        public string NomeArquivo
        {
            get;
            set;
        }
        public string DescPeriodo
        {
            get;
            set;
        }
        public string Gerador
        {
            get;
            set;
        }
        public string MD5
        {
            get;
            set;
        }
        public int QtdRegistro
        {
            get;
            set;
        }
        public int Mes
        {
            get;
            set;
        }
        public int Ano
        {
            get;
            set;
        }
        public double ValorTotal
        {
            get;
            set;
        }
        public DateTime DataEmissao
        {
            get;
            set;
        }
    }

    public class ListaItem
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int IdServidor { get; set; }
    }

    public class ListaSolicitacaoServidor
    {
        public string Processo { get; set; }
        public int IdServidor { get; set; }
        public string Nome { get; set; }
        public string CPF { get; set; }
        public string Email { get; set; }
        public string Cargo { get; set; }
        public string Setor { get; set; }
        public string Orgao { get; set; }
    }

    public class Setor
    {
        public string Departamento { get; set; }
        public int IdTipoAcesso { get; set; }
    }

    public class RegistroSolicitacao
    {
        public string Registro
        {
            get;
            set;
        }
        public string DataViagem
        {
            get;
            set;
        }
        public string DataChegada
        {
            get;
            set;
        }
        public string DataAtualizacao
        {
            get;
            set;
        }
        public string DataCriacao
        {
            get;
            set;
        }
    }

    public class RelatorioCentroCusto
    {
        public int ckEscolaViva;

        public int IdRateio { get; set; }
        public double Valor { get; set; }
        public int IdCentroCusto { get; set; }
        public int IdSolicitacao { get; set; }
        public int SREId { get; set; }
        public string SRE { get; set; }
        public string Nome { get; set; }
        public DateTime DataViagem { get; set; }
        public DateTime DataRetorno { get; set; }
        public string Processo { get; set; }
        public string Servidor { get; set; }
        public string Destino { get; set; }
    }

    public enum TpModificador
    {
        Nenhum = 0,
        Fixo = 10, // 0x0000000A
        Acrescimo = 20, // 0x00000014
        Percentual = 30, // 0x0000001E
    }

    public enum TpDiaria
    {
        Nenhum,
        DentroDoEstado,
        ParaOutroEstado,
        ParaExterior,
        NaoIdentificado,
        GovernoFederal,
    }
}
