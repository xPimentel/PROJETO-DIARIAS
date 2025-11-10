<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucExibirNoticia.ascx.cs" Inherits="ControleDiarias.UserControl.wucExibirNoticia" %>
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
</style>
<%--Janela de confirmacao--%>
<span style="display: none;">
    <asp:Button ID="btnDummy" runat="server" Text="Dummy" />
</span>
<asp:Panel ID="pnlExibirNoticia" Style="display: none" runat="server" CssClass="span9">
    <asp:UpdatePanel ID="updatepanel_item" runat="server">
        <ContentTemplate>
            <div class="popupContainer">
                <div class="popupTitlebar" id="PopupHeader">
                    <div class="titlebarLeft">
                        Notícia
                    </div>
                    <div class="titlebarRight">
                        <asp:ImageButton ID="btnFechar" runat="server" ImageUrl="Imagens/crossIcon.png" OnClick="btnFechar_Click" />
                    </div>
                </div>
                <div class="popupBody">
                    <h2>
                        <font face="Tahoma" size="4"><asp:Label ID="lblTitulo" runat="server" Text="TITULO"></asp:Label></font>&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblData" runat="server" Text="DATA"></asp:Label>
                    </h2>
                    <br />
                    <div class="content well">
                        <div style="overflow: auto; max-height: 300px; text-align: left">
                            <p>
                                <font face="Tahoma" size="3">
                                    <asp:Label ID="lblNoticia" runat="server" Text="TEXTO DA NOTICIA"></asp:Label>
                                </font>
                            </p>
                        </div>
                    </div>
                    <br />
                </div>
                <div class="btn-toolbar" style="padding: 8px; border-top: 2px; border-top-style: solid; border-top-color: Gray; text-align: center">
                    <div class="btn-group">
                        <asp:Button ID="btnConfirmarLeitura" runat="server" TabIndex="-1" Text="Confirmar a leitura da notícia"
                            CssClass="btn btn-primary" OnClick="btnConfirmarLeitura_Click" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnConfirmarLeitura" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Panel>
<asp:ModalPopupExtender ID="ModalExibirNoticia" runat="server" TargetControlID="btnDummy"
    PopupControlID="pnlExibirNoticia">
</asp:ModalPopupExtender>
