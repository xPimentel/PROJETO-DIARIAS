<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucFiltroRelatorio.ascx.cs"
    Inherits="ControleDiarias.UserControl.wucFiltroRelatorio" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<div class="row-fluid">
    <%--Filtro Processo--%>
    <div id="FiltroProcesso" runat="server" class="span12">
        <div class="control-group">
            <label class="control-label">
                Processo</label>
            <div class="controls">
                <asp:TextBox ID="txtProcesso" runat="server" CssClass="textInput" CausesValidation="true"
                    Width="80px" MaxLength="10"></asp:TextBox>
            </div>
        </div>
    </div>
</div>
<div class="row-fluid">
    <%--Filtro Servidores--%>
    <div id="FiltroServidor" runat="server" class="row-fluid">
        <div class="span3">
            <div class="control-group">
                <label class="control-label">
                    Servidor</label>
            </div>
        </div>
        <div class="controls">
            <asp:TextBox ID="txtBusca" runat="server" CssClass="span8" OnTextChanged="txtBusca_TextChanged"
                AutoPostBack="true" placeholder="NOME OU CPF DO SERVIDOR E ENTER."></asp:TextBox>
            <asp:Panel ID="pnlListagem" runat="server">
                <asp:ListBox ID="lbxItens" CssClass="modalFrente span8" runat="server" DataTextField="Nome"
                    DataValueField="Id" AutoPostBack="True" OnSelectedIndexChanged="lbxItens_SelectedIndexChanged">
                </asp:ListBox>
            </asp:Panel>
        </div>
    </div>
</div>
<div class="row-fluid">
    <%--Filtro Gerência--%>
    <div id="FiltroGerencia" runat="server" class="span12">
        <div class="control-group">
            <label class="control-label">
                Gerência</label>
            <div class="controls">
                <asp:DropDownList ID="ddlGerencia" class='input-xlarge' AutoPostBack="True" runat="server"
                    CssClass="input-xlarge span8">
                </asp:DropDownList>
            </div>
        </div>
    </div>
</div>
<div class="row-fluid">
    <%--Filtro Tipo de Diária--%>
    <div id="FiltroTipoDiaria" runat="server" class="span12">
        <div class="control-group">
            <label class="control-label">
                Tipo de Diária</label>
            <div class="controls">
                <asp:DropDownList ID="ddlTipoDiaria" AutoPostBack="True" runat="server" CssClass="input-xlarge span8">
                </asp:DropDownList>
            </div>
        </div>
    </div>
</div>
<div class="row-fluid">
    <%--Filtro Prestou Conta--%>
    <div id="FiltroTipoPrestacao" runat="server" class="span12">
        <div class="control-group">
            <label class="control-label">
                Prestou Conta</label>
            <div class="controls">
                <asp:DropDownList ID="ddlPrestouContaParticipante" AutoPostBack="True" runat="server"
                    CssClass="input-xlarge span8">
                </asp:DropDownList>
            </div>
        </div>
    </div>
</div>
<div class="row-fluid">
    <%--Filtro Status--%>
    <div id="FiltroStatus" runat="server" class="span12">
        <div class="control-group">
            <label class="control-label">
                Status</label>
            <div class="controls">
                <asp:DropDownList ID="ddlStatus" runat="server" AppendDataBoundItems="true" CssClass="input-xlarge span8">
                </asp:DropDownList>
            </div>
        </div>
    </div>
</div>
<div class="row-fluid">
    <%--Filtro Período--%>
    <div id="FiltroPeriodo" runat="server" class="span12">
        <div class="control-group">
            <div class="control-label">
                <asp:Label ID="lblFiltroPeriodo" runat="server" Text="Período da Viagem"></asp:Label>
            </div>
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
                <asp:TextBox ID="txtDataPesquisaInicio" runat="server" CssClass="datepicker span2" Enabled="false"></asp:TextBox>
                a
                <asp:TextBox ID="txtDataPesquisaFim" runat="server" CssClass="datepicker span2" Enabled="false"></asp:TextBox>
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
