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
    public partial class file_upload : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data source = DESKTOP-80RA59D\\SQLEXPRESS; Initial catalog=dotNet_newProject; Integrated security=True");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                String query = "select * from Registration_tb";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DropDownList1.DataSource = dt;
                DropDownList1.DataTextField = "Name";
                DropDownList1.DataValueField = "id";
                DropDownList1.DataBind();
            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (FileUpload1.HasFile)
            {
                FileUpload1.SaveAs(Server.MapPath("~/upimage/" + FileUpload1.FileName));
                Label1.Text = FileUpload1.FileName;
                String qry = "INSERT INTO File_upload_tb(File_name, id) VALUES('" + Label1.Text + "', '" + DropDownList1.SelectedValue +"')";
                SqlCommand cmd = new SqlCommand(qry,con);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            else
            {
                Label1.Text = "No File Uploaded.";
            }

        }
    }
}