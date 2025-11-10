<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="PerguntasFrequentes.aspx.cs" Inherits="ControleDiarias.View.Ajuda.PerguntasFrequentes" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" src="../../Scripts/ckeditor/ckeditor.js"></script>
    <script type="text/javascript" src="../../Scripts/ckeditor/adapters/jquery.js"></script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>Perguntas mais frequentes           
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
    <asp:Panel ID="pnlListagem" runat="server" Visible="true">
        <div class="container-fluid">
            <div class="row-fluid">
                <div class="span2">
                </div>
                <div align="center">
                    <div class="span10">
                        <div class="span10">
                            <%--Categoria--%>
                            <asp:Repeater ID="parentRepeater" runat="server">
                                <ItemTemplate>
                                    <p class="text-left"><%# DataBinder.Eval(Container.DataItem, "Descricao") %></a></p>
                                    <%--Pergunta/Resposta--%>
                                    <asp:Repeater ID="childRepeater" runat="server"
                                        DataSource='<%# ListaFAQFromCategoria(Container.DataItem) %>'>
                                        <HeaderTemplate>
                                            <div class="accordion" id="accordionPergunta">
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div class="accordion-group">
                                                <div class="accordion-heading">
                                                    <a class="accordion-toggle text-left" data-toggle="collapse" data-parent="#accordionPergunta"
                                                        href="#collapse_<%# ((RepeaterItem)Container.Parent.Parent).ItemIndex+1 %>_<%# Container.ItemIndex + 1 %>">
                                                        <%# Container.ItemIndex + 1 %>.&nbsp;&nbsp;<%# DataBinder.Eval(Container.DataItem, "Pergunta") %></a></div>
                                                <div id="collapse_<%# ((RepeaterItem)Container.Parent.Parent).ItemIndex+1 %>_<%# Container.ItemIndex + 1 %>"
                                                    class="accordion-body collapse">
                                                    <div class="accordion-inner">
                                                        <%# DataBinder.Eval(Container.DataItem, "Resposta")%>
                                                    </div>
                                                </div>
                                            </div>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            </div>
                                        </FooterTemplate>
                                    </asp:Repeater>
                                    <br />
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </div>
                <div class="span2">
                </div>
            </div>
            <div class="row-fluid">
                <div class="btn-toolbar" style="margin: 0; text-align: right">
                    <div class="btn-group">
                        <asp:Button ID="btnRetPesquisa" runat="server" CssClass="btn" TabIndex="-1" Text="Voltar para os Filtros"
                            UseSubmitBehavior="False" OnClick="btnRetPesquisa_Click" />
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
