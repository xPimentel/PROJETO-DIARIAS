<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucTelaCarregarArquivo.ascx.cs"
    Inherits="ControleDiarias.UserControl.wucTelaCarregarArquivo" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<style type="text/css">
    .modalBackground
    {
        background-color: Gray;
        filter: alpha(opacity=50);
        opacity: 0.50;
    }
    .updateProgress
    {
        border-width: 1px;
        border-style: solid;
        background-color: #FFFFFF;
        position: absolute;
        width: 180px;
        height: 41px;
    }
</style>
<script type="text/javascript">
    Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginReq);
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endReq);

    function beginReq(sender, args) {
        // shows the Popup
        $find(ModalProgress).show();
    }
    function endReq(sender, args) {
        //  shows the Popup
        $find(ModalProgress).hide();
    }

    function showWait() {
        $get('UpdateProg1').style.display = 'block';
    }

    function showProgressforGenerate() {
        var updateProgress = $get("<%= UpdateProg1.ClientID %>");
        updateProgress.style.display = "inline-block";
        document.getElementById('loadingimg').style.display = "none";
        document.getElementById('progressBackgroundFilter_UpdatePanel').innerHTML = '<asp:Image ID="LoadImage" runat="server" ImageUrl="../UserControl/Imagens/Carregando.gif" /><br/><strong>Generating..</strong>';
    }

</script>
<%--<script type="text/javascript" language="javascript">
    var ModalProgress = '<%= ModalProgress.ClientID %>';        
</script>--%>
<!-- Panel com a tela de Processando -->
<asp:Panel ID="pnlCarregarArq" runat="server">
<asp:Label ID="lblCanlelar" runat="server" Visible="False">0</asp:Label>
    <asp:UpdatePanel ID="updatePanel" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="widget-body form-horizontal">
                <br />
                <div class="row-fluid ">
                    <div class="span12">
                        <div class="control-group">
                            <label class="control-label">
                                <span class="field-required"></span>
                            </label>
                            <asp:FileUpload ID="fupArquivo" runat="server" />
                            <asp:UpdateProgress ID="UpdateProg1" DisplayAfter="0" runat="server" AssociatedUpdatePanelID="updatePanel">
                                <ProgressTemplate>
                                    <div style="position: relative; top: 80%; text-align: center;">
                                        <img src="/UserControl/Imagens/Carregando.gif" style="vertical-align: middle" alt="Processing" />
                                    </div>
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row-fluid">
                <br />
                <div class="btn-toolbar" style="margin: 0; text-align: right">
                    <div class="btn-group">
                        <asp:Button runat="server" Text="Carregar" CssClass="btn btn-primary" ID="btnSubmit"
                            TabIndex="-1" OnClick="btnSubmit_Click" OnClientClick="showProgressforGenerate();"
                            CausesValidation="false" />
                    </div>
                    <div class="btn-group">
                        <asp:Button ID="btnCancelar" runat="server" CssClass="btn" TabIndex="-1" Text="Cancelar"
                            OnClick="btnCancelar_Click" UseSubmitBehavior="False" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSubmit" />
            <asp:PostBackTrigger ControlID="btnCancelar" />
            <%--     <asp:AsyncPostBackTrigger ControlID="btnSubmit" />--%>
        </Triggers>
    </asp:UpdatePanel>
</asp:Panel>
<%--<asp:Panel ID="panelUpdateProgress" runat="server" Style="display: none" CssClass="updateProgress">
    <!-- Ação utilizada no momento do processamento-->
    <asp:UpdateProgress ID="UpdateProg11" DisplayAfter="0" runat="server" AssociatedUpdatePanelID="updatePanel">
        <ProgressTemplate>
            <div style="position: relative; top: 80%; text-align: center;">
                <img src="/UserControl/Imagens/Carregando.gif" style="vertical-align: middle" alt="Processing" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
</asp:Panel>--%>
<!--Este componente irá bloquear o fundo da tela -->
<%--<ajaxToolkit:ModalPopupExtender ID="ModalProgress" runat="server" TargetControlID="panelUpdateProgress"
    BackgroundCssClass="modalBackground" PopupControlID="panelUpdateProgress" />--%>
