<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="RestaurarSolicitacao.aspx.cs" Inherits="ControleDiarias.View.Solicitacao.RestaurarSolicitacao" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="Utilities" Namespace="Utilities" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/wucConfirmarExclusao.ascx" TagName="BoxConfirmarExclusao"
    TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnableScriptGlobalization="True"
        AsyncPostBackTimeout="1500">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>
            <asp:Label ID="lblTitulo" runat="server" Text="Restaurar Solicitação"></asp:Label>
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
                            <strong>Filtrar</strong>
                        </div>
                    </div>
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid">
                            <div class="span12 ">
                                <div class="control-group">
                                    <label class="control-label">
                                        Número da Solicitação</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtPesquisa" CssClass="span10" runat="server" Text=""></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="container-fluid">
                        <div class="row-fluid" style="vertical-align: middle">
                            <asp:Button ID="btnBuscar" runat="server" Text="Localizar" CssClass="btn btn-primary pull-right"
                                OnClick="btnBuscar_Click" />
                        </div>
                    </div>
                    <br />
                </div>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlListagem" runat="server" Visible="false">
        <div class="span2">
        </div>
        <div class="span8">
            <div class="widget">
                <div class="widget-header">
                    <div class="title">
                        <strong>Informações da Solicitação de Diária Excluída</strong></div>
                </div>
                <div class="widget-body form-horizontal">
                    <div class="row-fluid ">
                        <div class="span12">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required"></span>Excluído Por</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtUsuario" runat="server" CssClass="span10" Text="" Enabled="False"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid ">
                        <div class="span8">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required"></span>Data da Exclusão</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtData" runat="server" Style="text-align: left;" CssClass="span7"
                                        Text="" Enabled="False"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid ">
                        <div class="span8">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required"></span>Número da Solicitação</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtNum" runat="server" Style="text-align: left;" CssClass="span7"
                                        Text="" Enabled="False"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required"></span>Servidor Beneficiário</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtNomeServidor" CssClass="span10" runat="server" Text="" Enabled="False"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <br />
                <div class="row-fluid">
                    <div class="btn-toolbar" style="margin: 0; text-align: right">
                        <div class="btn-group">
                            <asp:Button ID="btnInserir" runat="server" CssClass="btn btn-primary btn-success" TabIndex="-1"
                                Text="Inserir" OnClick="btnInserir_Click" />
                        </div>
                        <div class="btn-group">
                            <asp:Button ID="btnCancelar" runat="server" CssClass="btn" TabIndex="-1" Text="Cancelar"
                                OnClick="btnCancelar_Click" UseSubmitBehavior="False" />
                        </div>
                    </div>
                </div>
                <br />
            </div>
        </div>
    </asp:Panel>
</asp:Content>
