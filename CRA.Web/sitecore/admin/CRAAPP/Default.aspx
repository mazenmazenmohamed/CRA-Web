<%@ page language="C#" autoeventwireup="true" codebehind="Default.aspx.cs" inherits="CRA.Web.sitecore.admin.CRAAPP.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>CRA Import Application</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:fileupload id="fuExcelselection" runat="server" />
            <asp:button id="btnUploadFile" runat="server" text="Upload"  OnClick="btnUploadFile_Click"  />
        </div>
    </form>
</body>
</html>
