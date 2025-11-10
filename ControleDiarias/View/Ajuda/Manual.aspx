<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Manual.aspx.cs" Inherits="ControleDiarias.View.Ajuda.Manual" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="PdfViewer" Namespace="PdfViewer" TagPrefix="cc1" %>
<%--<%@ Register Assembly="UglyToad.PdfPig" Namespace="UglyToad.PdfPig" TagPrefix="cc1" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnableScriptGlobalization="True"
        AsyncPostBackTimeout="1500">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>Manual
        </h1>
    </div>
    <asp:Panel ID="pnlListagem" runat="server" Visible="true">
        <div align="center">
            <div class="span12">
                <cc1:ShowPdf ID="ShowPdf1" runat="server" BorderStyle="Inset" BorderWidth="2px"
                    FilePath="Arquivos/SEMMANUAL.pdf"
                    Height="500px" Style="z-index: 103; left: 0px; top: 242px;" Width="90%" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>
