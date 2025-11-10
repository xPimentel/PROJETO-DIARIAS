<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucConfirmarEJustificarAcao.ascx.cs" 
    Inherits="ControleDiarias.UserControl.wucConfirmarEJustificarAcao" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<style type="text/css">
    /* Popup related elements   ----------------------------------------------------------*/
    .modalPopup1_Background {
        background: Gray;
        filter: Alpha(Opacity=60); /* para o IE */
        -moz-opacity: 0.6; /* para o FireFox */
        -opacity: 0.6; /* para os outros Navegadores */
        -opacity: 0.7;
        top: 0px !important;
        left: 0px !important;
        position: absolute !important;
        z-index: 5 !important;
    }

    .popupContainer {
        background-color: White;
        border: 2px solid #465c71;
        padding: 0px 0px 0px 0px;
    }

    .popupTitlebar {
        background: url("/UserControl/Imagens/titlebarBack.jpg");
        height: 29px;
    }

    .popupBody {
        font-family: Arial;
        font-weight: normal;
        font-size: 12px;
        color: #000000;
        clear: both;
        padding: 8px;
    }

    .titlebarLeft {
        float: left;
        padding-left: 5px;
        padding-top: 5px;
        font-family: Arial, Helvetica, sans-serif;
        font-weight: bold;
        font-size: 12px;
        color: #FFFFFF;
    }

    .titlebarRight {
        background-position: right;
        background-repeat: no-repeat;
        height: 15px;
        width: 16px;
        float: right;
        cursor: pointer;
        margin-right: 5px;
        margin-top: 5px;
    }

    .contactPageFrame {
        width: 300px;
        height: 260px;
        overflow: auto;
    }

    .icone-excluir {
        width: 60px;
        height: 60px;
        vertical-align: middle;
    }

    .msg-excluir {
        float: left;
    }
</style>
<%--Janela de confirmacao--%>
<span style="display: none;">
    <asp:Button ID="btnDummy" runat="server" Text="Dummy" />
</span>
<asp:Panel ID="pnlConfirmarAcao" Style="display: none" runat="server" CssClass="span5">
    <asp:UpdatePanel ID="updatepanel_item" runat="server">
        <ContentTemplate>
            <div class="popupContainer">
                <div class="popupTitlebar" id="PopupHeader">
                    <div class="titlebarLeft">
                        <span>Confirmar Ação</span>
                    </div>
                    <div class="titlebarRight">
                        <asp:ImageButton ID="btnFechar" runat="server" ImageUrl="Imagens/crossIcon.png" OnClick="btnFechar_Click" />
                    </div>
                </div>
                <div class="popupBody">
                    <div class="row-fluid" style="text-align: center">
                        <img alt="icone-excluir" class="icone-excluir" src="/UserControl/Imagens/alerta.gif" />
                    </div>
                    <asp:Label ID="_msgLabel" CssClass="msg-excluir" runat="server" Font-Bold="True"
                        Text="MENSAGEM..."></asp:Label>
                    <br />
                    <div class="row-fluid">
                        <div class="control-group">
                            <label class="control-label">
                                <span class="field-required">
                            <br />
                            *</span>Justificativa</label>
                            <div class="controls">
                                <asp:TextBox ID="txtJustificativa" runat="server" Text="" CssClass="span12" Rows="3" TextMode="MultiLine"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row-fluid">
                        <span class="field-required" style="font-size: small"><em>*</em></span><span style="font-size: small"><em>Campos
                            de preenchimento obrigatório.</em></span>
                    </div>
                </div>
                <div class="btn-toolbar" style="padding: 8px; border-top: 2px; border-top-style: solid; border-top-color: Gray; text-align: center">
                    <div class="btn-group">
                        <asp:Button ID="btnCancelar" runat="server" TabIndex="-1" Text="Não" CssClass="btn btn-primary"
                            OnClick="btnCancelar_Click" />
                    </div>
                    <div class="btn-group">
                        <asp:Button ID="btnConfirmar" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                            Text="Sim" OnClick="btnConfirmar_Click" UseSubmitBehavior="False" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnConfirmar" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Panel>
<asp:ModalPopupExtender ID="ModalConfirmarAcao" runat="server" TargetControlID="btnDummy"
    PopupControlID="pnlConfirmarAcao">
</asp:ModalPopupExtender>
