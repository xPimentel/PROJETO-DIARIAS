<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="ConsultaProcessoSepWeb.aspx.cs" Inherits="ControleDiarias.View.Controle.ConsultaProcessoSepWeb" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="Utilities" Namespace="Utilities" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnableScriptGlobalization="True"
        AsyncPostBackTimeout="1500">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>
            <asp:Label ID="lblTitulo" runat="server" Text="Consulta Processo"></asp:Label>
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
                            <strong>Consultar</strong>
                        </div>
                    </div>
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid ">
                            <div class="span8">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Processo</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtProcesso" runat="server" Class="textInput" MaxLength="10" Style="text-align: left;"
                                            Text="" Width="90px"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid">
                        <span class="field-required" style="font-size: small"><em>*</em></span><span style="font-size: small"><em>Campos
                            de preenchimento obrigatório.</em></span>
                    </div>
                    <div class="container-fluid">
                        <div class="btn-toolbar" style="margin: 0; text-align: right">
                            <div class="btn-group">
                                <asp:Button ID="Button1" runat="server" Text="Pesquisar" CssClass="btn btn-primary pull-right"
                                    OnClick="btnPesquisarProcesso_Click" />
                            </div>
                        </div>
                    </div>
                    <br />
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
