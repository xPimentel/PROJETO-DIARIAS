<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="Erro.aspx.cs" Inherits="ControleDiarias.Erro" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%--<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content> --%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <br />
    <asp:Panel ID="pnlErro" runat="server" Visible="true">
        <div class="hero-unit">
            <h1>
                <asp:Label ID="lblTitulo" runat="server" Text="Label"></asp:Label>
            </h1>
            <hr />
            <asp:Label ID="lblMensagem" runat="server" Text="Label"></asp:Label>
            <p>
                <asp:Button ID="btnAbrirChamado" runat="server" Text="Abrir chamado" Visible="false"
                    CssClass="btn btn-primary btn-large" OnClick="btnAbrirChamado_Click" />
            </p>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlChamado" runat="server" Visible="false">
        <div class="row-fluid">
            <div class="span2">
            </div>
            <div class="span8">
                <div class="widget">
                    <div class="widget-header">
                        <div class="title">
                            <strong>Abrir Chamado para o HelpDesk</strong>
                        </div>
                    </div>
                    <div class="widget-body form-horizontal">
                        <div class="row-fluid ">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        Usuário:</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtUsuario" runat="server" CssClass="span10" Enabled="False" ReadOnly="True"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid ">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        Tela:</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtTela" runat="server" CssClass="span10" Enabled="False" ReadOnly="True"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid ">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        Erro:</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtErro" runat="server" CssClass="span10" TextMode="MultiLine" Enabled="False"
                                            ReadOnly="True" Rows="3"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="row-fluid ">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        Horário:</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtHorario" runat="server" CssClass="span4" Enabled="False" ReadOnly="True"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid ">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        Informações Complementares:</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtDescricao" runat="server" Text="" TextMode="MultiLine" CssClass="span10"
                                             Rows="4" placeholder="Infomar qual operação estava sendo realizada em que botão ocorreu o problema, qual o nº do processo ou CPF do servidor, informações que foram inseridas na Tela."></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <br />
                        <br />
                    </div>
                    <br />
                    <div class="btn-toolbar" style="margin: 0; text-align: right">
                        <div class="btn-group">
                            <asp:Button ID="btnSalvar" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                                Text="Enviar" OnClick="btnSalvar_Click" />
                        </div>
                        <div class="btn-group">
                            <asp:Button ID="btnCancelar" runat="server" CssClass="btn" TabIndex="-1" Text="Cancelar"
                                OnClick="btnCancelar_Click" />
                        </div>
                    </div>
                    <br />
                </div>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlResultado" runat="server" Visible="false" CssClass="span10">
        <div align="center">
            <a href="/">
                <img alt="home" src="/Imagens/home.jpg" width="240" height="240" />
            </a>
        </div>
    </asp:Panel>
</asp:Content>
