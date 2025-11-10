using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using ControleDiarias.Dominio;
using ControleDiarias.Aplicacao;
using System.Text;
using System.Security.Cryptography;
using System.Data.OleDb;
using ControleDiarias.UserControl;

namespace ControleDiarias.View.Cadastro
{

    /// <summary>
    /// Tela responsável por Cadastrar, Editar e Excluir uma Gerência.
    /// </summary>
    public partial class CadastrarArquivoPagamento : System.Web.UI.Page
    {
        #region Estados

        private void LimparMensagemDeErro()
        {
            if (_status_atual == StatusTela.ERRO)
                _status_atual = _status_anterior;
            if (_status_atual != StatusTela.SUCESSO)
                Master.CleanMensagemHtml();
        }

        private void MostrarMensagemDeSucesso(string mensagem_sucesso)
        {
            _status_anterior = _status_atual;
            _status_atual = StatusTela.SUCESSO;
            Master.ShowMensagemHtml(mensagem_sucesso, TipoMensagem.msgOK);
        }

        private void MostrarMensagemDeErro(string mensagem_erro)
        {
            _status_anterior = _status_atual;
            _status_atual = StatusTela.ERRO;
            Master.ShowMensagemHtml(mensagem_erro, TipoMensagem.msgErro);
        }

        private void MostrarMensagemDeAlerta(string mensagem_alerta)
        {
            _status_anterior = _status_atual;
            _status_atual = StatusTela.ERRO;
            Master.ShowMensagemHtml(mensagem_alerta, TipoMensagem.msgAlerta);
        }

        public StatusTela StatusAtualDaTela
        {
            get
            {
                return _status_atual;
            }

            set
            {
                switch (_status_atual = value)
                {
                    case StatusTela.TL_BUSCA:
                        //Pesquisa de Gerências:
                        pnlPesquisa.Visible = true;
                        //pnlListagem.Visible = false;
                        pnlCadastro.Visible = false;
                        CarregarTelaDeBusca();
                        break;
                    //case StatusTela.TL_NAVEGACAO:
                    //    //Lista de Gerências:
                    //    pnlPesquisa.Visible = false;
                    //    pnlListagem.Visible = true;
                    //    pnlCadastro.Visible = false;
                    //    CarregarTelaDeListagem();
                    //    break;
                    case StatusTela.TL_INSERCAO:
                    case StatusTela.TL_EDICAO:
                        //Cadastro e Edição de Gerência:
                        pnlPesquisa.Visible = false;
                        // pnlListagem.Visible = false;
                        pnlCadastro.Visible = true;
                        CarregarTelaCadastrarEditar();
                        break;
                }
            }
        }

        #endregion

        #region Dados na Memória

        private StatusTela _status_atual
        {
            get
            {
                return ViewState["_status_atual"] == null ? StatusTela.TL_INDEFINIDA : (StatusTela)ViewState["_status_atual"];
            }
            set
            {
                ViewState["_status_atual"] = value;
            }
        }

        private StatusTela _status_anterior
        {
            get
            {
                return ViewState["_status_anterior"] == null ? StatusTela.TL_INDEFINIDA : (StatusTela)ViewState["_status_anterior"];
            }
            set
            {
                ViewState["_status_anterior"] = value;
            }
        }

        private List<Pagamento> listaPagamento
        {
            get
            {
                return (List<Pagamento>)Session["listaPagamento"];
            }
            set
            {
                Session["listaPagamento"] = value;
            }
        }

        static InfoArquivo itemArquivo = new InfoArquivo();

        #endregion

        #region PageLoad

        protected void Page_Load(object sender, EventArgs e)
        {
            //Verifica se a sessão expirou
            if ((string)Session["nomeUsuario"] == null)
            {
                Session["nomeUsuario"] = "Usuário";
                Response.Redirect("~/Login.aspx");
            }

            //Verifica se leu todas as noticias
            if (!Master.LeuTodasNoticias)
            {
                Response.Redirect("~/Default.aspx");
            }

            if (!IsPostBack)
            {
                StatusAtualDaTela = StatusTela.TL_BUSCA;
                listaPagamento = null;
            }
        }

        #endregion

        #region Tela de Busca de Arquivo de Pagamento

        private void LimparCadastro()
        {
            //lblIdGerencia.Text = string.Empty;
            txtInformcoesArquivo.Text = string.Empty;
            txtDataCarga.Text = string.Empty;
            txtUsuario.Text = string.Empty;
            btnInserir.Visible = true;
        }

        protected void btnInserir_Click(object sender, EventArgs e)
        {
            _status_anterior = StatusAtualDaTela;
            StatusAtualDaTela = StatusTela.TL_INSERCAO;
        }

        private void CarregarTelaDeBusca()
        {
            LimparMensagemDeErro();
            LimparCadastro();

            GestorDeArquivoPagamento GestorDeArquivoPagamento = new GestorDeArquivoPagamento();
            var arquivo = GestorDeArquivoPagamento.BuscaArquivoPagamentoData();
            txtUsuario.Text = arquivo == null ? "" : arquivo.Usuario.Nome.ToString();
            txtInformcoesArquivo.Text = arquivo == null ? "" : arquivo.InfoPeriodoDados.ToString().Replace("  ", " ").Replace(" / ", "/") + " " + arquivo.GeradorArquivo.ToString() + " - QTD REGISTROS: " + arquivo.QtdRegistro + " - VALOR TOTAL: " + arquivo.ValorTotalArquivo;
            txtDataCarga.Text = arquivo == null ? "" : arquivo.DataCriacao.ToString();
            lblTitulo.Text = "Arquivo de Pagamento";
        }

        #endregion

        #region Tela para Cadastrar Arquivo de Pagamento

        /// <summary>
        /// Gera o MD5 de um arquivo
        /// </summary>
        /// <param name="arquivo">O caminho do arquivo para gerar o MD5</param>
        /// <returns>MD5</returns>
        private string gerarMD5Arquivo(Stream arquivo)
        {
            try
            {
                using (var md5 = MD5.Create())
                    return BitConverter.ToString(md5.ComputeHash(arquivo)).Replace("-", "").ToLower();
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
                return null;
            }
        }

        private void CarregarArquivo(string tipoArquivo, string localArquivo, Stream updArq)
        {
            string stringConexao = "";

            switch (tipoArquivo.ToLower())
            {
                //case ".txt":
                //    LerArquivoTxt(localArquivo);
                //    break;

                case ".xls":
                    stringConexao = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + localArquivo + ";Extended Properties=\"Excel 8.0;HDR=NO;IMEX=1\""; // HDR = NO não há cabeçalho
                    LerArquivoExcel(stringConexao, localArquivo);
                    break;

                case ".xlsx":
                    stringConexao = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + localArquivo + ";Extended Properties=\"Excel 12.0;HDR=NO;IMEX=1\""; // HDR = NO não há cabeçalho
                    LerArquivoExcel(stringConexao, localArquivo);
                    break;
            }
        }

        private void LerArquivoTxt(string arquivo)
        {
            //System.Text.Encoding.Default, true)
            //System.Text.Encoding.UTF8, false)
            //System.Text.Encoding.UTF8, true)
            //System.Text.Encoding.GetEncoding("ISO-8859-1")
            //System.Text.Encoding.ASCII)

            using (StreamReader sr = new StreamReader(arquivo, System.Text.Encoding.GetEncoding("ISO-8859-1")))
            {
                //DadosPagamento itemPagamento = new DadosPagamento();

                //Ler linhas do arquivo:
                while (!sr.EndOfStream)
                {
                    //string linha = sr.ReadLine();
                    //itemPagamento.CPF = linha.Split(';')[0];
                    //itemPagamento.Favorecido = linha.Split(';')[1];
                    //itemPagamento.Classificacao = int.Parse(linha.Split(';')[2]);
                    //itemPagamento.NumeroEmpenho = linha.Split(';')[3];
                    //itemPagamento.NumeroLiquidacao = linha.Split(';')[4];
                    //itemPagamento.NumeroOB = linha.Split(';')[5];
                    //itemPagamento.Valor = linha.Split(';')[6];
                    //itemPagamento.Processo = linha.Split(';')[7];
                    //itemPagamento.OBSNota = linha.Split(';')[8];
                    //itemPagamento.DataEmissao = DateTime.Parse(linha.Split(';')[9]).Date;

                    //Salvar dados no banco
                    //Pagamento.Salvar(itemPagamento);
                }
                sr.Close();
            }
        }

        private void LerArquivoExcel(string conexao, string localArquivo)
        {
            using (OleDbConnection objConn = new OleDbConnection(conexao))
            {
                OleDbCommand cmd = new OleDbCommand();
                cmd.CommandType = CommandType.Text;
                cmd.Connection = objConn;
                objConn.Open();
                DataTable dtExcelSheetName = objConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

                string getExcelSheetName = dtExcelSheetName.Rows[0]["Table_Name"].ToString();
                cmd.CommandText = "Select * FROM [" + getExcelSheetName + "]";

                System.Data.OleDb.OleDbDataReader objReader;

                using (objReader = cmd.ExecuteReader())
                {
                    objReader.Read();
                    objReader.Read();
                    itemArquivo.DescPeriodo = objReader[1].ToString().ToUpper();
                    objReader.Read();
                    itemArquivo.DataEmissao = DateTime.Parse(objReader[1].ToString()).Date;

                    //Obtendo o Mês/Ano de filtro do relatório
                    int posicaoMes = itemArquivo.DescPeriodo.ToString().IndexOf("MÊS") + 4;
                    int posicaoBarra = itemArquivo.DescPeriodo.ToString().IndexOf("/") + 2;
                    itemArquivo.Mes = int.Parse(itemArquivo.DescPeriodo.ToString().Substring(posicaoMes, 2).Trim());
                    itemArquivo.Ano = int.Parse(itemArquivo.DescPeriodo.ToString().Substring(posicaoBarra, 4).Trim());
                    objReader.Read();

                    var RegistrosPagamento = new List<Pagamento>();

                    //Ler linhas do arquivo:
                    while (objReader.Read() && !objReader[0].ToString().Contains("Total"))
                    {
                        //Obtendo o IdSolicitacao que se encontra nos primeiros digitos da coluna OBS da Nota.
                        int posicao = objReader[7].ToString().Replace("-", " ").Replace(":", " ").Replace(",", " ").Replace("/", " ").Trim().IndexOf(" ");

                        var itemPagamento = new Pagamento();
                        itemPagamento.IdSolicitacao = (objReader[7].ToString().Trim().Substring(0, posicao).Where(c => char.IsLetter(c)).Count()) > 0 ? 0 : int.Parse(objReader[7].ToString().Trim().Substring(0, posicao));
                        itemPagamento.CPF = objReader[0].ToString();
                        itemPagamento.Favorecido = objReader[1].ToString().ToUpper();
                        itemPagamento.Classificacao = int.Parse(objReader[2].ToString()); // Classificação da Despesa
                        itemPagamento.NumeroEmpenho = objReader[3].ToString();            // Nota de Empenho
                        itemPagamento.NumeroLiquidacao = objReader[4].ToString();         // Nota de Liquidação
                        itemPagamento.NumeroOB = objReader[5].ToString();                 // Ordem Bancária
                        itemPagamento.Processo = objReader[6].ToString();
                        itemPagamento.OBSNota = objReader[7].ToString().ToUpper();
                        itemPagamento.DataEmissao = DateTime.Parse(objReader[8].ToString()).Date;
                        itemPagamento.Valor = double.Parse(objReader[9].ToString());
                        itemPagamento.DataCriacao = DateTime.Now;                         // Data de Criação
                        RegistrosPagamento.Add(itemPagamento);
                    }
                    itemArquivo.QtdRegistro = RegistrosPagamento.Count;
                    itemArquivo.ValorTotal = double.Parse(objReader[9].ToString());
                    objReader.Read();
                    itemArquivo.Gerador = objReader[0].ToString().ToUpper();
                    listaPagamento = RegistrosPagamento;
                }
                cmd.Dispose();
                objReader.Close();
                objConn.Close();
            }
        }

        protected void btn_Carregar(object sender, EventArgs e)
        {
            LimparMensagemDeErro();
            string localArquivo = null;
            try
            {
                if (TelaCarregarArquivo.Cancelar == 1) // Variavel para controle do evento do botão cancelar
                    btn_Cancelar(this, EventArgs.Empty);
                else
                {
                    FileUpload fupArquivo = TelaCarregarArquivo.File;
                    if (fupArquivo.HasFile)
                    {
                        if (fupArquivo.PostedFile.ContentType == "application/vnd.ms-excel")// || fupArquivo.PostedFile.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" || fupArquivo.PostedFile.ContentType == "text/plain")
                        {
                            //if (fupArquivo.PostedFile.ContentLength < 512000)
                            //{
                            //}
                            //else
                            //    MostrarMensagemDeErro("Arquivo com tamanho maximo de 500 Kb");

                            itemArquivo.NomeArquivo = Path.GetFileName(fupArquivo.FileName);
                            string tipoArquivo = Path.GetExtension(fupArquivo.PostedFile.FileName);
                            localArquivo = Server.MapPath("~/App_Data/" + itemArquivo.NomeArquivo); //nomeArquivo);

                            var updArq = fupArquivo.FileContent;
                            itemArquivo.MD5 = gerarMD5Arquivo(updArq); // Gera o código MD5 do arquivo

                            GestorDeArquivoPagamento GestorDeArquivoPagamento = new GestorDeArquivoPagamento();

                            // Verifica se o arquivo já foi carregado consultando o código MD5 na tabela de ArquivoPagamento
                            var arquivoMD5 = GestorDeArquivoPagamento.BuscaArquivoPagamentoMD5(itemArquivo.MD5);

                            // Se o não existir registro com o código MD5 na tabela de ArquivoPagamento entra no if
                            if (arquivoMD5 == null)
                            {
                                // Salva o arquivo na pasta App_Data do sistema
                                fupArquivo.SaveAs(localArquivo);

                                //Se o arquivo aindo não foi carregado
                                CarregarArquivo(tipoArquivo, localArquivo, updArq);

                                // Verifica se existe o registro com o mês, ano e situação ativo na tabela de ArquivoPagamento
                                var localizaArquivo = GestorDeArquivoPagamento.BuscaArquivoPagamentoMesAno(itemArquivo.Mes, itemArquivo.Ano);

                                GestorDePagamento GestorDePagamento = new GestorDePagamento();
                                // Se existir registro com o mês, ano e situação ativo na tabela de ArquivoPagamento entra no if
                                if (localizaArquivo != null)
                                {
                                    //Excluir todos os registros onde o IdArquivo da tabela Pagamento é igual o IdArquivo da tabela ArquivoPagamento
                                    foreach (Pagamento registroPagamento in GestorDePagamento.BuscaPagamentoIdArquivo(localizaArquivo.IdArquivo)) // Loop para ler os registros de Pagamento de Diária.
                                    {
                                        try
                                        {
                                            GestorDePagamento.Excluir(registroPagamento); // Exclui os registros de Pagamento de Diária.
                                        }
                                        catch
                                        { }
                                    }

                                    // Seta a situação Ativo = false na tabela de Arquivo de pagamento com o IdArquivo da tabela Pagamento é igual o IdArquivo da tabela ArquivoPagamento
                                    localizaArquivo.Ativo = false;
                                    localizaArquivo.DataAtualizacao = DateTime.Now; // Data de Atualização
                                    GestorDeArquivoPagamento.Atualizar(localizaArquivo);
                                }

                                //Usuário logado no sistema com permissão de Solicitação de Diária.
                                GestorDeUsuario GestorDeUsuario = new GestorDeUsuario();
                                var Usuario = GestorDeUsuario.BuscaUsuarioPorNome(Session["login"].ToString());

                                ArquivoPagamento novoArquivo = new ArquivoPagamento();
                                novoArquivo.IdUsuario = Usuario.IdUsuario;          // Id do Usuário
                                novoArquivo.NomeArquivo = itemArquivo.NomeArquivo;  // nomeArquivo;
                                novoArquivo.GeradorArquivo = itemArquivo.Gerador;
                                novoArquivo.DataGeracaoArquivo = itemArquivo.DataEmissao;
                                novoArquivo.InfoPeriodoDados = itemArquivo.DescPeriodo;
                                novoArquivo.MesPeriodoDados = itemArquivo.Mes;
                                novoArquivo.AnoPeriodoDados = itemArquivo.Ano;
                                novoArquivo.ValorTotalArquivo = itemArquivo.ValorTotal;
                                novoArquivo.MD5 = itemArquivo.MD5;                  // codigoMD5;
                                novoArquivo.QtdRegistro = itemArquivo.QtdRegistro;
                                novoArquivo.Ativo = true;                           // Arquivo ativo na tabela de Pagamento
                                novoArquivo.DataCriacao = DateTime.Now;             // Data de Criação
                                novoArquivo.DataAtualizacao = DateTime.Now;         // Data de Atualização
                                GestorDeArquivoPagamento.Inserir(novoArquivo, listaPagamento);

                                StatusAtualDaTela = StatusTela.TL_BUSCA;
                                MostrarMensagemDeSucesso("Arquivo Carregado com Sucesso!");
                            }
                            else
                                MostrarMensagemDeErro("O Arquivo já foi carregado no dia " + arquivoMD5.DataCriacao.ToString());
                        }
                        else
                            MostrarMensagemDeErro("O formato do Arquivo invalido, correto em Excel! ");
                    }
                    else
                        throw new ArgumentException("Nenhum arquivo selecionado!");
                }
            }
            catch (ArgumentException erro)
            {
                MostrarMensagemDeErro(erro.Message);
            }
            finally
            {
                // Exclui o arquivo salvo na pasta App_Data do sistema
                if (!String.IsNullOrEmpty(localArquivo))
                    System.IO.File.Delete(localArquivo);
            }
        }

        protected void btn_Cancelar(object sender, EventArgs e)
        {
            StatusAtualDaTela = StatusTela.TL_BUSCA;
        }

        private void CarregarTelaCadastrarEditar()
        {
            LimparMensagemDeErro();
            switch (StatusAtualDaTela)
            {
                case StatusTela.TL_INSERCAO:
                    lblTitulo.Text = "Cadastro de Arquivo de Pagamentos";
                    break;
            }
            btnInserir.Visible = false;
        }

        #endregion

        protected void btnBuscar_Click(object sender, EventArgs e)
        {

        }
    }
}