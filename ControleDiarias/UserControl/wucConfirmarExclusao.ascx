<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucConfirmarExclusao.ascx.cs"
    Inherits="ControleDiarias.UserControl.wucConfirmarExclusao" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<style type="text/css">
    /* Popup related elements   ----------------------------------------------------------*/
    .modalPopup1_Background
    {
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
    
    .popupContainer
    {
        background-color: White;
        border: 2px solid #465c71;
        padding: 0px 0px 0px 0px;
    }
    
    .popupTitlebar
    {
        background: url("/UserControl/Imagens/titlebarBack.jpg");
        height: 29px;
    }
    
    .popupBody
    {
        font-family: Arial;
        font-weight: normal;
        font-size: 12px;
        color: #000000;
        clear: both;
        padding: 8px;
    }
    
    .titlebarLeft
    {
        float: left;
        padding-left: 5px;
        padding-top: 5px;
        font-family: Arial, Helvetica, sans-serif;
        font-weight: bold;
        font-size: 12px;
        color: #FFFFFF;
    }
    
    .titlebarRight
    {
        background-position: right;
        background-repeat: no-repeat;
        height: 15px;
        width: 16px;
        float: right;
        cursor: pointer;
        margin-right: 5px;
        margin-top: 5px;
    }
    
    .contactPageFrame
    {
        width: 300px;
        height: 260px;
        overflow: auto;
    }
    
    .icone-excluir
    {
        width: 60px;
        height: 60px;
        vertical-align: middle;
    }
    
    .msg-excluir
    {
        float: left;
    }
</style>
<%--Janela de confirmacao--%>
<span style="display: none;">
    <asp:Button ID="btnDummy" runat="server" Text="Dummy" />
</span>
<asp:Panel ID="pnlConfirmarExclusao" Style="display: none" runat="server" CssClass="span3">
    <asp:UpdatePanel ID="updatepanel_item" runat="server">
        <ContentTemplate>
            <div class="popupContainer">
                <div class="popupTitlebar" id="PopupHeader">
                    <div class="titlebarLeft">
                        <span>Confirmar Exclusão</span>
                    </div>
                    <div class="titlebarRight">
                        <asp:ImageButton ID="btnFechar" runat="server" ImageUrl="Imagens/crossIcon.png" OnClick="btnFechar_Click" />
                    </div>
                </div>
                <div class="popupBody">
                    <div class="row-fluid" style="text-align: center">
                        <img alt="icone-excluir" class="icone-excluir" src="/UserControl/Imagens/delete-big.jpg" />
                    </div>
                    <asp:Label ID="_msgLabel" CssClass="msg-excluir" runat="server" Font-Bold="true"
                        Text="Você tem certeza que deseja excluir..."></asp:Label>
                    <br />
                </div>
                <div class="btn-toolbar" style="padding: 8px; border-top: 2px; border-top-style: solid;
                    border-top-color: Gray; text-align: center">
                    <div class="btn-group">
                        <asp:Button ID="btnCancelar" runat="server" TabIndex="-1" Text="Não" CssClass="btn btn-primary"
                            OnClick="btnCancelar_Click" />
                    </div>
                    <div class="btn-group">
                        <asp:Button ID="btnExcluir" runat="server" CssClass="btn btn-primary" TabIndex="-1"
                            Text="Sim" OnClick="btnExcluir_Click" UseSubmitBehavior="False" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcluir" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Panel>
<asp:ModalPopupExtender ID="ModalConfirmarExclusao" runat="server" TargetControlID="btnDummy"
    PopupControlID="pnlConfirmarExclusao">
</asp:ModalPopupExtender>
