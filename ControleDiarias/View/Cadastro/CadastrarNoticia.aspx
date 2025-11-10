<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="CadastrarNoticia.aspx.cs" Inherits="ControleDiarias.View.Cadastro.CadastrarNoticia" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="Utilities" Namespace="Utilities" TagPrefix="cc1" %>
<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Src="~/UserControl/wucConfirmarExclusao.ascx" TagName="BoxConfirmarExclusao"
    TagPrefix="uc2" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" src="../../Scripts/ckeditor/ckeditor.js"></script>
    <script type="text/javascript" src="../../Scripts/ckeditor/adapters/jquery.js"></script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>
            <asp:Label ID="lblTitulo" runat="server" Text="Notícias"></asp:Label>
            <asp:Button ID="btnInserir" runat="server" Text="Cadastrar Nova" CssClass="btn btn-primary btn-success pull-right"
                OnClick="btnInserir_Click" UseSubmitBehavior="False" />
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
                            <div class="span12 ">
                                <div class="control-group">
                                    <label class="control-label">
                                        Título</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtTituloPesquisa" CssClass="span6" runat="server" Text=""></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        Período</label>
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
                        <ajax:MaskedEditExtender ID="meeDataPesquisaInicio" MaskType="Date" ClearTextOnInvalid="true"
                            Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
                            TargetControlID="txtDataPesquisaInicio"></ajax:MaskedEditExtender>
                        <ajax:CalendarExtender ID="ceDataPesquisaInicio" runat="server" TargetControlID="txtDataPesquisaInicio"
                            Format="dd/MM/yyyy"></ajax:CalendarExtender>
                        <ajax:MaskedEditExtender ID="meeDataPesquisaFim" MaskType="Date" ClearTextOnInvalid="true"
                            Mask="99/99/9999" ClearMaskOnLostFocus="false" AutoComplete="false" runat="server"
                            TargetControlID="txtDataPesquisaFim"></ajax:MaskedEditExtender>
                        <ajax:CalendarExtender ID="ceDataPesquisaFim" runat="server" TargetControlID="txtDataPesquisaFim"
                            Format="dd/MM/yyyy"></ajax:CalendarExtender>
                    </div>
                    <br />
                    <div class="container-fluid">
                        <div class="row-fluid" style="vertical-align: middle">
                            <asp:Button ID="btnBuscar" runat="server" Text="Localizar" CssClass="btn btn-primary pull-right"
                                OnClick="btnBuscar_Click" />
                        </div>
                    </div>
                    <br />
                </div>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlListagem" runat="server" Visible="false">
        <div class="span2">
        </div>
        <div class="span8">
            <div class="widget">
                <div class="widget-header">
                    <div class="title">
                        <strong>Listagem</strong>
                    </div>
                </div>
                <div class="widget-body">
                    <div id="divdatagrid1" style="width: 100%; overflow: scroll;" align="center">
                        <asp:GridView ID="grdNoticias" runat="server" AutoGenerateColumns="False" DataKeyNames="IdNoticias"
                            PageSize="5" CssClass="table-condensed" AllowPaging="True" OnSelectedIndexChanged="grdNoticias_SelectedIndexChanged"
                            OnRowDataBound="grdNoticias_RowDataBound">
                            <EmptyDataTemplate>
                                <div class="error" align="center">
                                    Nenhuma notícia cadastrada.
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
                                <asp:BoundField DataField="IdNoticias" Visible="false" />
                                <asp:BoundField HeaderText="Data" DataField="DataNoticias" DataFormatString="{0:d}"
                                    NullDisplayText=" - ">
                                    <ItemStyle Font-Size="Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Título" DataField="Titulo">
                                    <ItemStyle Font-Size="Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Situação">
                                    <ItemStyle Font-Size="Small" />
                                </asp:BoundField>
                            </Columns>
                            <HeaderStyle BackColor="#e6f1fa" />
                            <PagerSettings Visible="False" />
                            <RowStyle CssClass="cursor-pointer" BackColor="#dddddd" />
                            <AlternatingRowStyle BackColor="#f9f9f9" />
                            <SelectedRowStyle BackColor="#FFF380" ForeColor="Black" Font-Bold="true" />
                        </asp:GridView>
                    </div>
                </div>
                <div class="container-fluid">
                    <div class="row-fluid">
                        <div class="pagination pagination-center" align="center">
                            <asp:Repeater ID="rptPagerNoticia" runat="server" OnItemCommand="rptPagerNoticia_ItemCommand">
                                <HeaderTemplate>
                                    <ul>
                                        <%if (grdNoticias.PageIndex > 0)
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
                                    <li class='<%# Convert.ToInt32(Eval("Value")) == grdNoticias.PageIndex ? "active" : ""%>'>
                                        <asp:LinkButton ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandName="Select"
                                            CommandArgument='<%# Eval("Value") %>'></asp:LinkButton>
                                    </li>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <%if (grdNoticias.PageIndex < grdNoticias.PageCount - 1)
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
                 <%--Botoes--%>
                <div class="row-fluid">
                    <div class="btn-toolbar" style="margin: 0; text-align: right">
                        <div class="btn-group">
                            <asp:Button ID="btnEditar" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                                Text="Editar" OnClick="btnEditar_Click" />
                        </div>
                        <div class="btn-group">
                            <asp:Button ID="btnExcluir" runat="server" CssClass="btn btn-danger" TabIndex="-1"
                                Text="Excluir" OnClick="btnExcluir_Click" UseSubmitBehavior="False" />
                        </div>
                        <div class="btn-group">
                            <asp:Button ID="btnRetPesquisa" runat="server" CssClass="btn" TabIndex="-1" Text="Voltar para os Filtros"
                                OnClick="btnRetPesquisa_Click" UseSubmitBehavior="False" />
                        </div>
                    </div>
                </div>
                <br />
            </div>
        </div>
        <div class="span2">
        </div>
    </asp:Panel>
    <uc2:BoxConfirmarExclusao ID="BoxConfirmarExclusao" OnExclusaoConfirmada="BoxConfirmarExclusao_Confirmada"
        runat="server" />
    <asp:Panel ID="pnlCadastro" runat="server">
        <asp:Label ID="lblIdNoticia" runat="server" Visible="False"></asp:Label>
        <div class="span2">
        </div>
        <div class="span8">
            <div class="widget">
                <div class="widget-header">
                    <div class="title">
                        <strong>Cadastro</strong>
                    </div>
                </div>
                <div class="widget-body form-horizontal">
                    <div class="row-fluid">
                        <div class="span12">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span>Título</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtTituloNoticia" CssClass="show span10" runat="server" Text=""></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <%-- <div class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span>Tipo de Acesso</label>
                                <div class="controls">
                                    <asp:DropDownList ID="ddlTipoAcesso" runat="server" AppendDataBoundItems="true" CssClass="textInput span6"
                                        DataTextField="Descricao" DataValueField="IdTipoAcesso">
                                        <asp:ListItem Text="Selecione um Tipo de Acesso" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>--%>
                    <div class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span>Situação</label>
                                <div class="controls">
                                    <asp:RadioButtonList ID="rblSituacao" runat="server" AutoPostBack="true" RepeatDirection="Horizontal"
                                        CssClass="alinharControl">
                                        <asp:ListItem Text="Ativo" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Inativo" Value="0"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid">
                        <div class="span12">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span>Data</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtData" runat="server" CssClass="textInput" Width="80px" AutoPostBack="True"></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="meeData" MaskType="Date" ClearTextOnInvalid="true" Mask="99/99/9999"
                                        ClearMaskOnLostFocus="false" AutoComplete="false" runat="server" TargetControlID="txtData"></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="ceData" runat="server" TargetControlID="txtData"></ajax:CalendarExtender>
                                    <asp:RequiredFieldValidator Display="Dynamic" Text="*" ControlToValidate="txtData"
                                        ID="rfvData" ErrorMessage="Por favor, informe a Data" runat="server" ValidationGroup="cadastro"
                                        InitialValue=""></asp:RequiredFieldValidator>
                                    <ajax:ValidatorCalloutExtender runat="server" ID="vceData" TargetControlID="rfvData"
                                        PopupPosition="TopRight">
                                    </ajax:ValidatorCalloutExtender>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid">
                        <div class="span12">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span>Notícia</label>
                                <div class="controls">
                                    <CKEditor:CKEditorControl ID="editNoticia" runat="server"
                                        DisableObjectResizing="True" ToolbarFull="Bold|Italic|Underline|Strike|-|Subscript|Superscript|NumberedList|BulletedList|-|Outdent|Indent|
            Blockquote|JustifyLeft|JustifyCenter|JustifyRight|JustifyBlock|BidiLtr|BidiRtl|HorizontalRule|SpecialChar|/
            Format|Font|FontSizeTextColor|BGColor|Maximize"
                                        ResizeEnabled="False" CssClass="span12"></CKEditor:CKEditorControl>
                                </div>
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row-fluid">
                    <span class="field-required" style="font-size: small"><em>*</em></span><span style="font-size: small"><em>Campos
                        de preenchimento obrigatório.</em></span>
                    <div class="btn-toolbar" style="margin: 0; text-align: right">
                        <div class="btn-group">
                            <asp:Button ID="btnSalvar" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                                Text="Gravar" OnClick="btnSalvar_Click" />
                        </div>
                        <div class="btn-group">
                            <asp:Button ID="btnCancelar" runat="server" CssClass="btn" TabIndex="-1" Text="Cancelar"
                                OnClick="btnCancelar_Click" UseSubmitBehavior="False" />
                        </div>
                    </div>
                </div>
                <br />
            </div>
        </div>
        <div class="span2">
        </div>
    </asp:Panel>
</asp:Content>
