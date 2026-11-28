<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Registration.aspx.cs" Inherits="my_new_dot_net.new_dot_net" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:Label ID="Label1" runat="server" Text="Name"></asp:Label>
        <asp:TextBox ID="txt_name" runat="server" OnTextChanged="TextBox1_TextChanged" style="margin-bottom: 1px"></asp:TextBox>
        <p>
            <asp:Label ID="Label2" runat="server" Text="Email"></asp:Label>
            <asp:TextBox ID="txt_email" runat="server"></asp:TextBox>
        </p>
        <asp:Label ID="Label3" runat="server" Text="gender"></asp:Label>
        <asp:RadioButton ID="RadioButton1" runat="server" Text="Male" />
        <asp:RadioButton ID="RadioButton2" runat="server" Text="Female" />
        <p>
            <asp:Label ID="Label4" runat="server" Text="dob"></asp:Label>
            <asp:DropDownList ID="DropDownList1" runat="server">
                <asp:ListItem Value="-1">select</asp:ListItem>
            </asp:DropDownList>
            <asp:DropDownList ID="DropDownList2" runat="server">
                <asp:ListItem Value="-1">select</asp:ListItem>
            </asp:DropDownList>
            <asp:DropDownList ID="DropDownList3" runat="server">
                <asp:ListItem Value="-1">select</asp:ListItem>
            </asp:DropDownList>
        </p>
        <asp:Label ID="Label5" runat="server" Text="Dept"></asp:Label>
        <asp:DropDownList ID="DropDownList4" runat="server" OnSelectedIndexChanged="DropDownList4_SelectedIndexChanged">
            <asp:ListItem Value="-1">select</asp:ListItem>
            <asp:ListItem>Billing</asp:ListItem>
            <asp:ListItem>HR</asp:ListItem>
            <asp:ListItem>IT</asp:ListItem>
        </asp:DropDownList>
        <p>
            <asp:Label ID="Label6" runat="server" Text="password"></asp:Label>
            <asp:TextBox ID="txt_password" runat="server"></asp:TextBox>
        </p>
        <p>
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Submit" />
        </p>
    </form>
</body>
</html>
