using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace login_ado
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=He-Man-Th;Initial Catalog=logindb;Integrated Security=True;");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Insert into logins values('"+txtusername.Text+"','"+txtpassword.Text+"')",conn);

            cmd.ExecuteNonQuery();
            Response.Write(" Login details  submitted succesfully");



            conn.Close();

            txtusername.Text = " ";
            txtpassword.Text = "";



        }
    }
}