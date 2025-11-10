<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="CadastrarUsuario.aspx.cs" Inherits="ControleDiarias.View.Cadastro.CadastrarUsuario" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="Utilities" Namespace="Utilities" TagPrefix="cc1" %>
<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Src="~/UserControl/wucConfirmarExclusao.ascx" TagName="BoxConfirmarExclusao"
    TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnableScriptGlobalization="True"
        AsyncPostBackTimeout="1500">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>
            <asp:Label ID="lblTitulo" runat="server" Text="Usuário"></asp:Label>
            <asp:Button ID="btnInserir" runat="server" Text="Cadastrar Novo" CssClass="btn btn-primary btn-success pull-right"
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
                                        Email</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtEmailPesquisa" CssClass="span6" runat="server" Text=""></asp:TextBox>
                                        <asp:Label ID="lblCompEmailPesquisa" runat="server" Text="@sedu.es.gov.br" CssClass="textLabel"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12 ">
                                <div class="control-group">
                                    <label class="control-label">
                                        Departamento</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlGerenciaPesquisa" runat="server" AppendDataBoundItems="true"
                                            CssClass="textInput span6" DataTextField="Nome" DataValueField="IdGerencia">
                                            <asp:ListItem Text="Selecione uma Departamento" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12 ">
                                <div class="control-group">
                                    <label class="control-label">
                                        Tipo de Acesso</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlTipoAcessoPesquisa" runat="server" AppendDataBoundItems="true"
                                            CssClass="textInput span6" DataTextField="Descricao" DataValueField="IdTipoAcesso">
                                            <asp:ListItem Text="Selecione um Tipo de Acesso" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12 ">
                                <div class="control-group">
                                    <label class="control-label">
                                        Situação</label>
                                    <div class="controls">
                                        <asp:RadioButtonList ID="rblSituacaoPesquisa" runat="server" AutoPostBack="true"
                                            RepeatDirection="Horizontal" CssClass="alinharControl">
                                            <asp:ListItem Text="Ativo" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Inativo" Value="0"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                        </div>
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
                        <strong>Listagem</strong></div>
                </div>
                <div class="widget-body">
                    <div id="divdatagrid1" style="width: 100%; overflow: scroll;" align="center">
                        <asp:GridView ID="grdUsuario" runat="server" AutoGenerateColumns="False" DataKeyNames="IdUsuario"
                            PageSize="5" CssClass="table-condensed" AllowPaging="True" OnSelectedIndexChanged="grdUsuario_SelectedIndexChanged"
                            OnRowDataBound="grdUsuario_RowDataBound">
                            <EmptyDataTemplate>
                                <div class="error" align="center">
                                    Nenhum Usuário cadastrado.</div>
                            </EmptyDataTemplate>
                            <Columns>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <cc1:GridViewRowSelector ID="GridViewRowSelector1" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="text-center" />
                                    <ItemStyle CssClass="text-center" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="IdUsuario" Visible="false" />
                                <asp:BoundField HeaderText="Nome" DataField="Nome">
                                    <ItemStyle Font-Size="Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Email" DataField="Email">
                                    <ItemStyle Font-Size="Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Tipo de Acesso">
                                    <ItemStyle Font-Size="X-Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Departamento" DataField="Departamento">
                                    <ItemStyle Font-Size="X-Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Situação">
                                    <ItemStyle Font-Size="X-Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Criação" DataField="DataCriacao" DataFormatString="{0:d}"
                                    NullDisplayText=" - ">
                                    <ItemStyle Font-Size="X-Small" />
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
                </div>
                <div class="container-fluid">
                    <div class="row-fluid">
                        <div class="pagination pagination-center" align="center">
                            <asp:Repeater ID="rptPagerUsuario" runat="server" OnItemCommand="rptPagerUsuario_ItemCommand">
                                <HeaderTemplate>
                                    <ul>
                                        <%if (grdUsuario.PageIndex > 0)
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
                                    <li class='<%# Convert.ToInt32(Eval("Value")) == grdUsuario.PageIndex ? "active" : ""%>'>
                                        <asp:LinkButton ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandName="Select"
                                            CommandArgument='<%# Eval("Value") %>'></asp:LinkButton>
                                    </li>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <%if (grdUsuario.PageIndex < grdUsuario.PageCount - 1)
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
        <asp:Label ID="lblIdUsuario" runat="server" Visible="False"></asp:Label>
        <div class="span2">
        </div>
        <div class="span8">
            <div class="widget">
                <div class="widget-header">
                    <div class="title">
                        <strong>Cadastro</strong></div>
                </div>
                <div class="widget-body form-horizontal">
                    <div class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span>Email</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtEmailUsuario" CssClass="span6" runat="server" Text=""></asp:TextBox>
                                    <asp:Label ID="lblemail" runat="server" Text="@sedu.es.gov.br" CssClass="textLabel"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="dvDepto" runat="server" class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span>Departamento</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtDeptoUsuario" CssClass="span6" runat="server" Text="" Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="dvDDLDepto" runat="server" class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span>Departamento</label>
                                <div class="controls">
                                    <asp:DropDownList ID="ddlGerencia" runat="server" AppendDataBoundItems="true" CssClass="textInput span6"
                                        DataTextField="Nome" DataValueField="IdGerencia">
                                        <asp:ListItem Text="Selecione uma Departamento" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid">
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
                    </div>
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
