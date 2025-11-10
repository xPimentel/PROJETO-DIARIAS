<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucFiltroDiaria.ascx.cs"
    Inherits="ControleDiarias.UserControl.wucFiltroDiaria" %>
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
<%--Processo--%>
<div class="row-fluid">
    <div class="span4">
        <div class="control-group">
            <label class="control-label">
                Processo</label>
            <div class="controls">
                <asp:RadioButton ID="rbProcesso" Text="" runat="server" AutoPostBack="True" 
                    oncheckedchanged="rbProcesso_CheckedChanged" />
            </div>
        </div>
    </div>
    <div class="span8">
        <asp:TextBox ID="txtProcessoPesquisa" runat="server" MaxLength="10" Width="100px"></asp:TextBox>
    </div>
</div>
<%--Gerencia--%>
<div class="row-fluid">
    <div class="span4">
        <div class="control-group">
            <label class="control-label">
                Gerência</label>
            <div class="controls">
                <asp:RadioButton ID="rbGerencia" Text="" runat="server" AutoPostBack="True" 
                    oncheckedchanged="rbGerencia_CheckedChanged" />
            </div>
        </div>
    </div>
    <div class="span8">
        <asp:DropDownList ID="ddlGerenciaPesquisa" runat="server" AppendDataBoundItems="true"
            DataTextField="Nome" DataValueField="IdGerencia" CssClass="span10" 
            Enabled="False">
            <asp:ListItem Text="SELECIONE UMA GERÊNCIA" Value="0"></asp:ListItem>
        </asp:DropDownList>
    </div>
</div>
<%--Servidor--%>
<div class="row-fluid">
    <div class="span4">
        <div class="control-group">
            <label class="control-label">
                Servidor</label>
            <div class="controls">
                <asp:RadioButton ID="rbServidor" Text="" runat="server" AutoPostBack="True" 
                    oncheckedchanged="rbServidor_CheckedChanged" />
            </div>
        </div>
    </div>
    <div class="span8">
        <asp:DropDownList ID="ddlServidorPesquisa" runat="server" AppendDataBoundItems="true"
            DataTextField="Nome" DataValueField="IdServidor" CssClass="span10" 
            Enabled="False">
            <asp:ListItem Text="SELECIONE UM SERVIDOR" Value="0"></asp:ListItem>
        </asp:DropDownList>
    </div>
</div>
<%--DT Viagem--%>
<div class="row-fluid">
    <div class="span4">
        <div class="control-group">
            <label class="control-label">
                Data Viagem</label>
            <div class="controls">
                <asp:RadioButton ID="rbDTViagem" Text="" runat="server" AutoPostBack="True" 
                    oncheckedchanged="rbDTViagem_CheckedChanged" />
            </div>
        </div>
    </div>
    <div class="span8">
        <asp:TextBox ID="txtDataViagemPesquisa" runat="server" CausesValidation="true" ValidationGroup="cadastro"
            Width="75px" Enabled="False"></asp:TextBox>
    </div>
</div>
<%--DT Retorno--%>
<div class="row-fluid">
    <div class="span4">
        <div class="control-group">
            <label class="control-label">
                Data Retorno</label>
            <div class="controls">
                <asp:RadioButton ID="rbDTRetorno" Text="" runat="server" AutoPostBack="True" 
                    oncheckedchanged="rbDTRetorno_CheckedChanged" />
            </div>
        </div>
    </div>
    <div class="span8">
        <asp:TextBox ID="txtDataRetornoPesquisa" runat="server" CausesValidation="true" ValidationGroup="cadastro"
            Width="75px" Enabled="False"></asp:TextBox>
    </div>
</div>
<%--
<div class="row-fluid">
    <asp:RadioButtonList ID="rblFiltro" runat="server" AutoPostBack="True" Font-Bold="False"
        CssClass="input-xlarge" OnSelectedIndexChanged="rblFiltro_SelectedIndexChanged">
        <asp:ListItem Value="0">Processo</asp:ListItem>
        <asp:ListItem Value="1">Gerência</asp:ListItem>
        <asp:ListItem Value="2">Servidor</asp:ListItem>
        <asp:ListItem Value="3">Data Viagem</asp:ListItem>
        <asp:ListItem Value="4">Data Retorno</asp:ListItem>
    </asp:RadioButtonList>
</div>
--%>
<ajaxToolkit:MaskedEditExtender ID="txtDataViagemPesquisa_MaskedEditExtender" MaskType="Date"
    ClearTextOnInvalid="true" Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false"
    runat="server" TargetControlID="txtDataViagemPesquisa">
</ajaxToolkit:MaskedEditExtender>
<ajaxToolkit:CalendarExtender ID="txtDataViagemPesquisa_CalendarExtender" runat="server"
    TargetControlID="txtDataViagemPesquisa" Format="dd/MM/yyyy">
</ajaxToolkit:CalendarExtender>
<ajaxToolkit:MaskedEditExtender ID="meeDataRetornoPesquisa" MaskType="Date" ClearTextOnInvalid="true"
    Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
    TargetControlID="txtDataRetornoPesquisa">
</ajaxToolkit:MaskedEditExtender>
<ajaxToolkit:CalendarExtender ID="ceDataRetornoPesquisa" runat="server" TargetControlID="txtDataRetornoPesquisa"
    Format="dd/MM/yyyy">
</ajaxToolkit:CalendarExtender>