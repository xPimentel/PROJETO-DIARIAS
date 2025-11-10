<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucFiltroRelatorioCentroCustoDetalhado.ascx.cs"
    Inherits="ControleDiarias.UserControl.wucFiltroRelatorioCentroCustoDetalhado" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<div class="row-fluid">
    <%--Filtro Centro de Custo--%>
    <div id="FiltroCentroCustoDetalhado" runat="server" class="span12">

        <div class="control-group">
            <div id="dvEscola" class="control-group">
                <div class="control-group">
                    <label class="control-label">
                        Escola</label>
                    <div class="controls">
                        <asp:TextBox ID="txtCentroCusto" CssClass="span10" runat="server" AutoPostBack="True" OnTextChanged="txtCentroCusto_TextChanged"></asp:TextBox>
                        <asp:Button ID="btnTodos" runat="server" Text="Todos" CssClass="btn btn-small " OnClick="todos_Click" />
                    </div>
                </div>
                <div class="control-group">
                    <div class="controls">
                        <ajaxToolkit:ComboBox ID="ddlCentroCusto" runat="server" AutoPostBack="True" DropDownStyle="DropDownList" Visible="False" CssClass="comboBoxAjax "></ajaxToolkit:ComboBox>
                    </div>
                </div>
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
            <asp:TextBox ID="txtBusca" runat="server" CssClass="span8 zindex-dropdown" OnTextChanged="txtBusca_TextChanged"
                AutoPostBack="true" placeholder="NOME OU CPF DO SERVIDOR E ENTER."></asp:TextBox>
            <asp:Panel ID="pnlListagem" runat="server">
                <asp:ListBox ID="lbxItens" CssClass="modalFrente span8 positionRelative" runat="server" DataTextField="Nome"
                    DataValueField="Id" AutoPostBack="True" OnSelectedIndexChanged="lbxItens_SelectedIndexChanged"></asp:ListBox>
            </asp:Panel>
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
            <br />
            <br />
            <div class="controls">
                <asp:CheckBox ID="ifEscolaViva" runat="server" CssClass=" alinharControl span10" AutoPostBack="True" Text="Somente escolas vivas" />
            </div>
        </div>
    </div>
</div>
<ajaxToolkit:MaskedEditExtender ID="meeDataPesquisaInicio" MaskType="Date" ClearTextOnInvalid="true"
    Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
    TargetControlID="txtDataPesquisaInicio"></ajaxToolkit:MaskedEditExtender>
<ajaxToolkit:CalendarExtender ID="ceDataPesquisaInicio" runat="server" TargetControlID="txtDataPesquisaInicio"
    Format="dd/MM/yyyy"></ajaxToolkit:CalendarExtender>
<ajaxToolkit:MaskedEditExtender ID="meeDataPesquisaFim" MaskType="Date" ClearTextOnInvalid="true"
    Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
    TargetControlID="txtDataPesquisaFim"></ajaxToolkit:MaskedEditExtender>
<ajaxToolkit:CalendarExtender ID="ceDataPesquisaFim" runat="server" TargetControlID="txtDataPesquisaFim"
    Format="dd/MM/yyyy"></ajaxToolkit:CalendarExtender>

