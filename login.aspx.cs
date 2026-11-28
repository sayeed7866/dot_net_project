using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace my_new_dot_net
{
    public partial class login : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data source = DESKTOP-80RA59D\\SQLEXPRESS; Initial catalog=dotNet_newProject; Integrated security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label3.Visible = false;
            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            String query = "select * from Login_tb where Email='" + TextBox1.Text + "' and password='" + TextBox2.Text + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                Response.Redirect("AdminHome.aspx");
            }
            else
            {
                Label3.Visible = true;
                Label3.Text = "invalied email id or password";
            }

        }
    }
}