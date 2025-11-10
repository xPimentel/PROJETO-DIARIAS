<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="RelatorioDePagamentoProcesso.aspx.cs" Inherits="ControleDiarias.View.Relatorio.RelatorioDePagamentoProcesso" %>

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
            <asp:Label ID="lblTitulo" runat="server" Text="Listagem de Pagamentos de Diárias por Processo e Servidor"></asp:Label>
        </h1>
    </div>
    <div class="clearfix">
    </div>
    <asp:Panel ID="pnlPesquisa" runat="server" Visible="true">
        <div class="row-fluid">
            <div class="span2">
            </div>
            <asp:Label ID="lblTipoAcesso" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblDepartamento" runat="server" Visible="False"></asp:Label>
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
                                <uc1:wucFiltroRelatorio ID="FiltroRelatorio" runat="server" />
                                <br /> 
                                <div align="right">
                                    <asp:CheckBox ID="ckbValor" runat="server" CssClass="alinharControl span6" Text="Apenas Devoluções"
                                        Checked="true" />
                                </div>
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
                <LocalReport ReportPath="View/Relatorio/RelatorioDePagamentoProcesso.rdlc">
                    <DataSources>
                        <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="ControleDiariasDataSet" />
                    </DataSources>
                </LocalReport>
            </rsweb:ReportViewer>
        </div>
        <div class="span2">
        </div>
    </asp:Panel>
</asp:Content>
