<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="RelatorioDeViagem.aspx.cs" Inherits="ControleDiarias.View.Relatorio.RelatorioDeViagem" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="Utilities" Namespace="Utilities" TagPrefix="cc1" %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
<%--<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>--%>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=12.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnableScriptGlobalization="True"
        AsyncPostBackTimeout="1500">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>
            <asp:Label ID="lblTitulo" runat="server" Text="Relatório de Viagem"></asp:Label>
        </h1>
    </div>
    <div class="clearfix">
    </div>
    <asp:Panel ID="pnlPesquisaProcesso" runat="server" Visible="true">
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
                                <asp:Button ID="btnPesquisarProcesso" runat="server" Text="Pesquisar" CssClass="btn btn-primary pull-right"
                                    OnClick="btnPesquisarProcesso_Click" />
                            </div>
                        </div>
                    </div>
                    <br />
                </div>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlDadosRelViagem" runat="server">
        <asp:Label ID="lblIdSolicitacao" runat="server" Visible="False"></asp:Label>
        <asp:Label ID="lblIdServidor" runat="server" Visible="False"></asp:Label>
        <asp:Label ID="lblIdUsuario" runat="server" Visible="False"></asp:Label>
        <asp:Label ID="lblDepartamento" runat="server" Visible="False"></asp:Label>
        <asp:Label ID="lblAux" runat="server" Visible="False"></asp:Label>
        <div class="row-fluid">
            <div class="span2">
            </div>
            <div class="span8">
                <div class="widget">
                    <div class="widget-header">
                        <div class="title">
                            <strong>
                                <asp:Label ID="lblProcesso" runat="server" Text="Informações do Processo"></asp:Label>
                            </strong>
                        </div>
                    </div>
                    <br />
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required"></span>Setor do Solicitante</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtSetorSolicitante" runat="server" CssClass="span10" Text="" Enabled="False"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Tel. do Solicitante (Fixo)</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtTelefone" runat="server" CssClass="span3" Style="text-align: left;"
                                            Text=""></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeTelefone" runat="server" TargetControlID="txtTelefone"
                                            ClearMaskOnLostFocus="false" InputDirection="LeftToRight" Mask="(99) 9999-9999"
                                            MaskType="Number">
                                        </ajax:MaskedEditExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Local da Saída</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtLocalSaida" runat="server" CssClass="span10" Text="" Enabled="true"
                                            placeholder="QUAL LOCAL DA SAÍDA"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span6">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required"></span>Data Saída</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDataSaida" ErrorMessage="Por favor, entre com a data da saída"
                                            runat="server" CssClass="textInput" Width="80px"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeDataSaida" MaskType="Date" ClearTextOnInvalid="true"
                                            Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
                                            TargetControlID="txtDataSaida">
                                        </ajax:MaskedEditExtender>
                                    </div>
                                </div>
                            </div>
                            <div class="span6">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required"></span>Horário Saída</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtHrSaida" runat="server" CssClass="span4" Style="text-align: left;"
                                            Text=""></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeHrSaida" runat="server" TargetControlID="txtHrSaida"
                                            ClearMaskOnLostFocus="false" InputDirection="LeftToRight" MaskType="None" Mask="99:99">
                                        </ajax:MaskedEditExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Local do Destino</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtLocalDestino" runat="server" CssClass="span10" Text="" Enabled="true"
                                            placeholder="QUAL LOCAL DO DESTINO"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span6">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required"></span>Data Chegada</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDataChegada" ErrorMessage="Por favor, entre com a data da chegada"
                                            runat="server" CssClass="textInput" Width="80px"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeDataChegada" MaskType="Date" ClearTextOnInvalid="true"
                                            Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
                                            TargetControlID="txtDataChegada">
                                        </ajax:MaskedEditExtender>
                                    </div>
                                </div>
                            </div>
                            <div class="span6">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required"></span>Horário Chegada</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtHrChegada" CssClass="span4" runat="server" Text=""></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeHrChegada" runat="server" TargetControlID="txtHrChegada"
                                            ClearMaskOnLostFocus="false" InputDirection="LeftToRight" MaskType="None" Mask="99:99">
                                        </ajax:MaskedEditExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required span4">*</span>Assunto Tratado</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtMotivo" runat="server" CssClass="span10" TextMode="MultiLine"
                                            MaxLength="610" placeholder="DESCREVA O ASSUNTO TRATADO DE FORMA RESUMIDA" Rows="4"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <br />
                        <br />
                        <div class="row-fluid">
                            <div class="span8">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Relatório</label>
                                    <div class="controls">
                                        <asp:RadioButtonList ID="rblRelatorio" runat="server" AutoPostBack="true" CssClass="alinharControl"
                                            RepeatLayout="Flow" RepeatDirection="Horizontal" OnSelectedIndexChanged="rblRelatorio_SelectedIndexChanged">
                                            <asp:ListItem Value="1">Agrupado</asp:ListItem>
                                            <asp:ListItem Value="2">Individual</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="dvBeneficiarios" runat="server">
                        <div class="widget-header">
                            <div class="title">
                                <strong>Informações dos Beneficiários </strong>
                            </div>
                        </div>
                        <div class="widget-body form-horizontal">
                            <div class="widget-body">
                                <div id="divdatagrid1" style="width: 100%; overflow: scroll;" align="center">
                                    <asp:UpdatePanel ID="uppn1" runat="server">
                                        <ContentTemplate>
                                            <asp:GridView ID="grdServidor" runat="server" AutoGenerateColumns="False" DataKeyNames="IdServidor"
                                                CssClass="table-condensed" AllowPaging="True" OnRowDataBound="grdServidor_RowDataBound">
                                                <EmptyDataTemplate>
                                                    <div class="error" align="center">
                                                        Nenhum Servidor cadastrado.</div>
                                                </EmptyDataTemplate>
                                                <Columns>
                                                    <asp:TemplateField HeaderText="" Visible="False">
                                                        <ItemTemplate>
                                                            <cc1:GridViewRowSelector ID="GridViewRowSelector1" runat="server" />
                                                        </ItemTemplate>
                                                        <HeaderStyle CssClass="text-center" />
                                                        <ItemStyle CssClass="text-center" />
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Nome" DataField="Nome">
                                                        <HeaderStyle CssClass="text-center" />
                                                        <ItemStyle CssClass="text-left" />
                                                    </asp:BoundField>
                                                    <asp:TemplateField HeaderText="Setor">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtSetor" runat="server" CssClass="textInput" Width="120px"></asp:TextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle CssClass="text-center" />
                                                        <ItemStyle CssClass="text-center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Orgão">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtOrgao" runat="server" CssClass="textInput" Width="80px"></asp:TextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle CssClass="text-center" />
                                                        <ItemStyle CssClass="text-center" />
                                                    </asp:TemplateField>
                                                </Columns>
                                                <HeaderStyle BackColor="#e6f1fa" />
                                                <PagerSettings Visible="False" />
                                                <RowStyle CssClass="cursor-pointer" BackColor="#dddddd" />
                                                <AlternatingRowStyle BackColor="#f9f9f9" />
                                                <SelectedRowStyle BackColor="#FFF380" ForeColor="Black" Font-Bold="true" />
                                            </asp:GridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="container-fluid">
                                <div class="row-fluid">
                                    <div class="pagination pagination-center" align="center">
                                        <asp:Repeater ID="rptPagerServidor" runat="server" OnItemCommand="rptPagerServidor_ItemCommand">
                                            <HeaderTemplate>
                                                <ul>
                                                    <%if (grdServidor.PageIndex > 0)
                                                      {%>
                                                    <li>
                                                        <asp:LinkButton ID="lnkPageAnteriorEnab" runat="server" Text="«" CommandName="Prior"></asp:LinkButton>
                                                    </li>
                                                    <%}
                                                      else
                                                      { %>
                                                    <li class="disabled">
                                                        <asp:LinkButton ID="lnkPageAnteriorDisab" runat="server" Text="«"></asp:LinkButton>
                                                    </li>
                                                    <% } %>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <li class='<%# Convert.ToInt32(Eval("Value")) == grdServidor.PageIndex ? "active" : ""%>'>
                                                    <asp:LinkButton ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandName="Select"
                                                        CommandArgument='<%# Eval("Value") %>'></asp:LinkButton>
                                                </li>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <%if (grdServidor.PageIndex < grdServidor.PageCount - 1)
                                                  {%>
                                                <li>
                                                    <asp:LinkButton ID="lnkPageProximoEnab" runat="server" Text="»" CommandName="Next"></asp:LinkButton>
                                                </li>
                                                <%}
                                                  else
                                                  { %>
                                                <li class="disabled">
                                                    <asp:LinkButton ID="lnkPageProximoDisab" runat="server" Text="»"></asp:LinkButton>
                                                </li>
                                                <% } %>
                                                </ul>
                                            </FooterTemplate>
                                        </asp:Repeater>
                                    </div>
                                    <div class="clearfix">
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="dvTarefa" runat="server">
                        <div class="widget-header">
                            <div class="title">
                                <strong>Tarefa Desenvolvida</strong>
                            </div>
                        </div>
                        <div class="widget-body form-horizontal">
                            <div class="row-fluid">
                                <div class="span12">
                                    <div class="control-group">
                                        <label class="control-label">
                                            <span class="field-required">*</span>Tarefa</label>
                                        <div class="controls">
                                            <asp:TextBox ID="txtTarefa" runat="server" CssClass="span10" TextMode="MultiLine"
                                                MaxLength="610" placeholder="DESCREVA A TAREFA DESENVOLVIDA" Rows="4"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <br />
                        </div>
                    </div>
                    <div class="row-fluid">
                        <span class="field-required" style="font-size: small"><em>*</em></span><span style="font-size: small"><em>Campos
                            de preenchimento obrigatório.</em></span>
                    </div>
                    <div id="dvBotoes" runat="server" class="row-fluid">
                        <div class="span12">
                            <div class="container-fluid">
                                <div class="btn-toolbar" style="margin: 0; text-align: right">
                                    <div class="btn-group">
                                        <asp:Button ID="btnGerar" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                                            Text="Gerar" OnClick="btnGerar_Click" />
                                    </div>
                                    <div class="btn-group">
                                        <asp:Button ID="btnCancelar" runat="server" CssClass="btn btn-toolbar" TabIndex="-1"
                                            Text="Cancelar" OnClick="btnCancelar_Click" UseSubmitBehavior="False" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlPesquisaServidor" runat="server" Visible="true">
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
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label span4" style="margin: 0; text-align: left">
                                        Servidor Beneficiário do Processo</label>
                                    <div class="controls span7">
                                        <asp:TextBox ID="txtServidorPesquisa" runat="server" CssClass="span8" OnTextChanged="txtServidorPesquisa_TextChanged"
                                            AutoPostBack="True" placeholder="DIGITE O NOME OU CPF DO SERVIDOR E PRESSIONE ENTER."></asp:TextBox>
                                        <asp:Panel ID="pnlListagem" Visible="false" runat="server">
                                            <asp:ListBox ID="lbxItens" CssClass="modalFrente span8" runat="server" DataTextField="Nome"
                                                DataValueField="Id" AutoPostBack="True" OnSelectedIndexChanged="lbxItens_SelectedIndexChanged">
                                            </asp:ListBox>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="container-fluid">
                        <div class="btn-toolbar" style="margin: 0; text-align: right">
                            <div class="btn-group">
                                <asp:Button ID="btnPesquisarServidor" runat="server" Text="Pesquisar" CssClass="btn btn-primary pull-right"
                                    OnClick="btnPesquisarServidor_Click" TabIndex="1" />
                            </div>
                            <div class="btn-group">
                                <asp:Button ID="btnVoltarPesquisaServidor" runat="server" CssClass="btn" TabIndex="-1"
                                    Text="Cancelar" OnClick="btnVoltarPesquisaServidor_Click" UseSubmitBehavior="False" />
                            </div>
                        </div>
                    </div>
                    <br />
                </div>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlRelatorio" runat="server" Visible="True">
        <div class="row-fluid">
            <div class="span2">
            </div>
            <div class="span8">
                <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
                <rsweb:ReportViewer ID="ReportViewer" runat="server" Font-Names="Verdana" Font-Size="8pt"
                    ShowPrintButton="false" InteractiveDeviceInfos="(Collection)" Style="margin-left: 0px"
                    WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Width="780px" Height="600px">
                    <LocalReport ReportPath="View/Formulario/RelatorioDeViagem.rdlc">
                        <DataSources>
                            <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="ControleDiariasDataSet" />
                        </DataSources>
                    </LocalReport>
                </rsweb:ReportViewer>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
</asp:Content>
