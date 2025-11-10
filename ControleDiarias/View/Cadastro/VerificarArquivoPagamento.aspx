<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="VerificarArquivoPagamento.aspx.cs" Inherits="ControleDiarias.View.Cadastro.VerificarArquivoPagamento" %>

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
            <asp:Label ID="lblTitulo" runat="server" Text="Registros de Arquivo Pagamento com Problema"></asp:Label>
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
                            <strong>Filtro</strong>
                        </div>
                    </div>
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        Tipo de problema</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlTipoProblema" runat="server" CssClass="span10">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        Ano de emissão</label>
                                    <div class="controls">
                                        <asp:DropDownList ID="ddlAnoEmissao" runat="server" CssClass="span10">
                                        </asp:DropDownList>
                                    </div>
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
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlCorrigirNSigest" runat="server" Visible="false">
        <div class="row-fluid">
            <asp:TextBox ID="txtTotalRegNSigefes" CssClass="span10" runat="server" ReadOnly="True"></asp:TextBox>
        </div>
        <br />
        <div class="row-fluid" style="vertical-align: middle">
            <asp:Button ID="btnCorrigirNSigefes" runat="server" CssClass="btn btn-info" TabIndex="-1"
                Text="Atualizar com Nº E-Docs" OnClick="btnCorrigirNSigefes_Click" />
        </div>
        <br />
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
                        <asp:GridView ID="grdPagamento" runat="server" AutoGenerateColumns="False" DataKeyNames="IdPagamento"
                            CssClass="table-condensed" AllowPaging="True" OnSelectedIndexChanged="grdPagamento_SelectedIndexChanged"
                            OnRowDataBound="grdPagamento_RowDataBound">
                            <EmptyDataTemplate>
                                <div class="error" align="center">
                                    Nenhum Registro de Pagamento cadastrado.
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
                                <asp:BoundField DataField="IdPagamento" Visible="false" />
                                <asp:BoundField HeaderText="Processo" DataField="Processo">
                                    <ItemStyle Font-Size="Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Cód da Solicitação" DataField="IdSolicitacao">
                                    <ItemStyle Font-Size="Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="CPF" DataField="CPF">
                                    <ItemStyle Font-Size="X-Small" />
                                </asp:BoundField>
                                <asp:TemplateField HeaderText="Favorecido">
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("Favorecido") %>' Width="190px"></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("Favorecido") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemStyle Font-Size="X-Small" />
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Nº Empenho" DataField="NumeroEmpenho">
                                    <ItemStyle Font-Size="X-Small" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Nº OB" DataField="NumeroOB">
                                    <ItemStyle Font-Size="X-Small" />
                                </asp:BoundField>
                                <asp:TemplateField HeaderText="Observação da Nota">
                                    <ItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("OBSNota") %>' Width="300px"></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("OBSNota") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemStyle Font-Size="X-Small" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText=" Valor ">
                                    <ItemTemplate>
                                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("Valor", "{0:c}") %>' Width="60px"></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("Valor") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemStyle Font-Size="X-Small" />
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Data Emissão" DataField="DataEmissao" DataFormatString="{0:d}"
                                    NullDisplayText=" - ">
                                    <ItemStyle Font-Size="X-Small" />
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
                            <asp:Repeater ID="rptPagerPagamento" runat="server" OnItemCommand="rptPagerPagamento_ItemCommand">
                                <HeaderTemplate>
                                    <ul>
                                        <%if (grdPagamento.PageIndex > 0)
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
                                    <li class='<%# Convert.ToInt32(Eval("Value")) == grdPagamento.PageIndex ? "active" : ""%>'>
                                        <asp:LinkButton ID="lnkPage" runat="server" Text='<%#Eval("Text") %>' CommandName="Select"
                                            CommandArgument='<%# Eval("Value") %>'></asp:LinkButton>
                                    </li>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <%if (grdPagamento.PageIndex < grdPagamento.PageCount - 1)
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
    <asp:Panel ID="pnlCadastro" runat="server">
        <asp:Label ID="lblIdPagamento" runat="server" Visible="False"></asp:Label>
        <div class="span2">
        </div>
        <div class="span8">
            <div class="widget">
                <div class="widget-header">
                    <div class="title">
                        <strong>Registro</strong>
                    </div>
                </div>
                <div class="widget-body form-horizontal">
                    <div id="Div1" runat="server" class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    Processo</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtProcesso" CssClass="span2" runat="server" Text="" Enabled="False"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="Div2" runat="server" class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    Código Solicitação</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtIdSolicitacao" CssClass="span2" runat="server" Text=""></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="Div3" runat="server" class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    CPF</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtCPF" CssClass="span3" runat="server" Text="" Enabled="False"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="Div4" runat="server" class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    Favorecido</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtFavorecido" CssClass="span8" runat="server" Text="" Enabled="False"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="Div5" runat="server" class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    Nº Empenho</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtEmpenho" CssClass="span3" runat="server" Text="" Enabled="False"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="Div6" runat="server" class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    Nº OB</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtOB" CssClass="span3" runat="server" Text="" Enabled="False"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="Div7" runat="server" class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    Observação Nota</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtOBSNota" CssClass="span8" runat="server" Text="" TextMode="MultiLine">
                                    </asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div id="Div8" runat="server" class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    Valor</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtValor" CssClass="span3" runat="server" Text="" Enabled="False"
                                        Width="90px"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="Div9" runat="server" class="row-fluid">
                        <div class="span12 ">
                            <div class="control-group">
                                <label class="control-label">
                                    Data Emissão</label>
                                <div class="controls">
                                    <asp:TextBox ID="txtData" CssClass="span3" runat="server" Text="" Enabled="False"
                                        Width="90px"></asp:TextBox>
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
                                Text="Corrigir" OnClick="btnSalvar_Click" />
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
