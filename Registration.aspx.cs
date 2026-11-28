using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
namespace my_new_dot_net
{
    public partial class new_dot_net : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data source = DESKTOP-80RA59D\\SQLEXPRESS; Initial catalog=dotNet_newProject; Integrated security=True");
        protected void Page_Load(object sender, EventArgs e)

        {
            if (!IsPostBack)
            {
                int i, j, k;
                for (i = 1; i < 31; i++)
                {
                    DropDownList1.Items.Add(i.ToString());
                }
                for (j = 1; j < 12; j++)
                {
                    DropDownList2.Items.Add(j.ToString());
                }
                for (k = 1980; k < 2024; k++)
                {
                    DropDownList3.Items.Add(k.ToString());
                }



            }

        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string gen = "", date1 = "";
            if (RadioButton1.Checked == true)
            {
                gen = "Male";
            }
            else
            {
                gen = "female";
            }
            date1= DropDownList1.Text+"/"+DropDownList2.Text+"/"+DropDownList3.Text;

            string query = "insert into Registration_tb values('"+ txt_name.Text +"', '"+txt_email.Text +"','"+ gen +"','"+ date1 +"','"+ DropDownList4.Text+"','"+txt_password.Text +"')";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            string query1 = "insert into Login_tb values('" + txt_email.Text + "', '" + txt_password.Text + "','admin','pending',(select max(id)from Registration_tb))";
            SqlCommand cmd1 = new SqlCommand(query1, con);
            con.Open();

            cmd1.ExecuteNonQuery();
            con.Close();

            DropDownList1.SelectedValue = "-1";
            DropDownList2.SelectedValue = "-1";
            DropDownList3.SelectedValue = "-1";
            DropDownList4.SelectedValue = "-1";
            txt_name.Text = "";
            txt_email.Text = "";
            txt_password.Text = "";
            RadioButton1.Checked = false;
            RadioButton2.Checked = false;

        }

        protected void DropDownList4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

