using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace login_ado
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            SqlConnection conn = new SqlConnection("Data Source=He-Man-Th;Initial Catalog=registrationdb;Integrated Security=True;");

            conn.Open();

            SqlCommand cmd = new SqlCommand("Insert into details values ('"+txtfirstname.Text+"','"+txtLastname.Text+"','"+txtnumber.Text+"')", conn);

            cmd.ExecuteNonQuery();

            Response.Write("form submitted succesfully");


            conn.Close();
        }
    }
}