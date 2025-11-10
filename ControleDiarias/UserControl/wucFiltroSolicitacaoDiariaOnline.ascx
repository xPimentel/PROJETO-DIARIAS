<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucFiltroSolicitacaoDiariaOnline.ascx.cs"
    Inherits="ControleDiarias.UserControl.wucFiltroSolicitacaoDiariaOnline" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%--Titulo--%>
<div class="row-fluid">
    <div class="span2">
        <div class="control-group">
            <label class="control-label">
                <em><strong>Selecione o Filtro:</strong></em></label>
        </div>
    </div>
    <div class="span10">
    </div>
</div>
<%--Opção de Solicitções--%>
<div class="row-fluid">
    <div class="span3">
        <div class="control-group">
            <label class="control-label">
                Solicitações</label>
        </div>
    </div>
    <div class="span8">
        <asp:DropDownList ID="ddlOpcao" runat="server" AppendDataBoundItems="true" DataTextField="Nome"
            DataValueField="IdOpcao" CssClass="span10">
            <asp:ListItem Text="SELECIONE UMA OPÇÃO" Value="0"></asp:ListItem>
        </asp:DropDownList>
    </div>
</div>
<%--Servidor--%>
<div class="row-fluid">
    <div class="span3">
        <div class="control-group">
            <label class="control-label">
                Servidor</label>
        </div>
    </div>
    <div class="span8">
        <asp:TextBox ID="txtBusca" runat="server" CssClass="span10" OnTextChanged="txtBusca_TextChanged"
            AutoPostBack="true" 
            placeholder="NOME OU CPF DO SERVIDOR E PRESSIONE ENTER."></asp:TextBox>
        <asp:Panel ID="pnlListagem" runat="server">
            <asp:ListBox ID="lbxItens" CssClass="modalFrente span10" runat="server" DataTextField="Nome"
                DataValueField="Id" AutoPostBack="True" OnSelectedIndexChanged="lbxItens_SelectedIndexChanged">
            </asp:ListBox>
        </asp:Panel>
    </div>
</div>
<%--Filtro Período--%>
<div class="row-fluid">
    <div class="span12">
        <div class="control-group">
            <label class="control-label">
                Período da Viagem</label>
            <div class="controls">
                <asp:RadioButton ID="rbPeriodoDefinido" Text="" runat="server" Checked="True" OnCheckedChanged="radioButton_CheckedChanged"
                    AutoPostBack="True" />
                <asp:DropDownList CssClass="input-xlarge span4" ID="ddlPeriodoSimples" runat="server">
                    <asp:ListItem Value="0">Todos</asp:ListItem>
                    <asp:ListItem Value="1">Hoje</asp:ListItem>
                    <asp:ListItem Value="2">Esta semana</asp:ListItem>
                    <asp:ListItem Value="3">Semana passada</asp:ListItem>
                    <asp:ListItem Value="4">Este mês</asp:ListItem>
                    <asp:ListItem Value="5">Mês passado</asp:ListItem>
                    <asp:ListItem Value="6">Últimos três meses</asp:ListItem>
                </asp:DropDownList>
            </div>
            <br />
            <div class="controls">
                <asp:RadioButton ID="rbPeriodoCustomisado" runat="server" OnCheckedChanged="radioButton_CheckedChanged"
                    AutoPostBack="True" />
                <asp:TextBox ID="txtDataPesquisaInicio" runat="server" CssClass="datepicker span2"></asp:TextBox>
                a
                <asp:TextBox ID="txtDataPesquisaFim" runat="server" CssClass="datepicker span2"></asp:TextBox>
            </div>
        </div>
    </div>
</div>
<ajaxToolkit:MaskedEditExtender ID="meeDataPesquisaInicio" MaskType="Date" ClearTextOnInvalid="true"
    Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
    TargetControlID="txtDataPesquisaInicio">
</ajaxToolkit:MaskedEditExtender>
<ajaxToolkit:CalendarExtender ID="ceDataPesquisaInicio" runat="server" TargetControlID="txtDataPesquisaInicio"
    Format="dd/MM/yyyy">
</ajaxToolkit:CalendarExtender>
<ajaxToolkit:MaskedEditExtender ID="meeDataPesquisaFim" MaskType="Date" ClearTextOnInvalid="true"
    Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
    TargetControlID="txtDataPesquisaFim">
</ajaxToolkit:MaskedEditExtender>
<ajaxToolkit:CalendarExtender ID="ceDataPesquisaFim" runat="server" TargetControlID="txtDataPesquisaFim"
    Format="dd/MM/yyyy">
</ajaxToolkit:CalendarExtender>
