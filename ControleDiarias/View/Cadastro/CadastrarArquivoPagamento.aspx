<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="CadastrarArquivoPagamento.aspx.cs" Inherits="ControleDiarias.View.Cadastro.CadastrarArquivoPagamento" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="Utilities" Namespace="Utilities" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/wucConfirmarExclusao.ascx" TagName="BoxConfirmarExclusao"
    TagPrefix="uc2" %>
<%@ Register Src="~/UserControl/wucTelaCarregarArquivo.ascx" TagName="wucTelaCarregarArquivo"
    TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnableScriptGlobalization="True"
        AsyncPostBackTimeout="1500">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>
            <asp:Label ID="lblTitulo" runat="server" Text="Arquivo de Pagamento"></asp:Label>
            <asp:Button ID="btnInserir" runat="server" Text="Cadastrar Novo" CssClass="btn btn-primary btn-success pull-right"
                OnClick="btnInserir_Click" UseSubmitBehavior="False" />
        </h1>
    </div>
    <div class="clearfix">
    </div>
    <asp:Panel ID="pnlPesquisa" runat="server" Visible="true">
        <div class="row-fluid">
            <div class="span2">
            </div>
            <div class="span8">
                <div class="widget">
                    <div class="widget-header">
                        <div class="title">
                            <strong>Dados da Última Carga de Pagamentos</strong>
                        </div>
                    </div>
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        Usuário</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtUsuario" CssClass="span10" runat="server" Text="" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        Informções do Arquivo</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtInformcoesArquivo" CssClass="span10" runat="server" TextMode="MultiLine"
                                            Enabled="false"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        Data de Carga</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDataCarga" CssClass="span4" runat="server" Text="" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <br />
                <div class="container-fluid">
                    <div class="row-fluid" style="vertical-align: middle">
                        <asp:Button ID="btnBuscar" runat="server" Text="Localizar" CssClass="btn btn-primary pull-right"
                            OnClick="btnBuscar_Click" Visible="false" />
                    </div>
                </div>
                <br />
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlCadastro" runat="server" Visible="true">
        <div class="span2">
        </div>
        <div class="span8">
            <div class="widget">
                <div class="widget-header">
                    <div class="title">
                        <strong>Localizar</strong></div>
                </div>
                <uc1:wucTelaCarregarArquivo ID="TelaCarregarArquivo" runat="server"  OnCarregarArq="btn_Carregar"/>
               <%-- <uc1:wucTelaCarregarArquivo ID="TelaCarregarArquivoCancel" runat="server"  OnCarregarArq="btn_Cancelar"/>--%>
                <br />
            </div>
        </div>
    </asp:Panel>
    <br />
</asp:Content>
