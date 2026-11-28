using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace my_new_dot_net
{
    public partial class view_registration : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data source = DESKTOP-80RA59D\\SQLEXPRESS; Initial catalog=dotNet_newProject; Integrated security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bindgrid();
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
        public void bindgrid()
        {
            
            string query = "select * from Registration_tb inner join Login_tb on Registration_tb.id = Login_tb.id";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();

        }


        protected void Unnamed_Click(object sender, EventArgs e)
        {
            string gen = "";
            int id = Convert.ToInt32((sender as LinkButton).CommandArgument);
            String qry = "select * from Registration_tb where id=" + id + "";
            SqlCommand cmd = new SqlCommand(qry, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                TextBox1.Text = dt.Rows[0][0].ToString();
                TextBox2.Text = dt.Rows[0][1].ToString();
                TextBox3.Text = dt.Rows[0][2].ToString();
                gen = dt.Rows[0][3].ToString();
                if (gen == "male")
                {
                    Male.Checked = true;
                }
                    else {
                        Female.Checked = true;

                    }
                TextBox4.Text = dt.Rows[0][6].ToString();

                string stringToSplit = dt.Rows[0][4].ToString();
                string[] arrayOfString = stringToSplit.Split('/');
                DropDownList1.Text = arrayOfString[0];
                DropDownList2.Text = arrayOfString[1];
                DropDownList3.Text = arrayOfString[2];
                DropDownList4.Text = dt.Rows[0][5].ToString();

            }

        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string gen = "", date1 = "";
            if (Male.Checked == true)
            {
                gen = "Male";
            }
            else
            {
                gen = "Female";
            }
            date1 = DropDownList1.Text + "/" + DropDownList2.Text + "/" + DropDownList3.Text;

            string query = "update Registration_tb set Name='" + TextBox2.Text + "', Email='" + TextBox3.Text + "',gender='" + gen + "',Dob='" + date1 + "', Dept='" + DropDownList4.Text + "' where id=" + TextBox1.Text + "";
            SqlCommand cmd = new SqlCommand(query, con);
            string query1 = "update Login_tb set Email='" + TextBox3.Text + "',password='" + TextBox4.Text + "' where id=" + TextBox1.Text + "";
            SqlCommand cmd1 = new SqlCommand(query1, con);
            con.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            con.Close();
            bindgrid();
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32((sender as LinkButton).CommandArgument);
            SqlCommand cmd = new SqlCommand("delete from Registration_tb where id=" + id + "", con);
            SqlCommand cmd1 = new SqlCommand("delete from Login_tb where id=" + id + "", con);
            con.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            con.Close();
            bindgrid();
        }
    }
}
