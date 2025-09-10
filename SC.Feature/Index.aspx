<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="Sample35.Index" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel runat="server" ID="ScriptPanel"></asp:Panel>
    <asp:Label ID="result" runat="server" />

    <form id="form1" runat="server" class="form-horizontal">
        <asp:Panel runat="server" ID="LoginLogoutPanel"></asp:Panel>
        <asp:HyperLink ID="loginBtnEn" Text="Login [en]" NavigateUrl="~/SingleSignOn.aspx?lang=en" runat="server" CssClass="btn btn-primary"/>
        <asp:HyperLink ID="loginBtnAr" Text="Login [ar]" NavigateUrl="~/SingleSignOn.aspx?lang=ar" runat="server" CssClass="btn btn-primary"/>
        <asp:Button ID="logoutBtnEn" Text="Logout [en]" runat="server" Class="btn btn-primary" OnClick="LogoutBtnEn_Click" />
        <asp:Button ID="logoutBtnAr" Text="Logout [ar]" runat="server" Class="btn btn-primary" OnClick="LogoutBtnAr_Click" />
        <br>
        <br>
        <div class="row" id="atq" visible="false" runat="server">
            <div class="col-sm-4">
                <div class="form-group">
                    <label class="col-sm-3 control-label" for="AttributeToQueryTxtBox">Attribute to Query</label>
                    <div class="col-sm-9">
                        <asp:TextBox runat="server" ID="AttributeToQueryTxtBox" Text="" CssClass="form-control" />
                    </div>
                </div>
            </div>
            <div class="col-sm-8">
                <asp:Button runat="server" Text="Query attributes" ID="AtqBtn" OnClick="AtqBtn_OnClick" Class="btn btn-primary" />
            </div>
        </div>
    </form>

    <div class="row">
        <div class="col-sm-6">
            <asp:Panel runat="server" ID="Credentials"></asp:Panel>
        </div>
        <div class="col-sm-6">
            <asp:Panel runat="server" ID="AtqResult"></asp:Panel>
        </div>
    </div>
</asp:Content>
