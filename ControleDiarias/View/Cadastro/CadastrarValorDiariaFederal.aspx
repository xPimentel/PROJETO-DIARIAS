<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" 
    CodeBehind="CadastrarValorDiariaFederal.aspx.cs" Inherits="ControleDiarias.View.Cadastro.CadastrarValorDiariaFederal" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="Utilities" Namespace="Utilities" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/wucConfirmarExclusao.ascx" TagName="BoxConfirmarExclusao" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnableScriptGlobalization="True"
        AsyncPostBackTimeout="1500">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>
            <asp:Label ID="lblTitulo" runat="server" Text="Valores de Diárias Federais"></asp:Label>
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
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        Cargo</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlCargo" runat="server" AppendDataBoundItems="true" CssClass="textInput span8"
                                            DataTextField="Descricao" DataValueField="IdCargo">
                                            <asp:ListItem Text="SELECIONE UM CARGO" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12 ">
                                <div class="control-group">
                                    <label class="control-label">
                                        Tipo de Diária</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlTipoDiaria" runat="server" AppendDataBoundItems="true" CssClass="textInput span8"
                                            DataTextField="Descricao" DataValueField="IdTipoDiaria">
                                            <asp:ListItem Text="SELECIONE UM TIPO DE DIÁRIA" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12 ">
                                <div class="control-group">
                                    <label class="control-label">
                                        Tipo de Deslocamento</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlTipoDeslocamento" runat="server" AppendDataBoundItems="true"
                                            CssClass="textInput span8" DataTextField="Descricao" DataValueField="IdTipoDeslocamento">
                                            <asp:ListItem Text="SELECIONE UM TIPO DE DESLOCAMENTO" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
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
                        <asp:GridView ID="grdValorDiaria" runat="server" AutoGenerateColumns="False" DataKeyNames="IdValorDiariaFederal"
                            PageSize="5" CssClass="table-condensed" AllowPaging="True" OnSelectedIndexChanged="grdValorDiaria_SelectedIndexChanged"
                            OnRowDataBound="grdValorDiaria_RowDataBound">
                            <EmptyDataTemplate>
                                <div class="error" align="center">
                                    Nenhum Valor de Diária cadastrado.</div>
                            </EmptyDataTemplate>
                            <Columns>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <cc1:GridViewRowSelector ID="GridViewRowSelector1" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="text-center" />
                                    <ItemStyle CssClass="text-center" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="IdValorDiariaFederal" Visible="false" />
                                <asp:BoundField HeaderText="Cargo">
                                    <ItemStyle Font-Size="Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Tipo de Diária">
                                    <ItemStyle Font-Size="Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Tipo de Deslocamento">
                                    <ItemStyle Font-Size="Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Valor" DataFormatString="{0:N}">
                                    <ItemStyle Font-Size="Small" />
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
                            <asp:Repeater ID="rptPager" runat="server" OnItemCommand="rptPager_ItemCommand">
                                <HeaderTemplate>
                                    <ul>
                                        <%if (grdValorDiaria.PageIndex > 0)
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
                                    <li class='<%# Convert.ToInt32(Eval("Value")) == grdValorDiaria.PageIndex ? "active" : ""%>'>
                                        <asp:LinkButton ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandName="Select"
                                            CommandArgument='<%# Eval("Value") %>'></asp:LinkButton>
                                    </li>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <%if (grdValorDiaria.PageIndex < grdValorDiaria.PageCount - 1)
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
    </asp:Panel>
    <uc2:BoxConfirmarExclusao ID="BoxConfirmarExclusao" OnExclusaoConfirmada="BoxConfirmarExclusao_Confirmada"
        runat="server" />
    <asp:Panel ID="pnlCadastro" runat="server">
        <asp:Label ID="lblIdValorDiaria" runat="server" Visible="False"></asp:Label>
        <div class="span2">
        </div>
        <div class="span8">
            <div class="widget">
                <div class="widget-header">
                    <div class="title">
                        <strong>Cadastro</strong></div>
                </div>
                <div class="widget-body form-horizontal">
                    <div class="row-fluid ">
                        <div class="span12">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span>Cargo</label>
                                <div class="controls">
                                    <%--<asp:TextBox ID="txtCargo" runat="server" CssClass="span10" Text=""></asp:TextBox>--%>
                                    <asp:DropDownList ID="ddlCargoCad" runat="server" AppendDataBoundItems="true" CssClass="textInput span8"
                                            DataTextField="Descricao" DataValueField="IdCargo">
                                            <asp:ListItem Text="SELECIONE UM CARGO" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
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
                                        CssClass="textInput span8" DataTextField="Descricao" 
                                        DataValueField="IdTipoDiaria" AutoPostBack="True" 
                                        onselectedindexchanged="ddlTipoDiariaCad_SelectedIndexChanged">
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
                                    <span class="field-required">*</span>Tipo de Deslocamento</label>
                                <div class="controls">
                                    <%--<asp:TextBox ID="txtTipoDeslocamento" runat="server" CssClass="span10" Text=""></asp:TextBox>--%>
                                    <asp:DropDownList ID="ddlTipoDeslocamentoCad" runat="server" AppendDataBoundItems="true"
                                            CssClass="textInput span8" DataTextField="Descricao" DataValueField="IdTipoDeslocamento">
                                            <asp:ListItem Text="SELECIONE UM TIPO DE DESLOCAMENTO" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid ">
                        <div class="span12">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span>Valor de Diária</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtValorDiaria" type="number" step="0.01" min="0" max="999999999999"
                                        runat="server" CssClass="span2" Text=""></asp:TextBox>
                                    <%-- <asp:TextBox ID="TextBox1" type="number" step="0.01" min="0" max="999999999999" CssClass="span4"
                                            runat="server" Text=""></asp:TextBox>--%>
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
    </asp:Panel>
</asp:Content>
