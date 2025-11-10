<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="ControleDiarias.Default" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register src="UserControl/wucExibirNoticia.ascx" tagname="wucExibirNoticia" tagprefix="uc1" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnableScriptGlobalization="True"
        AsyncPostBackTimeout="1500">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>Notícias
        </h1>
        <asp:CheckBox ID="ckbFiltrarNoticia" CssClass="form-inline controls" Text="Mostrar somente a(s) não lida(s)." runat="server" AutoPostBack="True" OnCheckedChanged="ckbFiltrarNoticia_CheckedChanged" />
    </div>
    <div class="span2">
    </div>
    <div class="span10" align="center">
        <div class="content well">
            <div style="overflow: auto; height: 300px;">
                <asp:Label ID="lblIdNoticia" runat="server" Visible="False"></asp:Label>
                <uc1:wucExibirNoticia ID="BoxExibirNoticia" OnLeituraConfirmada="BoxExibirNoticia_LeituraConfirmada" runat="server" />
                <asp:Repeater ID="Repeater1" runat="server"
                    OnItemDataBound="Repeater1_ItemDataBound"
                    OnItemCommand="Repeater1_ItemCommand">
                    <ItemTemplate>
                        <div style="border-bottom: 1px solid #e5e5e5; padding-top: 17px; line-height: 1;">
                            <div style="padding: 0 20px 0 0">
                                <h2 align="left">
                                    <font face="Tahoma" size="4">
                                        <asp:Label ID="lblTitulo" runat="server" Text="TITULO"></asp:Label>
                                    </font>
                                    &nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="lblSituacaoLeitura" CssClass="label" runat="server" Text="Lido"></asp:Label>
                                </h2>
                                <br />
                                <p align="left">
                                    <font face="Tahoma" size="3">
                                        <asp:Label ID="lblNoticia" runat="server" Text="NOTICIA"></asp:Label>
                                    </font>
                                </p>
                                <p align="left" class="form-inline">
                                    <font face="Arial" color="black" size="2" style="font-weight: bold;">Notícia de
                                                <asp:Label ID="lblData" runat="server" Text="Label"></asp:Label>
                                    </font>
                                    &nbsp;&nbsp;&nbsp;
                                            <asp:Button ID="btnLerNoticia" CssClass="btn" CommandName="EXIBIR"
                                                runat="server" Text="Exibir" />
                                </p>
                            </div>
                        </div>
                    </ItemTemplate>
                    <FooterTemplate>
                        <div style="padding: 0 20px 0 0">
                            <asp:Label ID="lblVazio" Visible="false" runat="server" Text="Nenhum registro encontrado."></asp:Label>
                        </div>
                    </FooterTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
    <div class="span2">
    </div>
</asp:Content>
