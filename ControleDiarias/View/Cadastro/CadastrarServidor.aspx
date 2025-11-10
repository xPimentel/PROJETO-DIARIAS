<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="CadastrarServidor.aspx.cs" Inherits="ControleDiarias.View.Cadastro.CadastrarServidor" %>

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
            <asp:Label ID="lblTitulo" runat="server" Text="Servidores"></asp:Label>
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
                                        Nome</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtNomePesquisa" CssClass="span10" runat="server" Text=""></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12 ">
                                <div class="control-group">
                                    <label class="control-label">
                                        CPF</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtCpfPesquisa" CssClass="span3" runat="server"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="meeCpfPesquisa" runat="server" TargetControlID="txtCpfPesquisa"
                                            ClearMaskOnLostFocus="false" InputDirection="LeftToRight" MaskType="None" Mask="999,999,999-99">
                                        </ajax:MaskedEditExtender>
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
                        <strong>Listagem </strong>
                    </div>
                </div>
                <div class="widget-body">
                    <div id="divdatagrid1" style="width: 100%; overflow: scroll;" align="center">
                        <asp:GridView ID="grdServidor" runat="server" AutoGenerateColumns="False" DataKeyNames="IdServidor"
                            PageSize="5" CssClass="table-condensed" AllowPaging="True" OnSelectedIndexChanged="grdServidor_SelectedIndexChanged"
                            OnRowDataBound="grdServidor_RowDataBound">
                            <EmptyDataTemplate>
                                <div class="error" align="center">
                                    Nenhum Servidor cadastrado.</div>
                            </EmptyDataTemplate>
                            <Columns>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <cc1:GridViewRowSelector ID="GridViewRowSelector1" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="text-center" />
                                    <ItemStyle CssClass="text-center" />
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="CPF" DataField="CPF">
                                    <HeaderStyle CssClass="text-center" />
                                    <ItemStyle CssClass="text-center" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Nome" DataField="Nome">
                                    <HeaderStyle CssClass="text-center" />
                                    <ItemStyle CssClass="text-left" />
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
                                        <%if (grdServidor.PageIndex > 0)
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
                                    <li class='<%# Convert.ToInt32(Eval("Value")) == grdServidor.PageIndex ? "active" : ""%>'>
                                        <asp:LinkButton ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandName="Select"
                                            CommandArgument='<%# Eval("Value") %>'></asp:LinkButton>
                                    </li>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <%if (grdServidor.PageIndex < grdServidor.PageCount - 1)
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
        <asp:Label ID="lblIdServidor" runat="server" Visible="False"></asp:Label>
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
                                    <span class="field-required">*</span>Nome</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtNomeServidor" runat="server" CssClass="span10" Text=""></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid">
                        <div class="span5">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span>CPF</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtCpfServidor" CssClass="span12" runat="server"></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="meeCpfCadastro" runat="server" TargetControlID="txtCpfServidor"
                                        ClearMaskOnLostFocus="false" InputDirection="LeftToRight" MaskType="None" Mask="999,999,999-99">
                                    </ajax:MaskedEditExtender>
                                </div>
                            </div>
                        </div>
                        <div class="span7">
                            <div class="control-group">
                                <label class="control-label span5">
                                    <span class="field-required"></span>Matrícula</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtMatricula" runat="server" Width="137px" MaxLength="12" Style="text-align: left;"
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
                                    <asp:DropDownList ID="ddlCargoCad" runat="server" AppendDataBoundItems="true" CssClass="textInput span9"
                                        DataTextField="Descricao" DataValueField="IdCargo" AutoPostBack="True" OnSelectedIndexChanged="ddlCargoCad_SelectedIndexChanged">
                                        <asp:ListItem Text="SELECIONE UM CARGO" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="OutrosCargos" runat="server" class="row-fluid">
                        <div class="span12">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required"></span>Descrição do Cargo</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtCargo" runat="server" CssClass="span10" Style="text-align: left;"
                                        Text=""></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required">*</span></span>Email</label>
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
                                    <span class="field-required"></span>Banco</label>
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
                                    <span class="field-required"></span>Agência</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtAgencia" Width="80px" runat="server" Text="" MaxLength="6"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="span5">
                            <div class="control-group">
                                <label class="control-label">
                                    <span class="field-required"></span>Conta</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtConta" Width="136px" runat="server" Text=""></asp:TextBox>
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
