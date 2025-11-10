<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CadastrarManual.aspx.cs" Inherits="ControleDiarias.View.Cadastro.CadastrarManual" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Src="../../UserControl/wucTelaCarregarArquivo.ascx" TagName="wucTelaCarregarArquivo" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>Manual
            <asp:Button ID="btnVisualizar" runat="server" Text="Visualizar Manual" CssClass="btn pull-right"
                UseSubmitBehavior="False" OnClick="btnVisualizar_Click" />
        </h1>
    </div>
    <asp:Panel ID="pnlCadastro" runat="server">
        <div class="span2">
        </div>
        <div class="span8">
            <div class="widget">
                <div class="widget-header">
                    <div class="title">
                        <strong>Atualizar manual</strong>
                    </div>
                </div>
                <uc1:wucTelaCarregarArquivo ID="TelaCarregarArquivo" runat="server" OnCarregarArq="btn_Carregar" />
                <br />
            </div>
        </div>
    </asp:Panel>
</asp:Content>

