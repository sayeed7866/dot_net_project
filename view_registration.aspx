<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="view_registration.aspx.cs" Inherits="my_new_dot_net.view_registration" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body id="Edit">
    <form id="form1" runat="server">
        <div>
        </div>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
            <Columns>
                <asp:BoundField DataField="id" HeaderText="id" />
                <asp:BoundField DataField="Name" HeaderText="Name" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="gender" HeaderText="gender" />
                <asp:BoundField DataField="Dob" HeaderText="Dob" />
                <asp:BoundField DataField="Dept" HeaderText="Dept" />
                <asp:BoundField DataField="password" HeaderText="password" />
                <asp:BoundField />
                <asp:BoundField DataField="Login_id" HeaderText="Login_id" SortExpression="Login_id" />
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton runat="server" CommandArgument='<%# Eval("id") %>' onclick="Unnamed_Click">Edit</asp:LinkButton>                      
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton1" runat="server" CommandArgument='<%# Eval ("id") %>' onclick="LinkButton1_Click"> Delete</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <p>
            <asp:Label ID="Label1" runat="server" Text="id"></asp:Label>
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
        </p>
        <asp:Label ID="Label2" runat="server" Text="Name"></asp:Label>
&nbsp;<asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
        <p>
            <asp:Label ID="Label3" runat="server" Text="Email"></asp:Label>
            <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
        </p>
        <p>
            <asp:Label ID="Label4" runat="server" Text="gender"></asp:Label>
            <asp:RadioButton ID="Male" runat="server" Text="Male" />
            <asp:RadioButton ID="Female" runat="server" Text="Female" />
        </p>
        <asp:Label ID="Label5" runat="server" Text="Dob"></asp:Label>
        <asp:DropDownList ID="DropDownList1" runat="server">
        </asp:DropDownList>
        <asp:DropDownList ID="DropDownList2" runat="server">
        </asp:DropDownList>
        <asp:DropDownList ID="DropDownList3" runat="server">
        </asp:DropDownList>
        <p>
            <asp:Label ID="Label6" runat="server" Text="Dept"></asp:Label>
            <asp:DropDownList ID="DropDownList4" runat="server" AutoPostBack="True">
                <asp:ListItem Value="-1">select</asp:ListItem>
                <asp:ListItem Value="-1">Billing</asp:ListItem>
                <asp:ListItem Value="-1">HR</asp:ListItem>
                <asp:ListItem Value="-1">IT</asp:ListItem>
                <asp:ListItem></asp:ListItem>
            </asp:DropDownList>
        </p>
        <p>
            <asp:Label ID="Label7" runat="server" Text="password"></asp:Label>
            <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
        </p>
        <p>
            <asp:Button ID="Button1" runat="server" Text="Update" OnClick="Button1_Click" />
        </p>
    </form>
</body>
</html>
