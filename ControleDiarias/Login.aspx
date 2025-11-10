<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="Login.aspx.cs" Inherits="ControleDiarias.Login" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="clearfix">
    </div>
    <br />
    <div class="container">
        <div class="page-header">
            <h1>
                Login
            </h1>
        </div>
        <div class="row-fluid">
            <div class="span3">
            </div>
            <div class="well">
                <br />
                <div class="widget-body form-horizontal">
                    <div class="row-fluid">
                        <div class="span3">
                        </div>
                        <div class="span6">
                            <div class="control-group">
                                <label class="control-label">
                                    Usuário</label>
                                <div class="controls">
                                    <asp:TextBox ID="UserName" class="span6" placeholder="Digite seu Usuário" required=""
                                        runat="server"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="span3">
                        </div>
                    </div>
                    <div class="row-fluid">
                        <div class="span3">
                        </div>
                        <div class="span6">
                            <div class="control-group">
                                <label class="control-label">
                                    Senha</label>
                                <div class="controls">
                                    <asp:TextBox ID="Password" class="span6" TextMode="Password" placeholder="Digite sua Senha"
                                        required="" runat="server"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="span3">
                        </div>
                    </div>
                </div>
                <br />
                <div class="container-fluid">
                    <div class="btn-toolbar span6" style="margin: 0; text-align: right">
                        <div class="row-fluid" style="vertical-align: middle">
                            <asp:Button ID="LoginButton" runat="server" Text="ENTRAR" CssClass="btn" OnClick="LoginButton_Click" />
                        </div>
                    </div>
                </div>
                <div class="span3">
                </div>
            </div>
            <div class="span3">
            </div>
        </div>
    </div>
</asp:Content>
