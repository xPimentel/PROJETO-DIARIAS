<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="RelatorioDePrestacaoDeContaAprovacao.aspx.cs" Inherits="ControleDiarias.View.Relatorio.RelatorioDePrestacaoDeContaAprovacao" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%--<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>--%>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=12.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Src="~/UserControl/wucFiltroRelatorio.ascx" TagName="wucFiltroRelatorio"
    TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnableScriptGlobalization="True"
        AsyncPostBackTimeout="1500">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>
            <asp:Label ID="lblTitulo" runat="server" Text="Relatório de Prestação de Conta por Aprovação"></asp:Label>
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
                            <div class="control-group">
                                <uc1:wucFiltroRelatorio ID="FiltroRelatorioPrestacaoContaAprovacao" runat="server" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="container-fluid">
                        <div class="row-fluid" style="vertical-align: middle">
                            <asp:Button ID="btnPesquisar" runat="server" Text="Pesquisar" CssClass="btn btn-primary pull-right"
                                TabIndex="-1" OnClick="btnPesquisar_Click" />
                        </div>
                    </div>
                    <br />
                </div>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlRelatorio" runat="server" Visible="false">
        <div class="span2">
        </div>
        <div class="span8">
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt"
                ShowPrintButton="false" InteractiveDeviceInfos="(Collection)" Style="margin-left: 0px"
                WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Width="830px" Height="600px">
                <LocalReport ReportPath="View/Relatorio/RelatorioDePrestacaoDeContaAprovacao.rdlc">
                    <DataSources>
                        <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="ControleDiariasDataSet" />
                    </DataSources>
                </LocalReport>
            </rsweb:ReportViewer>
        </div>
        <div class="span2">
        </div>
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" OldValuesParameterFormatString="original_{0}"
            SelectMethod="GetData" TypeName="ControleDiarias.ControleDiariasDataSetTableAdapters.vw_Relatorio_DiariaTableAdapter">
        </asp:ObjectDataSource>
    </asp:Panel>
</asp:Content>
