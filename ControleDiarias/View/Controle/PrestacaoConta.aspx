<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="PrestacaoConta.aspx.cs" Inherits="ControleDiarias.View.Controle.PrestacaoConta" %>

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
            <asp:Label ID="lblTitulo" runat="server" Text="Pesquisa de Diárias com Prestação de Contas"></asp:Label>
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
                            <%--Filtro Servidores--%>
                            <div class="span12">
                                <asp:UpdatePanel ID="uppnservidor" runat="server">
                                    <ContentTemplate>
                                        <div class="control-group">
                                            <label class="control-label">
                                                Servidor</label>
                                            <div class="controls">
                                                <asp:DropDownList ID="ddlServidorPesquisa" class='input-xlarge' AutoPostBack="true"
                                                    runat="server" CssClass="input-xlarge span10" OnSelectedIndexChanged="ddlServidorPesquisa_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="container-fluid">
                        <div class="row-fluid" style="vertical-align: middle">
                            <asp:Button ID="btnPesquisar" runat="server" Text="Pesquisar" CssClass="btn btn-primary pull-right"
                                OnClick="btnPesquisar_Click" />
                        </div>
                    </div>
                    <br />
                </div>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlListagem" runat="server" Visible="False">
        <div class="span2">
        </div>
        <div class="span8">
            <div class="widget">
                <div class="widget-header">
                    <div class="title">
                        <strong>Listagem </strong>
                    </div>
                </div>
                <%--Lista de Diárias--%>
                <div class="widget-body">
                    <div id="divdatagrid1" style="width: 100%; overflow: scroll;" align="center">
                        <asp:UpdatePanel ID="uppn" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="grdDiarias" runat="server" AutoGenerateColumns="False" DataKeyNames="IdServidorDiaria"
                                    PageSize="5" CssClass="table-condensed" AllowPaging="True" OnRowDataBound="grdDiarias_RowDataBound"
                                    OnPageIndexChanging="grdDiarias_PageIndexChanging">
                                    <EmptyDataTemplate>
                                        <div class="error" align="center">
                                            Nenhum Processo de Diária cadastrado.</div>
                                    </EmptyDataTemplate>
                                    <Columns>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <cc1:GridViewRowSelector ID="GridViewRowSelector1" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle CssClass="text-center" />
                                            <ItemStyle CssClass="text-center" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="IdServidorDiaria" Visible="False" />
                                        <asp:BoundField HeaderText="Processo" />
                                        <asp:BoundField HeaderText="CPF - Servidor">
                                            <ItemStyle Font-Size="Smaller" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Prestou Conta">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Baixa">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Data Viagem" DataFormatString="{0:d}" NullDisplayText=" - "
                                            DataField="DataViagem" />
                                        <asp:BoundField HeaderText="Status" />
                                        <asp:BoundField HeaderText="teste" Visible="False" />
                                    </Columns>
                                    <HeaderStyle BackColor="#e6f1fa" />
                                    <PagerSettings Visible="False" />
                                    <RowStyle CssClass="cursor-pointer" BackColor="#dddddd" />
                                    <AlternatingRowStyle BackColor="#f9f9f9" />
                                    <SelectedRowStyle BackColor="#FFF380" ForeColor="Black" Font-Bold="true" />
                                    <%-- HeaderStyle BackColor="#fbeaeb" / RowStyle - BackColor="#dddddd" / SelectedRowStyle BackColor="LightCyan" ForeColor="DarkBlue"--%>
                                </asp:GridView>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="container-fluid">
                        <div class="row-fluid">
                            <div class="pagination pagination-center" align="center">
                                <asp:Repeater ID="rptPagerListagem" runat="server" OnItemCommand="rptPagerListagem_ItemCommand">
                                    <HeaderTemplate>
                                        <ul>
                                            <%if (grdDiarias.PageIndex > 0)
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
                                        <li class='<%# Convert.ToInt32(Eval("Value")) == grdDiarias.PageIndex ? "active" : ""%>'>
                                            <asp:LinkButton ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandName="Select"
                                                CommandArgument='<%# Eval("Value") %>'></asp:LinkButton>
                                        </li>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <%if (grdDiarias.PageIndex < grdDiarias.PageCount - 1)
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
                        </div>
                    </div>
                    <div class="container-fluid">
                        <div class="btn-toolbar" style="margin: 0; text-align: right">
                            <div class="btn-group">
                                <asp:Button ID="btnAnalisar" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                                    Text="Analisar" OnClick="btnAnalisar_Click" />
                            </div>
                            <div class="btn-group">
                                <asp:Button ID="btnExcluir" runat="server" CssClass="btn btn-danger" TabIndex="-1"
                                    Text="Excluir" OnClick="btnExcluir_Click" UseSubmitBehavior="False" />
                            </div>
                            <div class="btn-group">
                                <asp:Button ID="btnVoltarPesquisa" runat="server" CssClass="btn" TabIndex="-1" Text="Voltar para os Filtros"
                                    OnClick="btnVoltarPesquisa_Click" UseSubmitBehavior="False" />
                            </div>
                        </div>
                    </div>
                    <br />
                </div>
            </div>
        </div>
        <div class="span2">
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlAnalise" runat="server">
        <div class="row-fluid">
            <div class="span2">
            </div>
            <asp:Label ID="lblIdServidorDiaria" runat="server" Visible="False"></asp:Label>
            <div class="span8">
                <div class="widget">
                    <div class="widget-header">
                        <div class="title">
                            <strong>Cadastro</strong></div>
                    </div>
                    <%--Análise das Prestações de Contas--%>
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid ">
                            <div class="control-group">
                                <label class="control-label span4">
                                    <span class="field-required"></span>Processo</label>
                                <div class="controls span8">
                                    <asp:TextBox ID="txtProcesso" runat="server" MaxLength="8" Style="text-align: left;"
                                        Text="" Width="70px" Enabled="False"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="control-group">
                                <label class="control-label span4">
                                    <span class="field-required"></span>Nome</label>
                                <div class="controls span8">
                                    <asp:TextBox ID="txtNomeServidorDiaria" runat="server" CssClass="span10" Style="text-align: left;"
                                        Text="" Enabled="False"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="control-group">
                                <label class="control-label span4">
                                    <span class="field-required">*</span>Status</label>
                                <div class="controls span8">
                                    <asp:RadioButtonList ID="rblStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblStatus_SelectedIndexChanged"
                                        CssClass="alinharControl" RepeatLayout="Flow" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="2">Aprovada</asp:ListItem>
                                        <asp:ListItem Value="3">Com Pendência</asp:ListItem>
                                        <asp:ListItem Value="4">Reprovada</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="control-group">
                                <label class="control-label span4">
                                    <span class="field-required">*</span>Data da Prestação de Contas</label>
                                <div class="controls span8">
                                    <asp:TextBox ID="txtDataPrestacaoContas" ErrorMessage="Por favor, entre com a data da prestação de contas"
                                        runat="server" Width="80px"></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="meeDataPrestacaoContas" MaskType="Date" ClearTextOnInvalid="true"
                                        Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
                                        TargetControlID="txtDataPrestacaoContas">
                                    </ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="ceDataPrestacaoContas" runat="server" TargetControlID="txtDataPrestacaoContas">
                                    </ajax:CalendarExtender>
                                    <asp:RequiredFieldValidator Display="Dynamic" Text="*" ControlToValidate="txtDataPrestacaoContas"
                                        ID="rfvDataPrestacaoContas" ErrorMessage="Por favor, informe a Data da Prestação de Contas."
                                        runat="server" ValidationGroup="cadastro" InitialValue=""></asp:RequiredFieldValidator>
                                    <ajax:ValidatorCalloutExtender runat="server" ID="vceDataPrestacaoContas" TargetControlID="rfvDataPrestacaoContas"
                                        PopupPosition="TopRight">
                                    </ajax:ValidatorCalloutExtender>
                                </div>
                            </div>
                        </div>
                        <div id="dvAprovacao" runat="server" visible="true" class="row-fluid">
                            <div class="control-group">
                                <label class="control-label span4">
                                    <span class="field-required">*</span>Data da Aprovação</label>
                                <div class="controls span8">
                                    <asp:TextBox ID="txtDataAprovacao" ErrorMessage="Por favor, entre com a data da aprovação"
                                        runat="server" Width="80px"></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="meeDataAprovacao" MaskType="Date" ClearTextOnInvalid="true"
                                        Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
                                        TargetControlID="txtDataAprovacao">
                                    </ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="ceDataAprovacao" runat="server" TargetControlID="txtDataAprovacao">
                                    </ajax:CalendarExtender>
                                </div>
                            </div>
                        </div>
                        <div id="dvReprovacao" runat="server" visible="False" class="row-fluid">
                            <div class="control-group">
                                <label class="control-label span4">
                                    <span class="field-required">*</span>Data da Reprovação</label>
                                <div class="controls span8">
                                    <asp:TextBox ID="txtDataReprovacao" ErrorMessage="Por favor, entre com a data da reprovação"
                                        runat="server" Width="80px"></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="meeDataReprovacao" MaskType="Date" ClearTextOnInvalid="true"
                                        Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
                                        TargetControlID="txtDataReprovacao">
                                    </ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="ceDataReprovacao" runat="server" TargetControlID="txtDataReprovacao">
                                    </ajax:CalendarExtender>
                                </div>
                            </div>
                        </div>
                        <div id="dvObs" runat="server" visible="false" class="row-fluid">
                            <div class="control-group">
                                <label class="control-label span4">
                                    <span class="field-required">*</span>Observação</label>
                                <div class="controls span8">
                                    <asp:TextBox ID="txtObservacao" runat="server" CssClass="span10" CausesValidation="true"
                                        TextMode="MultiLine" ValidationGroup="cadastro"></asp:TextBox>
                                    <asp:RequiredFieldValidator Display="Dynamic" Text="*" ControlToValidate="txtObservacao"
                                        ID="rfvObservacao" ErrorMessage="Por favor, informe a Observação." Enabled="false"
                                        runat="server" ValidationGroup="cadastro" InitialValue=""></asp:RequiredFieldValidator>
                                    <ajax:ValidatorCalloutExtender runat="server" ID="vceObservacao" TargetControlID="rfvObservacao"
                                        PopupPosition="TopRight">
                                    </ajax:ValidatorCalloutExtender>
                                </div>
                            </div>
                        </div>
                        <br />
                    </div>
                    <div class="row-fluid">
                        <span class="field-required" style="font-size: small"><em>*</em></span><span style="font-size: small"><em>Campos
                            de preenchimento obrigatório.</em></span>
                    </div>
                    <br />
                </div>
                <div class="span2">
                </div>
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlIncluirPendencia" runat="server" Visible="false">
        <div class="row-fluid">
            <div class="span2">
            </div>
            <div class="span8">
                <div class="widget">
                    <div class="widget-header">
                        <div class="title">
                            <strong>Cadastro de Pendência</strong></div>
                    </div>
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Descrição</label>
                                    <div class="controls">
                                        <%-- <asp:TextBox ID="txtDescricao" runat="server" CssClass="span10" MaxLength="150" CausesValidation="true"
                                            TextMode="MultiLine" ValidationGroup="cadastro"></asp:TextBox>--%>
                                        <asp:DropDownList ID="ddlDescricaoPendencia" AutoPostBack="false" runat="server"
                                            CssClass="input-xlarge span10">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="row-fluid">
                            <div class="span6">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Solicitado em</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDtSolicitacao" runat="server" CssClass="textInput" ErrorMessage="Por favor, entre com a data da viagem"
                                            Width="80px"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeDtSolicitacao" runat="server" AutoComplete="false"
                                            ClearMaskOnLostFocus="false" ClearTextOnInvalid="true" Mask="99/99/9999" MaskType="Date"
                                            TargetControlID="txtDtSolicitacao">
                                        </ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="ceDtSolicitacao" runat="server" TargetControlID="txtDtSolicitacao">
                                        </ajax:CalendarExtender>
                                    </div>
                                </div>
                            </div>
                            <div class="span6">
                                <div class="control-group">
                                    <label id="lblDtResposta" class="control-label">
                                        <span class="field-required"></span>Respondido em</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDtResposta" runat="server" CssClass="textInput" ErrorMessage="Por favor, entre com a data de retorno"
                                            ValidationGroup="cadastro" Width="80px"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeDtResposta" runat="server" AutoComplete="false" ClearMaskOnLostFocus="false"
                                            ClearTextOnInvalid="true" Mask="99/99/9999" MaskType="Date" TargetControlID="txtDtResposta">
                                        </ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="ceDtResposta" runat="server" TargetControlID="txtDtResposta">
                                        </ajax:CalendarExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid">
                        <span class="field-required" style="font-size: small"><em>*</em></span><span style="font-size: small"><em>Campos
                            de preenchimento obrigatório.</em></span>
                    </div>
                    <br />
                </div>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlCorregedoria" runat="server" Visible="false">
        <div class="row-fluid">
            <div class="span2">
            </div>
            <div class="span8">
                <div class="widget">
                    <div class="widget-header">
                        <div class="title">
                            <strong>Informe as Datas da Corregedoria</strong></div>
                    </div>
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid">
                            <div class="span6">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Data de Entrada</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDataEntrada" runat="server" ErrorMessage="Por favor, entre com a data de entrada"
                                            Width="80px"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeDataEntrada" runat="server" AutoComplete="false"
                                            ClearMaskOnLostFocus="false" ClearTextOnInvalid="true" Mask="99/99/9999" MaskType="Date"
                                            TargetControlID="txtDataEntrada">
                                        </ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="ceDataEntrada" runat="server" TargetControlID="txtDataEntrada">
                                        </ajax:CalendarExtender>
                                    </div>
                                </div>
                            </div>
                            <div class="span6">
                                <div class="control-group">
                                    <label id="Label1" class="control-label">
                                        <span class="field-required">*</span>Data de Saída</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDataSaida" runat="server" ErrorMessage="Por favor, entre com a data de saída"
                                            ValidationGroup="cadastro" Width="80px"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeDataSaida" runat="server" AutoComplete="false" ClearMaskOnLostFocus="false"
                                            ClearTextOnInvalid="true" Mask="99/99/9999" MaskType="Date" TargetControlID="txtDataSaida">
                                        </ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="ceDataSaida" runat="server" TargetControlID="txtDataSaida">
                                        </ajax:CalendarExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid">
                        <span class="field-required" style="font-size: small"><em>*</em></span><span style="font-size: small"><em>Campos
                            de preenchimento obrigatório.</em></span>
                    </div>
                    <br />
                </div>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlCadastroItens" runat="server" Visible="true">
        <div class="span2">
        </div>
        <asp:Label ID="lblIdPendencia" runat="server" Text="lblIdPendencia" Visible="False"></asp:Label>
        <div class="span8">
            <div class="widget">
                <div class="widget-header">
                    <div class="title">
                        <strong>Histórico de Pendências de Diárias</strong>
                        <asp:Button ID="btnNovaPendencia" runat="server" Text="Cadastrar Nova" CssClass="btn btn-primary btn-success pull-right"
                            OnClick="btnNovaPendencia_Click" UseSubmitBehavior="False" />
                    </div>
                </div>
                <div class="widget-body">
                    <div id="div1" style="width: 100%; overflow: scroll;" align="center">
                        <asp:UpdatePanel ID="uppn1" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="grdPendencia" runat="server" AutoGenerateColumns="False" DataKeyNames="IdPendenciaDiaria,IdServidorDiaria"
                                    PageSize="5" CssClass="table-condensed" AllowPaging="True" OnRowDataBound="grdPendencia_RowDataBound"
                                    EmptyDataText="Nenhuma Pendência cadastrada" OnPageIndexChanging="grdPendencia_PageIndexChanging">
                                    <EmptyDataTemplate>
                                        <div class="error" align="center">
                                            Nenhum Servidor cadastrado.</div>
                                    </EmptyDataTemplate>
                                    <Columns>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <cc1:GridViewRowSelector ID="GridViewRowSelector2" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle CssClass="text-center" />
                                            <ItemStyle CssClass="text-center" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="IdPendenciaDiaria" Visible="False" />
                                        <asp:BoundField HeaderText="Data Solicitação">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Descrição">
                                            <ItemTemplate>
                                                <div style="height: 30px; width: 400px; word-wrap: break-word; display: block; padding: 5px;
                                                    margin: 5px;">
                                                    <asp:Label ID="lblDescricao" runat="server" Text="xxxxxx"></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                            <ItemStyle VerticalAlign="Middle" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Data Resposta">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                    </Columns>
                                    <HeaderStyle BackColor="#e6f1fa" />
                                    <PagerSettings Visible="False" />
                                    <RowStyle CssClass="cursor-pointer" BackColor="#dddddd" />
                                    <AlternatingRowStyle BackColor="#f9f9f9" />
                                    <SelectedRowStyle BackColor="#FFF380" ForeColor="Black" Font-Bold="true" />
                                    <%-- HeaderStyle BackColor="#fbeaeb" / RowStyle - BackColor="#dddddd" / SelectedRowStyle BackColor="LightCyan" ForeColor="DarkBlue"--%>
                                </asp:GridView>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="container-fluid">
                        <div class="row-fluid">
                            <div class="pagination pagination-center" align="center">
                                <asp:Repeater ID="rptPagerPendencia" runat="server" OnItemCommand="rptPagerPendencia_ItemCommand">
                                    <HeaderTemplate>
                                        <ul>
                                            <%if (grdPendencia.PageIndex > 0)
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
                                        <li class='<%# Convert.ToInt32(Eval("Value")) == grdPendencia.PageIndex ? "active" : ""%>'>
                                            <asp:LinkButton ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandName="Select"
                                                CommandArgument='<%# Eval("Value") %>'></asp:LinkButton>
                                        </li>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <%if (grdPendencia.PageIndex < grdPendencia.PageCount - 1)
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
                    <div class="container-fluid">
                        <div class="span4">
                            <div class="control-group">
                                <div class="controls">
                                    <asp:CheckBox ID="cbxExcluirTodos" runat="server" CssClass="alinharControl" Text="Excluir Todos" />
                                </div>
                            </div>
                        </div>
                        <div class="btn-toolbar span8" style="margin: 0; text-align: right">
                            <div class="btn-group">
                                <asp:Button ID="btnEditarPendencia" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                                    Text="Editar" OnClick="btnEditarPendencia_Click" />
                            </div>
                            <div class="btn-group">
                                <asp:Button ID="btnExcluirPendencia" runat="server" CssClass="btn btn-danger" TabIndex="-1"
                                    Text="Excluir" OnClick="btnExcluirPendencia_Click" UseSubmitBehavior="False" />
                            </div>
                        </div>
                    </div>
                    <br />
                </div>
            </div>
        </div>
        <div class="span2">
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlBotoesPretacao" runat="server" Visible="true">
        <div class="row-fluid">
            <div class="span10">
                <div class="container-fluid">
                    <div class="btn-toolbar" style="margin: 0; text-align: right">
                        <div class="btn-group">
                            <asp:Button ID="btnSalvar" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                                Text="Gravar Análise" OnClick="btnSalvar_Click" />
                        </div>
                        <div class="btn-group">
                            <asp:Button ID="btnCancelar" runat="server" CssClass="btn  btn-toolbar" TabIndex="-1"
                                Text="Cancelar" OnClick="btnCancelar_Click" UseSubmitBehavior="False" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
    <uc2:BoxConfirmarExclusao ID="BoxConfirmarExclusao" OnExclusaoConfirmada="BoxConfirmarExclusao_Confirmada"
        runat="server" />
    <uc2:BoxConfirmarExclusao ID="BoxConfirmarExclusaoPend" OnExclusaoConfirmada="BoxConfirmarExclusaoPend_Confirmada"
        runat="server" />
</asp:Content>
