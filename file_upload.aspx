<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="file_upload.aspx.cs" Inherits="my_new_dot_net.file_upload" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
        <asp:Label ID="Label1" runat="server" Text="HLOStaff"></asp:Label>
        <asp:DropDownList ID="DropDownList1" runat="server">
        </asp:DropDownList>
        <p>
            <asp:Label ID="Label2" runat="server" Text="Photo"></asp:Label>
            <asp:FileUpload ID="FileUpload1" runat="server" />
        </p>
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Upload" />
    </form>
</body>
</html>
