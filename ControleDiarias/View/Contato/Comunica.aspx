<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="Comunica.aspx.cs" Inherits="ControleDiarias.Comunica" %>

<%@ MasterType VirtualPath="~/Site1.Master" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" src="../../Scripts/ckeditor/ckeditor.js"></script>
    <script type="text/javascript" src="../../Scripts/ckeditor/adapters/jquery.js"></script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="page-header">
        <h1>
            <asp:Label ID="lblTitulo" runat="server" Text="Contato"></asp:Label>
        </h1>
    </div>
    <div class="clearfix">
    </div>
    <asp:Panel ID="pnlDestinatario" runat="server" Visible="true">
        <asp:Label ID="lblIdTipoAcesso" runat="server" Visible="False"></asp:Label>
        <div class="row-fluid">
            <div class="span2">
            </div>
            <div class="span8">
                <div class="widget">
                    <div class="widget-header">
                        <div class="title">
                            <strong>Email</strong>
                        </div>
                    </div>
                    <br />
                    <div class="widget-body form-horizontal">
                        <div id="divFiltro" class="row-fluid" runat="server" visible="false">
                            <div class="row-fluid">
                                <div class="span12">
                                    <div class="control-group">
                                        <label class="control-label">
                                            Tipo de Acesso</label>
                                        <div class="controls">
                                            <asp:DropDownList ID="ddlTipoAcesso" runat="server" AppendDataBoundItems="true" CssClass="textInput span10"
                                                TabIndex="1" DataTextField="Descricao" DataValueField="IdTipoAcesso" AutoPostBack="True"
                                                OnSelectedIndexChanged="ddlTipoAcesso_SelectedIndexChanged">
                                                <asp:ListItem Text="Selecione o Tipo de Acesso" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row-fluid">
                                <div class="span12">
                                    <div class="control-group">
                                        <label class="control-label">
                                            Departamento</label>
                                        <div class="controls">
                                            <asp:DropDownList ID="ddlDepartamento" runat="server" AppendDataBoundItems="true"
                                                TabIndex="2" CssClass="textInput span10" DataTextField="Departamento" DataValueField="Departamento"
                                                AutoPostBack="True" Enabled="False" OnSelectedIndexChanged="ddlDepartamento_SelectedIndexChanged">
                                                <asp:ListItem Text="Selecione o Departamento" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div id="divDestinatario" class="row-fluid" runat="server" visible="false">
                                <div class="span10">
                                    <div class="control-group">
                                        <label class="control-label">
                                            Destinatário
                                            <br />
                                            <br />
                                            <asp:Button ID="btnTodos" runat="server" Text="Todos" OnClick="btnTodos_Click" />
                                        </label>
                                        &nbsp;<div class="controls">
                                            <asp:Panel ID="pnlListagem" Visible="true" runat="server">
                                                <div style="overflow: scroll; height: 200px;" align="center">
                                                    <asp:CheckBoxList ID="cblServidores" CssClass="alinharControl span10" runat="server"
                                                        DataTextField="Nome" DataValueField="Email" Enabled="true">
                                                    </asp:CheckBoxList>
                                                </div>
                                            </asp:Panel>
                                        </div>
                                    </div>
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
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12 ">
                                <div class="control-group">
                                    <label class="control-label">
                                        Assunto</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtAssunto" CssClass="span10" runat="server" TabIndex="4" Text=""></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row-fluid">
                            <div class="span12 ">
                                <div class="control-group">
                                    <label class="control-label">
                                        Anexar Arquivo</label>
                                    <div class="controls">
                                        <asp:FileUpload ID="fupAnexo" runat="server" TabIndex="5" CssClass=" fitextAreaInput" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <%-- <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        Tipo Anexo</label>
                                    <div class="controls ">
                                        <asp:DropDownList ID="DropDownList2" runat="server" TabIndex="6" CssClass="textAreaInput span4">
                                            <asp:ListItem Value="0">Tipo do Arquivo</asp:ListItem>
                                            <asp:ListItem Value="3">Sem Anexo</asp:ListItem>
                                            <asp:ListItem Value="1">Imagem (Máximo 2mb)</asp:ListItem>
                                            <asp:ListItem Value="2">DOC / PDF / TXT (Máximo 2mb)</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>--%>
                        <%--                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        Mensagem</label>
                                    <div class="controls">
                                        <asp:TextBox ID="txtMensagem" runat="server" Text="" TextMode="MultiLine" CssClass="span10"
                                            TabIndex="7" Rows="8"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>--%>
                        <div class="row-fluid">
                            <div class="span12">
                                <div class="control-group">
                                    <label class="control-label">
                                        <span class="field-required"></span>Mensagem</label>
                                    <div class="controls">
                                        <CKEditor:CKEditorControl ID="editMensagem" Width="470px" Height="200px" TextMode="MultiLine" runat="server"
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
                                    <br />
                                </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="container-fluid">
                        <div class="btn-toolbar" style="margin: 0; text-align: right">
                            <div class="btn-group">
                                <asp:Button ID="btnEnviar" runat="server" CssClass="btn btn-primary" TabIndex="8"
                                    Text="Enviar" OnClick="btnEnviar_Click" UseSubmitBehavior="False" />
                            </div>
                            <div class="btn-group">
                                <asp:Button ID="btnCancelar" runat="server" CssClass="btn btn-toolbar" TabIndex="9"
                                    Text="Cancelar" OnClick="btnCancelar_Click" UseSubmitBehavior="False" />
                            </div>
                        </div>
                    </div>
                    <br />
                </div>
            </div>
            <div class="span2">
            </div>
        </div>
    </asp:Panel>
</asp:Content>
