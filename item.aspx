<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="item.aspx.cs" Inherits="my_new_dot_net.item" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
        <asp:DataList ID="DataList1" runat="server" DataKeyField="id" DataSourceID="SqlDataSource1" RepeatDirection="Horizontal">
            <ItemTemplate>
                <br />
                id:
                <asp:Label ID="Label1" runat="server" Text='<%# Eval("id") %>' />
                <br />
                Name:
                <asp:Label ID="Label2" runat="server" Text='<%# Eval("Name")%>' />
                <br />
                Photo:<br />
                <asp:Image ID="Image1" runat="server" ImageUrl='<%# "upimage/"+Eval("File_name") %>' width="200px" Height="200px"/>
                <br />
                <br />
                <br />
            </ItemTemplate>
        </asp:DataList>


        <asp:SqlDataSource ID="SqlDataSource1"
            runat="server"
            ConnectionString="Data source=DESKTOP-80RA59D\SQLEXPRESS; Initial catalog=dotNet_newProject; Integrated security=True"
            ProviderName="System.Data.SqlClient"
            SelectCommand="Select * from File_upload_tb inner join Registration_tb on registration_tb.id=File_upload_tb.id">
            </asp:SqlDataSource>
    </form>
</body>
</html>
