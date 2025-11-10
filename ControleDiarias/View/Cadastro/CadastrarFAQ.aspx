<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CadastrarFAQ.aspx.cs" Inherits="ControleDiarias.View.Cadastro.CadastrarFAQ" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="Utilities" Namespace="Utilities" TagPrefix="cc1" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<%@ Register Src="~/UserControl/wucConfirmarExclusao.ascx" TagName="BoxConfirmarExclusao"
    TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" src="../../Scripts/ckeditor/ckeditor.js"></script>
    <script type="text/javascript" src="../../Scripts/ckeditor/adapters/jquery.js"></script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>Perguntas mais frequentes
            <asp:Button ID="btnInserir" runat="server" Text="Cadastrar Nova" CssClass="btn btn-primary btn-success pull-right"
                UseSubmitBehavior="False" Visible="false" OnClick="btnInserir_Click" />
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
                                        Texto</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtTextoPesquisa" CssClass="span10" runat="server" Text=""></asp:TextBox>
                                    </div>
                                </div>
                                <div class="control-group">
                                    <label class="control-label">
                                        Categoria</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlCategoria" runat="server" AppendDataBoundItems="true" DataTextField="Nome"
                                            DataValueField="IdOpcao" CssClass="span10">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="container-fluid">
                        <div class="row-fluid" style="vertical-align: middle">
                            <asp:Button ID="btnBuscar" runat="server" Text="Localizar" CssClass="btn btn-primary pull-right" OnClick="btnBuscar_Click" />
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
                        <strong>Listagem</strong>
                    </div>
                </div>
                <%--Grid--%>
                <div class="widget-body">
                    <div id="divdatagrid1" style="width: 100%; overflow: scroll;" align="center">
                        <asp:GridView ID="grdFaqs" runat="server" AutoGenerateColumns="False" DataKeyNames="IdFaq"
                            PageSize="5" CssClass="table-condensed" AllowPaging="True" OnRowDataBound="grdFaqs_RowDataBound">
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
                                <asp:BoundField DataField="IdFaq" Visible="false" />
                                <asp:BoundField HeaderText="Categoria">
                                    <ItemStyle Font-Size="Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Pergunta">
                                    <ItemStyle Font-Size="Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Resposta">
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
                                        <%if (grdFaqs.PageIndex > 0)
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
                                    <li class='<%# Convert.ToInt32(Eval("Value")) == grdFaqs.PageIndex ? "active" : ""%>'>
                                        <asp:LinkButton ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandName="Select"
                                            CommandArgument='<%# Eval("Value") %>'></asp:LinkButton>
                                    </li>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <%if (grdFaqs.PageIndex < grdFaqs.PageCount - 1)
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
                                UseSubmitBehavior="False" OnClick="btnRetPesquisa_Click" />
                        </div>
                    </div>
                </div>
                <br />
            </div>
        </div>
        <div class="span2">
        </div>
    </asp:Panel>
    <uc2:BoxConfirmarExclusao ID="BoxConfirmarExclusaoFaq" OnExclusaoConfirmada="BoxConfirmarExclusaoFaq_Confirmada"
        runat="server" />
    <asp:Panel ID="pnlCadastro" runat="server" Visible="False">
        <asp:Label ID="lblIdFaq" runat="server" Visible="False"></asp:Label>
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
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span>Categoria</label>
                                <div class="controls">
                                    <asp:DropDownList ID="ddlCategoria_edit" runat="server" AppendDataBoundItems="true" DataTextField="Nome"
                                        DataValueField="IdOpcao" CssClass="span10">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid">
                        <div class="span12">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span>Pergunta</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtPergunta_edit" CssClass="show span10" runat="server" Text=""></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid">
                        <div class="span12">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span>Resposta</label>
                                <div class="controls">
                                    <CKEditor:CKEditorControl ID="txtRespota_edit" runat="server"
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
                                UseSubmitBehavior="False" OnClick="btnCancelar_Click" />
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
