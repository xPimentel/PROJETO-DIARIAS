<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="CadastrarProcessoDiaria.aspx.cs" Inherits="ControleDiarias.View.Controle.CadastrarProcessoDiaria" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="Utilities" Namespace="Utilities" TagPrefix="cc1" %>

<%@ Register Src="~/UserControl/wucFiltroDiaria.ascx" TagName="wucFiltroDiaria" TagPrefix="uc1" %>
<%@ Register Src="~/UserControl/wucConfirmarExclusao.ascx" TagName="BoxConfirmarExclusao" TagPrefix="uc2" %>
<%@ Register Src="~/UserControl/wucConfirmarAcao.ascx" TagName="BoxConfirmarAcao" TagPrefix="uc3" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnableScriptGlobalization="True"
        AsyncPostBackTimeout="1500">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>
            <asp:Label ID="lblTitulo" runat="server" Text="Pesquisa de Processo - Diárias Solicitadas"></asp:Label>
            <asp:Button ID="btnInserirNovoProcesso" runat="server" Text="Cadastrar Novo" CssClass="btn btn-primary btn-success pull-right"
                OnClick="btnInserirNovoProcesso_Click" UseSubmitBehavior="False" />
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
                            <div class="span12">
                                <div class="control-group">
                                    <uc1:wucFiltroDiaria ID="FiltroDiaria" runat="server" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="container-fluid">
                        <div class="row-fluid" style="vertical-align: middle">
                            <asp:Button ID="btnPesquisarProcesso" runat="server" Text="Pesquisar" CssClass="btn btn-primary pull-right"
                                OnClick="btnPesquisarProcesso_Click" />
                        </div>
                    </div>
                    <br />
                </div>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlCadastroProcesso" runat="server">
        <div class="row-fluid">
            <div class="span2">
            </div>
            <asp:Label ID="lblIdDiaria" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblIdServidor" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblProcessoPesq" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblServidorDiaria" runat="server" Visible="False">0</asp:Label>
            <asp:Label ID="lblIdSolicitacao" runat="server" Visible="False"></asp:Label>
            <div class="span8">
                <div class="widget">
                    <div class="widget-header">
                        <div class="title">
                            <%-- <strong>Cadastro</strong></div> --%>
                            <strong>
                                <asp:Label ID="lblCadastroProcesso" runat="server" Text="Cadastro"></asp:Label>
                            </strong>
                        </div>
                    </div>
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid ">
                            <div class="span8">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Processo</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtProcesso" runat="server" CssClass="textInput" MaxLength="10" Style="text-align: left;"
                                            Text="" Width="90px"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span8">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Gerência</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlGerencia" runat="server" CssClass="textInput span10" DataTextField="Nome"
                                            DataValueField="IdGerencia" AppendDataBoundItems="true">
                                            <asp:ListItem Value="0" Text="SELECIONE UMA GERÊNCIA"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator Display="Dynamic" Text="*" ControlToValidate="ddlGerencia"
                                            ID="rfvGerencia" ErrorMessage="Por favor, selecione uma Gerência" runat="server"
                                            ValidationGroup="cadastro" InitialValue="0"></asp:RequiredFieldValidator>
                                        <ajax:ValidatorCalloutExtender runat="server" ID="vceGerencia" TargetControlID="rfvGerencia"
                                            PopupPosition="TopRight">
                                        </ajax:ValidatorCalloutExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span8">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Tipo de Diária</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlTipoDiaria" runat="server" CssClass="textInput span10" DataTextField="Descricao"
                                            DataValueField="IdTipoDiaria" AppendDataBoundItems="true">
                                            <asp:ListItem Value="0" Text="SELECIONE UM TIPO DE DIÁRIA"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator Display="Dynamic" Text="*" ControlToValidate="ddlGerencia"
                                            ID="rfvTipoDiaria" ErrorMessage="Por favor, selecione um Tipo de Diária" runat="server"
                                            ValidationGroup="cadastro" InitialValue="0"></asp:RequiredFieldValidator>
                                        <ajax:ValidatorCalloutExtender runat="server" ID="vceTipoDiaria" TargetControlID="rfvTipoDiaria"
                                            PopupPosition="TopRight">
                                        </ajax:ValidatorCalloutExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span6">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Data da Viagem</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDataViagem" ErrorMessage="Por favor, entre com a data da viagem"
                                            runat="server" CssClass="textInput" Width="80px"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeDataViagem" MaskType="Date" ClearTextOnInvalid="true"
                                            Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
                                            TargetControlID="txtDataViagem"></ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="ceDataViagem" runat="server" TargetControlID="txtDataViagem"></ajax:CalendarExtender>
                                        <asp:RequiredFieldValidator Display="Dynamic" Text="*" ControlToValidate="txtDataViagem"
                                            ID="rfvDataViagem" ErrorMessage="Por favor, informe a Data da Viagem" runat="server"
                                            ValidationGroup="cadastro" InitialValue=""></asp:RequiredFieldValidator>
                                        <ajax:ValidatorCalloutExtender runat="server" ID="vceDataViagem" TargetControlID="rfvDataViagem"
                                            PopupPosition="TopRight">
                                        </ajax:ValidatorCalloutExtender>
                                    </div>
                                </div>
                            </div>
                            <div class="span6">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Data de Retorno</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDataRetorno" ErrorMessage="Por favor, entre com a data de retorno"
                                            runat="server" CssClass="textInput" ValidationGroup="cadastro" Width="80px"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeDataRetorno" MaskType="Date" ClearTextOnInvalid="true"
                                            Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
                                            TargetControlID="txtDataRetorno"></ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="ceDataRetorno" runat="server" TargetControlID="txtDataRetorno"></ajax:CalendarExtender>
                                        <asp:RequiredFieldValidator Display="Dynamic" Text="*" ControlToValidate="txtDataRetorno"
                                            ID="rfvDataRetorno" ErrorMessage="Por favor, informe a Data de Retorno" runat="server"
                                            ValidationGroup="cadastro" InitialValue=""></asp:RequiredFieldValidator>
                                        <ajax:ValidatorCalloutExtender runat="server" ID="vceDataRetorno" TargetControlID="rfvDataRetorno"
                                            PopupPosition="TopRight">
                                        </ajax:ValidatorCalloutExtender>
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
                                <asp:Button ID="btnSalvarProcesso" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                                    Text="Gravar" OnClick="btnSalvarProcesso_Click" />
                            </div>
                            <div class="btn-group">
                                <asp:Button ID="btnCancelarProcesso" runat="server" CssClass="btn" TabIndex="-1"
                                    Text="Voltar para os Filtros" OnClick="btnCancelarProcesso_Click" UseSubmitBehavior="False" />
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
    <asp:Panel ID="pnlCadastroDiaria" runat="server">
        <div class="row-fluid">
            <div class="span2">
            </div>
            <div class="span8">
                <div class="widget">
                    <div class="widget-header">
                        <div class="title">
                            <strong>
                                <asp:Label ID="lblCadastroDiaria" runat="server" Text="Cadastro"></asp:Label>
                            </strong>
                        </div>
                    </div>
                    <div class="widget-body form-horizontal">
                        <div id="divCod" runat="server" visible="false" class="row-fluid">
                            <div class="span10">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required"></span>Código Solicitação</label>
                                    <div class="controls">
                                        <asp:RadioButton ID="rbCod" Text="" runat="server" AutoPostBack="True" OnCheckedChanged="rbCod_CheckedChanged" />
                                        <asp:TextBox ID="txtCod" runat="server" CssClass="textInput span4" Style="text-align: left;"
                                            Enabled="true" Text="" AutoPostBack="True" OnTextChanged="txtCod_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="divGerencia" runat="server" visible="false" class="row-fluid">
                            <div class="span10">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required"></span>Gerência</label>
                                    <div class="controls">
                                        <asp:RadioButton ID="rbGerencia" Text="" runat="server" AutoPostBack="True" OnCheckedChanged="rbGerencia_CheckedChanged" />
                                        <asp:DropDownList ID="ddlGerenciaParticipante" runat="server" AppendDataBoundItems="true"
                                            CssClass="textInput span10" DataTextField="Nome" DataValueField="IdGerencia"
                                            Enabled="False" OnSelectedIndexChanged="ddlGerenciaParticipante_SelectedIndexChanged"
                                            AutoPostBack="True">
                                            <asp:ListItem Text="SELECIONE UMA GERÊNCIA" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator Display="Dynamic" Text="*" ControlToValidate="ddlGerenciaParticipante"
                                            ID="rfvGerenciaParticipante" ErrorMessage="Por favor, selecione um Servidor"
                                            runat="server" ValidationGroup="cadastro" InitialValue="0"></asp:RequiredFieldValidator>
                                        <ajax:ValidatorCalloutExtender runat="server" ID="vceGerenciaParticipante" TargetControlID="rfvGerenciaParticipante"
                                            PopupPosition="TopRight">
                                        </ajax:ValidatorCalloutExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span10">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required"></span>Servidor</label>
                                    <div class="controls">
                                        <asp:RadioButton ID="rbServidor" Text="" runat="server" AutoPostBack="True" OnCheckedChanged="rbServidor_CheckedChanged" />
                                        <asp:DropDownList ID="ddlServidorParticipante" runat="server" AppendDataBoundItems="true"
                                            CssClass="textInput span10" DataTextField="Nome" DataValueField="IdServidor"
                                            Enabled="False" OnSelectedIndexChanged="ddlServidorParticipante_SelectedIndexChanged"
                                            AutoPostBack="True">
                                            <asp:ListItem Text="SELECIONE UM SERVIDOR" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator Display="Dynamic" Text="*" ControlToValidate="ddlServidorParticipante"
                                            ID="rfvServidorParticipante" ErrorMessage="Por favor, selecione um Servidor"
                                            runat="server" ValidationGroup="cadastro" InitialValue="0"></asp:RequiredFieldValidator>
                                        <ajax:ValidatorCalloutExtender runat="server" ID="vceServidorParticipante" TargetControlID="rfvServidorParticipante"
                                            PopupPosition="TopRight">
                                        </ajax:ValidatorCalloutExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span10">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Prestou Conta</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlPrestouContaParticipante" runat="server" AppendDataBoundItems="true"
                                            CssClass="textInput span10" DataTextField="Descricao" DataValueField="IdTipoPrestouConta"
                                            AutoPostBack="false">
                                            <asp:ListItem Text="SELECIONE UM TIPO DE PRESTAÇÃO DE CONTA" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator Display="Dynamic" Text="*" ControlToValidate="ddlPrestouContaParticipante"
                                            ID="rfvPrestouContaParticipante" ErrorMessage="Por favor, selecione um Tipo de Prestação de Conta"
                                            runat="server" ValidationGroup="cadastro" InitialValue="0"></asp:RequiredFieldValidator>
                                        <ajax:ValidatorCalloutExtender runat="server" ID="vcePrestouContaParticipante" TargetControlID="rfvPrestouContaParticipante"
                                            PopupPosition="TopRight">
                                        </ajax:ValidatorCalloutExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="divData" runat="server" visible="false" class="row-fluid">
                            <div class="span6">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Data da Viagem</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDataViagemServidor" ErrorMessage="Por favor, entre com a data da viagem"
                                            runat="server" CssClass="textInput" Width="80px"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeDataViagemServidor" MaskType="Date" ClearTextOnInvalid="true"
                                            Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
                                            TargetControlID="txtDataViagemServidor"></ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="ceDataViagemServidor" runat="server" TargetControlID="txtDataViagemServidor"></ajax:CalendarExtender>
                                        <asp:RequiredFieldValidator Display="Dynamic" Text="*" ControlToValidate="txtDataViagemServidor"
                                            ID="rfvDataViagemServidor" ErrorMessage="Por favor, informe a Data da Viagem"
                                            runat="server" ValidationGroup="cadastro" InitialValue=""></asp:RequiredFieldValidator>
                                        <ajax:ValidatorCalloutExtender runat="server" ID="vceDataViagemServidor" TargetControlID="rfvDataViagemServidor"
                                            PopupPosition="TopRight">
                                        </ajax:ValidatorCalloutExtender>
                                    </div>
                                </div>
                            </div>
                            <div class="span6">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required">*</span>Data de Retorno</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDataRetornoServidor" ErrorMessage="Por favor, entre com a data de retorno"
                                            runat="server" CssClass="textInput" ValidationGroup="cadastro" Width="80px"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeDataRetornoServidor" MaskType="Date" ClearTextOnInvalid="true"
                                            Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
                                            TargetControlID="txtDataRetornoServidor"></ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="ceDataRetornoServidor" runat="server" TargetControlID="txtDataRetornoServidor"></ajax:CalendarExtender>
                                        <asp:RequiredFieldValidator Display="Dynamic" Text="*" ControlToValidate="txtDataRetornoServidor"
                                            ID="rfvDataRetornoServidor" ErrorMessage="Por favor, informe a Data de Retorno"
                                            runat="server" ValidationGroup="cadastro" InitialValue=""></asp:RequiredFieldValidator>
                                        <ajax:ValidatorCalloutExtender runat="server" ID="vceDataRetornoServidor" TargetControlID="rfvDataRetornoServidor"
                                            PopupPosition="TopRight">
                                        </ajax:ValidatorCalloutExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid">
                        <div id="dvListaSolicitacao" runat="server" visible="false" class="row-fluid">
                            <div class="widget-header">
                                <div class="title">
                                    <strong>Listagem de Solicitações</strong>
                                </div>
                            </div>
                            <div class="widget-body form-horizontal">
                                <div id="div2" style="width: 100%; overflow: scroll;" align="center">
                                    <asp:UpdatePanel ID="uppn" runat="server">
                                        <ContentTemplate>
                                            <asp:GridView ID="grdSolicitacao" runat="server" AutoGenerateColumns="False" DataKeyNames="IdSolicitacao"
                                                CssClass="table-condensed" AllowPaging="True" OnRowDataBound="grdSolicitacao_RowDataBound">
                                                <EmptyDataTemplate>
                                                    <div class="error" align="center">
                                                        Nenhuma Solicitação de Diária cadastrada.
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
                                                    <asp:BoundField HeaderText="Código" DataField="IdSolicitacao" Visible="true">
                                                        <ItemStyle Font-Bold="True" HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Servidor" DataField="Servidor">
                                                        <ItemStyle Font-Size="Small" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Destino" DataField="Destino">
                                                        <ItemStyle Font-Size="Small" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Viagem" DataField="DataViagem" DataFormatString="{0:d}"
                                                        NullDisplayText=" - " />
                                                    <asp:BoundField HeaderText="Retorno" DataField="DataChegada" DataFormatString="{0:d}"
                                                        NullDisplayText=" - " Visible="false" />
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
                                <div class="widget-body form-horizontal">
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
                                    <asp:Button ID="btnSalvarDiaria" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                                        Text="Gravar" OnClick="btnSalvarDiaria_Click" />
                                </div>
                                <div class="btn-group">
                                    <asp:Button ID="Button2" runat="server" CssClass="btn" TabIndex="-1" Text="Cancelar"
                                        OnClick="btnCancelar_Click" UseSubmitBehavior="False" />
                                </div>
                            </div>
                        </div>
                        <br />
                    </div>
                </div>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlListaProcesso" runat="server" Visible="true">
        <div class="span2">
        </div>
        <div class="span8">
            <div class="widget">
                <div class="widget-header">
                    <div class="title">
                        <strong>Listagem </strong>
                    </div>
                </div>
                <div class="widget-body">
                    <div id="divdatagrid1" style="width: 100%; overflow: scroll;" align="center">
                        <asp:UpdatePanel ID="uppn1" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="grdDiarias" runat="server" AutoGenerateColumns="False" DataKeyNames="IdDiaria"
                                    PageSize="5" CssClass="table-condensed" AllowPaging="True" OnRowDataBound="grdDiarias_RowDataBound">
                                    <EmptyDataTemplate>
                                        <div class="error" align="center">
                                            Nenhum Processo de Diária cadastrado.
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
                                        <asp:BoundField DataField="IdDiaria" Visible="false" />
                                        <asp:BoundField HeaderText="Processo" DataField="Processo" />
                                        <asp:BoundField HeaderText="Viagem" DataField="DataViagem" DataFormatString="{0:d}"
                                            NullDisplayText=" - " />
                                        <asp:BoundField HeaderText="Retorno" DataField="DataRetorno" DataFormatString="{0:d}"
                                            NullDisplayText=" - " />
                                        <asp:BoundField HeaderText="Servidor" />
                                        <asp:BoundField HeaderText="Gerencia" />
                                        <asp:BoundField HeaderText="Tipo" />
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
                </div>
                <div class="container-fluid">
                    <div class="row-fluid">
                        <div class="pagination pagination-center" align="center">
                            <asp:Repeater ID="rptPagerProcesso" runat="server" OnItemCommand="rptPagerProcesso_ItemCommand">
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
                            <asp:Button ID="btnEditarProcesso" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                                Text="Editar" OnClick="btnEditarProcesso_Click" />
                        </div>
                        <div class="btn-group">
                            <asp:Button ID="btnExcluirProcesso" runat="server" CssClass="btn btn-danger" TabIndex="-1"
                                Text="Excluir" OnClick="btnExcluirProcesso_Click" UseSubmitBehavior="False" />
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
        <div class="span2">
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlListaDiaria" runat="server" Visible="true">
        <div class="span2">
        </div>
        <div class="span8">
            <div class="widget">
                <div class="widget-header">
                    <div class="title">
                        <strong>Listagem de Servidores Participantes</strong>
                        <asp:Button ID="btnNovaDiaria" runat="server" Text="Cadastrar Novo" CssClass="btn btn-primary btn-success pull-right"
                            OnClick="btnNovaDiaria_Click" UseSubmitBehavior="False" />
                    </div>
                </div>
                <div class="widget-body">
                    <div id="div1" style="width: 100%; overflow: scroll;" align="center">
                        <asp:UpdatePanel ID="uppn2" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="False" DataKeyNames="IdServidorDiaria"
                                    CssClass="table-condensed" AllowPaging="True" OnRowDataBound="gvDetails_RowDataBound">
                                    <EmptyDataTemplate>
                                        <div class="error" align="center">
                                            Nenhum Servidor cadastrado.
                                        </div>
                                    </EmptyDataTemplate>
                                    <Columns>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <cc1:GridViewRowSelector ID="GridViewRowSelector2" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle CssClass="text-center" />
                                            <ItemStyle CssClass="text-center" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="IdServidorDiaria" Visible="false" />
                                        <asp:BoundField HeaderText="Código">
                                            <ItemStyle Font-Bold="True" HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Servidor">
                                            <ItemStyle Font-Size="Small" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Prestou Conta" />
                                        <asp:BoundField HeaderText="Viagem" DataFormatString="{0:d}" NullDisplayText=" - " />
                                        <asp:BoundField HeaderText="Retorno" DataFormatString="{0:d}" NullDisplayText=" - " />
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
                </div>
                <div class="container-fluid">
                    <div class="row-fluid">
                        <div class="pagination pagination-center" align="center">
                            <asp:Repeater ID="rptPagerDiaria" runat="server" OnItemCommand="rptPagerDiaria_ItemCommand">
                                <HeaderTemplate>
                                    <ul>
                                        <%if (gvDetails.PageIndex > 0)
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
                                    <li class='<%# Convert.ToInt32(Eval("Value")) == gvDetails.PageIndex ? "active" : ""%>'>
                                        <asp:LinkButton ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandName="Select"
                                            CommandArgument='<%# Eval("Value") %>'></asp:LinkButton>
                                    </li>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <%if (gvDetails.PageIndex < gvDetails.PageCount - 1)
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
                            <asp:Button ID="btnEditarDiaria" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                                Text="Editar" OnClick="btnEditarDiaria_Click" />
                        </div>
                        <div class="btn-group">
                            <asp:Button ID="btnExcluirDiaria" runat="server" CssClass="btn btn-danger" TabIndex="-1"
                                Text="Excluir" OnClick="btnExcluirDiaria_Click" UseSubmitBehavior="False" />
                        </div>
                    </div>
                </div>
                <br />
            </div>
        </div>
        <div class="span2">
        </div>
    </asp:Panel>
    <uc2:BoxConfirmarExclusao ID="BoxConfirmarExclusaoProcesso" OnExclusaoConfirmada="BoxConfirmarExclusaoProcesso_Confirmada" runat="server" />
    <uc2:BoxConfirmarExclusao ID="BoxConfirmarExclusaoDiaria" OnExclusaoConfirmada="BoxConfirmarExclusaoDiaria_Confirmada" runat="server" />
    <uc3:BoxConfirmarAcao ID="BoxConfirmarServidor" OnAcaoConfirmada="BoxConfirmarServidor_Confirmada" runat="server" />

</asp:Content>
