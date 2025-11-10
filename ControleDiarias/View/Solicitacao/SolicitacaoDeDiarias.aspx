<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="SolicitacaoDeDiarias.aspx.cs" Inherits="ControleDiarias.View.Solicitacao.SolicitacaoDeDiarias" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="Utilities" Namespace="Utilities" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/wucFiltroSolicitacaoDiariaOnline.ascx" TagName="wucFiltroSolicitacao"
    TagPrefix="uc1" %>
<%@ Register Src="~/UserControl/wucConfirmarExclusao.ascx" TagName="BoxConfirmarExclusao"
    TagPrefix="uc2" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Src="../../UserControl/wucConfirmarAcao.ascx" TagName="wucConfirmarAcao" TagPrefix="uc3" %>

<%--<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>--%>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=12.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnableScriptGlobalization="True"
        AsyncPostBackTimeout="1500">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>
            <asp:Label ID="lblTitulo" runat="server" Text="Solicitação de Diárias"></asp:Label>
            <asp:Button ID="btnInserirNovaSolicitacao" runat="server" Text="Cadastrar Nova" CssClass="btn btn-primary btn-success pull-right"
                OnClick="btnInserirNovaSolicitacao_Click" UseSubmitBehavior="False" TabIndex="1" />
        </h1>
    </div>
    <div class="clearfix">
    </div>
    <asp:Panel ID="pnlPesquisaSolicitacao" runat="server" Visible="true">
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
                                <%-- <asp:UpdatePanel ID="uppn2" runat="server">
                                    <ContentTemplate>--%>
                                <div class="control-group">
                                    <uc1:wucFiltroSolicitacao ID="FiltroSolicitacao" OnTextoAlter="FiltroSolicitacao_Texto"
                                        runat="server" />
                                </div>
                                <%--   </ContentTemplate>
                                </asp:UpdatePanel>--%>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="container-fluid">
                        <div class="row-fluid" style="vertical-align: middle">
                            <asp:Button ID="btnPesquisarSolicitacao" runat="server" Text="Pesquisar" CssClass="btn btn-primary pull-right"
                                OnClick="btnPesquisarSolicitacao_Click" />
                        </div>
                    </div>
                    <br />
                </div>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlListaSolicitacao" runat="server" Visible="true">
        <div class="span2">
        </div>
        <div class="span8">
            <div class="widget">
                <div class="widget-header">
                    <div class="title">
                        <strong>
                            <asp:Label ID="lblTituloGrid" runat="server" Text="Listagem de Solicitações"></asp:Label>
                        </strong>
                    </div>
                </div>
                <div class="widget-body">
                    <div id="div1" style="width: 100%; overflow: scroll;" align="center">
                        <asp:UpdatePanel ID="uppn" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="grdSolicitacao" runat="server" AutoGenerateColumns="False" DataKeyNames="IdSolicitacao"
                                    CssClass="table-condensed" AllowPaging="True" OnRowDataBound="grdSolicitacao_RowDataBound">
                                    <EmptyDataTemplate>
                                        <div class="error" align="center">
                                            Nenhuma Solicitação cadastrada.
                                       
                                        </div>
                                    </EmptyDataTemplate>
                                    <Columns>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <cc1:GridViewRowSelector ID="GridViewRowSelector1" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle CssClass="text-center" />
                                            <ItemStyle CssClass="text-center" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="IdSolicitacao" Visible="false" />
                                        <asp:BoundField HeaderText="Beneficiário" />
                                        <asp:BoundField HeaderText="Destino" />
                                        <asp:BoundField HeaderText="Saída" DataFormatString="{0:d}" NullDisplayText=" - " />
                                        <asp:BoundField HeaderText="Chegada" DataFormatString="{0:d}" NullDisplayText=" - " />
                                        <asp:BoundField HeaderText="Processo" Visible="false" />
                                    </Columns>
                                    <HeaderStyle BackColor="#e6f1fa" />
                                    <PagerSettings Visible="False" />
                                    <RowStyle CssClass="cursor-pointer" BackColor="#dddddd" />
                                    <AlternatingRowStyle BackColor="#f9f9f9" />
                                    <SelectedRowStyle BackColor="#FFF380" ForeColor="Black" Font-Bold="true" />
                                    <%-- HeaderStyle BackColor="#fbeaeb" / RowStyle - BackColor="#dddddd" / SelectedRowStyle BackColor="LightCyan" ForeColor="DarkBlue"--%>
                                </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="container-fluid">
                        <div class="row-fluid">
                            <div class="pagination pagination-center" align="center">
                                <asp:Repeater ID="rptPagerSolicitacao" runat="server" OnItemCommand="rptPagerSolicitacao_ItemCommand">
                                    <HeaderTemplate>
                                        <ul>
                                            <%if (grdSolicitacao.PageIndex > 0)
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
                                        <li class='<%# Convert.ToInt32(Eval("Value")) == grdSolicitacao.PageIndex ? "active" : ""%>'>
                                            <asp:LinkButton ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandName="Select"
                                                CommandArgument='<%# Eval("Value") %>'></asp:LinkButton>
                                        </li>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <%if (grdSolicitacao.PageIndex < grdSolicitacao.PageCount - 1)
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
                                <asp:Button ID="btnEditarSolicitacao" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                                    Text="Editar" OnClick="btnEditarSolicitacao_Click" />
                            </div>
                            <div class="btn-group">
                                <asp:Button ID="btnExcluirSolicitacao" runat="server" CssClass="btn btn-danger" TabIndex="-1"
                                    Text="Excluir" OnClick="btnExcluirSolicitacao_Click" UseSubmitBehavior="False" />
                            </div>
                            <div class="btn-group">
                                <asp:Button ID="btnPDF" runat="server" CssClass="btn btn-info" TabIndex="-1" Text="PDF"
                                    OnClick="btnPDF_Click" UseSubmitBehavior="False" />
                            </div>
                            <div class="btn-group">
                                <asp:Button ID="btnVoltarPesquisaSolicitacao" runat="server" CssClass="btn" TabIndex="-1"
                                    Text="Voltar para os Filtros" OnClick="btnVoltarPesquisaSolicitacao_Click" UseSubmitBehavior="False" />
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
                                    <label class="control-label">
                                        Servidor Beneficiário</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtServidorPesquisa" runat="server" CssClass="span8" OnTextChanged="txtServidorPesquisa_TextChanged"
                                            AutoPostBack="True" placeholder="DIGITE O NOME OU CPF DO SERVIDOR E PRESSIONE ENTER."></asp:TextBox>
                                        <asp:Panel ID="pnlListagem" Visible="false" runat="server">
                                            <asp:ListBox ID="lbxItens" CssClass="modalFrente span8" runat="server" DataTextField="Nome"
                                                DataValueField="Id" AutoPostBack="True" OnSelectedIndexChanged="lbxItens_SelectedIndexChanged"></asp:ListBox>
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
                                <asp:Button ID="btnPesquisar" runat="server" Text="Pesquisar" CssClass="btn btn-primary pull-right"
                                    OnClick="btnPesquisar_Click" TabIndex="1" />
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
    <asp:Panel ID="pnlCadastro" runat="server">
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
                            <strong>Cadastro do Beneficiário</strong>
                        </div>
                    </div>
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid ">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required"></span>Beneficiário</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtNomeServidor" runat="server" CssClass="span10" Text="" Enabled="False"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid ">
                            <div class="span8">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Matrícula</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtMatricula" runat="server" MaxLength="12" Style="text-align: left;"
                                            Text=""></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid ">
                            <div class="span8">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Cargo</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlCargoCad" runat="server" AppendDataBoundItems="true" CssClass="textInput"
                                            DataTextField="Descricao" DataValueField="IdCargo" AutoPostBack="True" OnSelectedIndexChanged="ddlCargoCad_SelectedIndexChanged">
                                            <asp:ListItem Text="SELECIONE UM CARGO" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                        <%-- <asp:TextBox ID="txtCargo" runat="server" CssClass="span9" Style="text-align: left;"
                                            Text=""></asp:TextBox> --%>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="OutrosCargos" class="row-fluid" runat="server">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Descrição do Cargo</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtCargo" CssClass="span10" runat="server" Text=""></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12 ">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Email</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtEmail" CssClass="span10" runat="server" Text=""></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Banco</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtBanco" CssClass="span10" runat="server" Text=""></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span5">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Agência</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtAgencia" Width="80px" runat="server" Text="" MaxLength="6"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="span5">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Conta</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtConta" Width="136px" runat="server" Text=""></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="widget-header">
                        <div class="title">
                            <strong>Informações da Viagem </strong>
                        </div>
                    </div>
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid ">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Destino</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDestino" runat="server" CssClass="span10" Text=""></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required span7">*</span>Motivo do Deslocamento</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtMotivo" runat="server" CssClass="span10" TextMode="MultiLine"
                                            MaxLength="610" placeholder="DESCREVA O MOTIVO DE FORMA RESUMIDA"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span5">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Data Saída</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDataSaida" ErrorMessage="Por favor, entre com a data da saída"
                                            runat="server" CssClass="textInput" Width="80px" AutoPostBack="True" OnTextChanged="txtDataSaida_TextChanged"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeDataSaida" MaskType="Date" ClearTextOnInvalid="true"
                                            Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
                                            TargetControlID="txtDataSaida"></ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="ceDataSaida" runat="server" TargetControlID="txtDataSaida"></ajax:CalendarExtender>
                                        <asp:RequiredFieldValidator Display="Dynamic" Text="*" ControlToValidate="txtDataSaida"
                                            ID="rfvDataSaida" ErrorMessage="Por favor, informe a Data da Saída" runat="server"
                                            ValidationGroup="cadastro" InitialValue=""></asp:RequiredFieldValidator>
                                        <ajax:ValidatorCalloutExtender runat="server" ID="vceDataSaida" TargetControlID="rfvDataSaida"
                                            PopupPosition="TopRight">
                                        </ajax:ValidatorCalloutExtender>
                                    </div>
                                </div>
                            </div>
                            <div class="span7">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Horário Saída</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlHrSaida" runat="server" AppendDataBoundItems="true" CssClass="textInput span4"
                                            DataTextField="Descricao" DataValueField="IdHrSaida" AutoPostBack="True" OnSelectedIndexChanged="ddlHrSaida_SelectedIndexChanged">
                                            <asp:ListItem Text="__" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtHrSaida" runat="server" CssClass="span3" Style="text-align: left;"
                                            Text="" AutoPostBack="True" Visible="False"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeHrSaida" runat="server" TargetControlID="txtHrSaida"
                                            ClearMaskOnLostFocus="false" InputDirection="LeftToRight" MaskType="None" Mask="99:99"
                                            AcceptAMPM="false"></ajax:MaskedEditExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span5">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Data Chegada</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDataChegada" ErrorMessage="Por favor, entre com a data da chegada"
                                            runat="server" CssClass="textInput" Width="80px" AutoPostBack="True" OnTextChanged="txtDataChegada_TextChanged"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeDataChegada" MaskType="Date" ClearTextOnInvalid="true"
                                            Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
                                            TargetControlID="txtDataChegada"></ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="ceDataChegada" runat="server" TargetControlID="txtDataChegada"></ajax:CalendarExtender>
                                        <asp:RequiredFieldValidator Display="Dynamic" Text="*" ControlToValidate="txtDataChegada"
                                            ID="rfvDataChegada" ErrorMessage="Por favor, informe a Data da Chegada" runat="server"
                                            ValidationGroup="cadastro" InitialValue=""></asp:RequiredFieldValidator>
                                        <ajax:ValidatorCalloutExtender runat="server" ID="vceDataChegada" TargetControlID="rfvDataChegada"
                                            PopupPosition="TopRight">
                                        </ajax:ValidatorCalloutExtender>
                                    </div>
                                </div>
                            </div>
                            <div class="span7">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Horário Chegada</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlHrChegada" runat="server" AppendDataBoundItems="true" CssClass="textInput span4"
                                            DataTextField="Descricao" DataValueField="IdHrChegada" AutoPostBack="True" OnSelectedIndexChanged="ddlHrChegada_SelectedIndexChanged">
                                            <asp:ListItem Text="__" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtHrChegada" CssClass="span3" runat="server" Text="" AutoPostBack="True"
                                            Visible="False"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeHrChegada" runat="server" TargetControlID="txtHrChegada"
                                            ClearMaskOnLostFocus="false" InputDirection="LeftToRight" MaskType="None" Mask="99:99"
                                            AcceptAMPM="false"></ajax:MaskedEditExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12 ">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Tipo de Diária</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlTipoDiariaCad" runat="server" AppendDataBoundItems="true"
                                            CssClass="textInput span8" DataTextField="Descricao" DataValueField="IdTipoDiaria"
                                            AutoPostBack="True" OnSelectedIndexChanged="ddlTipoDiariaCad_SelectedIndexChanged">
                                            <asp:ListItem Text="SELECIONE UM TIPO DE DIÁRIA" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid ">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Local da Viagem</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlTipoDeslocamentoCad" runat="server" AppendDataBoundItems="true"
                                            CssClass="textInput span8" DataTextField="Descricao" DataValueField="IdTipoDeslocamento"
                                            AutoPostBack="True" OnSelectedIndexChanged="ddlTipoDeslocamentoCad_SelectedIndexChanged">
                                            <asp:ListItem Text="SELECIONE UM TIPO DE DESLOCAMENTO" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="widget-header">
                        <div class="title">
                            <strong>Informações de Quantidades de Dias e Valor da Diária </strong>
                        </div>
                    </div>
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid">
                            <div class="span5">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required"></span>Origem da Verba</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlOrigemVerbaDiaria" CssClass="textInput" runat="server"
                                            AppendDataBoundItems="true" AutoPostBack="True"
                                            OnSelectedIndexChanged="ddlOrigemVerbaDiaria_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <%--<asp:TextBox ID="txtQtd" CssClass="span8" runat="server" Text="" type="number" step="0.5" min="0" max="100"></asp:TextBox>--%>
                                    </div>
                                </div>
                            </div>
                            <div class="row-fluid">
                                <div class="span12">
                                    <div class="control-group">
                                        <label class="control-label">
                                            <span class="field-required"></span>Quantidade</label>
                                        <div class="controls">
                                            <asp:TextBox ID="txtQtd" CssClass="span5" runat="server" Text="" Enabled="false"></asp:TextBox>
                                            <%--<asp:TextBox ID="txtQtd" CssClass="span8" runat="server" Text="" type="number" step="0.5" min="0" max="100"></asp:TextBox>--%>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row-fluid">
                                <div class="span12">
                                    <div class="control-group">
                                        <label class="control-label">
                                            <span class="field-required"></span>Valor Inicial</label>
                                        <div class="controls">
                                            <%-- <asp:TextBox ID="TextBox1" type="number" step="0.01" min="0" max="999999999999" CssClass="span4" runat="server" Text=""></asp:TextBox>--%>
                                            <asp:TextBox ID="txtValor" CssClass="span7" runat="server" Text="" Enabled="False"></asp:TextBox>

                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div id="dvValorAlterado" runat="server" class="row-fluid">
                                <div class="span12">
                                    <div class="control-group">
                                        <label class="control-label">
                                            <span class="field-required"></span>Valor Alterado</label>
                                        <div class="controls">
                                            <%-- <asp:TextBox ID="TextBox1" type="number" step="0.01" min="0" max="999999999999" CssClass="span4" runat="server" Text=""></asp:TextBox>--%>
                                            <asp:TextBox ID="txtValorAlterado" CssClass="span7" runat="server" Text="" Enabled="False"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid ">
                            <div class="span12">
                                <div class="control-group">
                                    <div class="controls">
                                        <asp:CheckBox ID="ckFora" runat="server" Style="text-align: center;" CssClass="alinharControl"
                                            Text="Acréscimo de 20%" AutoPostBack="True" OnCheckedChanged="ckFora_CheckedChanged" />
                                        <%--<asp:CheckBox ID="ckDentro" runat="server" Style="text-align: center;" CssClass="alinharControl"
                                            Text="Acréscimo de 30%" AutoPostBack="True" OnCheckedChanged="ckDentro_CheckedChanged" />--%>
                                        <asp:CheckBox ID="ckCusto20" runat="server" Style="text-align: center;" CssClass="alinharControl"
                                            Text="Apenas ajuda de custo de 20%" AutoPostBack="True" OnCheckedChanged="ckCusto20_CheckedChanged" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div runat="server" id="TituloDevolucao" class=" widget-header">
                        <div class="title">
                            <strong>Devolução </strong>
                        </div>
                    </div>
                    <div runat="server" id="CamposDevolucao" class=" widget-body form-horizontal">
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required"></span>Valor</label>
                                    <div class="controls">
                                        <%-- <asp:TextBox ID="TextBox1" type="number" step="0.01" min="0" max="999999999999" CssClass="span4" runat="server" Text=""></asp:TextBox>--%>
                                        <asp:TextBox ID="txtDevolucao" step="0.01" min="0" max="999999999999" CssClass="span5" runat="server" Text="" AutoPostBack="True" OnTextChanged="txtDevolucao_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required"></span>Motivo da
                                   
                                        <br />
                                        Devolução</label>
                                    <div class="controls">
                                        <asp:TextBox ID="MotivoDevolucao" runat="server" CssClass="span10" TextMode="MultiLine"
                                            MaxLength="610" placeholder="DESCREVA O MOTIVO DE FORMA RESUMIDA" OnTextChanged="MotivoDevolucao_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required"></span>Data da Devolução</label>
                                    <div class="controls">
                                        <asp:TextBox ID="DataDevolucao" ErrorMessage="Por favor, entre com a data da devolução"
                                            runat="server" CssClass="textInput" Width="80px" AutoPostBack="True" OnTextChanged="DataDevolucao_TextChanged"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeDataDevolucao" MaskType="Date" ClearTextOnInvalid="true"
                                            Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
                                            TargetControlID="DataDevolucao"></ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="ceDataDevolucao" runat="server" TargetControlID="DataDevolucao"></ajax:CalendarExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="widget-header">
                        <div class="title">
                            <strong>Centro de Custo</strong>
                        </div>
                    </div>
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <div class=" control-group">
                                        <div class="controls">
                                            <span class="field-required">*</span>
                                            <asp:CheckBox ID="ckUnidade" runat="server" Text="Unidade Central ou SRE" CssClass=" alinharControl" AutoPostBack="True" Checked="True" OnCheckedChanged="ckUnidade_CheckedChanged" />
                                        </div>
                                    </div>
                                </div>
                                <di v id="dvEscola" class="control-group">
                                    <div class="control-group">
                                        <label class="control-label">
                                            <span class="field-required">*</span>Escola</label>
                                        <div class="controls">
                                            <asp:TextBox ID="txtCentroCusto" CssClass="span10" runat="server" AutoPostBack="True" OnTextChanged="txtCentroCusto_TextChanged" Enabled="False"></asp:TextBox>
                                            <asp:Button ID="btnTodos" runat="server" Text="Todos" CssClass="btn btn-small " OnClick="todos_Click" Enabled="False" />
                                        </div>
                                    </div>
                                    <div class="control-group">
                                        <div class="controls">
                                            <asp:Button ID="incluirCentroCusto" runat="server" Text="+" UseSubmitBehavior="False" Visible="False" OnClick="incluirCentroCusto_Click" CssClass="btn btn-mini" />
                                            <ajax:ComboBox ID="ddlCentroCusto" runat="server" AutoPostBack="True" DropDownStyle="DropDownList" Visible="False" CssClass="comboBoxAjax " OnSelectedIndexChanged="ddlCentroCusto_SelectedIndexChanged"></ajax:ComboBox>
                                        </div>
                                        <div class="controls listaCentroCusto">
                                            <asp:CheckBoxList ID="ckCentroCusto" CssClass="alinharControl span10" runat="server" AppendDataBoundItems="True" AutoPostBack="True" OnSelectedIndexChanged="chkCentroCusto_SelectedIndexChanged" OnTextChanged="chkCentroCusto_TextChanged"></asp:CheckBoxList>
                                        </div>
                                        <div class="row-fluid">
                                            <div class="span12">
                                                <div class="control-group">
                                                    <label class="control-label">
                                                        Código Centro de Custos</label>
                                                    <div class="controls">
                                                        <asp:TextBox ID="txtCodigoCentroCustos" CssClass="span10" runat="server"
                                                            placeholder="Ex: CC-2024-001" MaxLength="50"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row-fluid">
                                            <div class="span12">
                                                <div class="control-group">
                                                    <label class="control-label">
                                                        Nome Centro de Custos</label>
                                                    <div class="controls">
                                                        <asp:TextBox ID="txtNomeCentroCustos" CssClass="span10" runat="server"
                                                            placeholder="Ex: Projeto Educação 2024" MaxLength="255"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row-fluid">
                                            <div class="span12">
                                                <div class="control-group">
                                                    <label class="control-label">
                                                        Código SIARHES</label>
                                                    <div class="controls">
                                                        <asp:TextBox ID="txtCodigoSIARHES" CssClass="span10" runat="server"
                                                            placeholder="Ex: SIA-2024-XYZ" MaxLength="50"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </di>
                            </div>
                        </div>
                    </div>

                    <div class="widget-header">
                        <div class="title">
                            <strong>Autorização </strong>
                        </div>
                    </div>
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid ">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Subsecretaria</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlSubsecretaria" runat="server" CssClass="input-xlarge span6"
                                            DataTextField="Nome" DataValueField="IdSubsecretaria" AppendDataBoundItems="true">
                                            <asp:ListItem Text="SELECIONE UMA SUBSECRETARIA" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid">
                        <span class="field-required" style="font-size: small"><em>*</em></span><span style="font-size: small"><em>Campos
                            de preenchimento obrigatório.</em></span>
                    </div>
                    <div class="row-fluid">
                        <div class="span12">
                            <div class="container-fluid">
                                <div class="btn-toolbar" style="margin: 0; text-align: right">
                                    <div class="btn-group">
                                        <asp:Button ID="btnSalvar" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                                            Text="Solicitar" OnClick="btnSalvar_Click" />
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
    <asp:Panel ID="pnlRelatorio" runat="server" Visible="True">
        <div class="span2">
        </div>
        <div class="span8">
            <rsweb:ReportViewer ID="ReportViewer" runat="server" Font-Names="Verdana" Font-Size="8pt"
                ShowPrintButton="false" InteractiveDeviceInfos="(Collection)" Style="margin-left: 0px"
                WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Width="830px" Height="600px">
                <LocalReport ReportPath="View/Solicitacao/SolicitacaoDeDiarias.rdlc">
                    <DataSources>
                        <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="ControleDiariasDataSet" />
                    </DataSources>
                </LocalReport>
            </rsweb:ReportViewer>
        </div>
        <div class="span2">
        </div>
    </asp:Panel>
    <uc2:BoxConfirmarExclusao ID="BoxConfirmarExclusaoSolicitacao" OnExclusaoConfirmada="BoxConfirmarExclusaoSolicitacao_Confirmada"
        runat="server" />
    <uc3:wucConfirmarAcao ID="BoxConfirmarSolicitacao" OnAcaoConfirmada="BoxConfirmarSolicitacao_Confirmada" runat="server" />
</asp:Content>
