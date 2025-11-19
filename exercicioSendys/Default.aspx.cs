using BCrypt.Net; 
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string user = txtUser.Text.Trim();
        string pass = txtPass.Text.Trim(); 

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            lblMsg.CssClass = "text-white bg-danger rounded fw-bold mb-2";
            lblMsg.Text = "&nbsp Username e password são obrigatórios! &nbsp";
            return;
        }

        string connStr = ConfigurationManager.ConnectionStrings["ExercicioSendysDB"].ConnectionString;
        string storedHash = null;
        int userId = -1;
        string nomeCompleto = null;

        using (SqlConnection conn = new SqlConnection(connStr))
        {  
            SqlCommand cmd = new SqlCommand("GetUtilizadorHash", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", user);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.HasRows)
            {
                reader.Read();
                storedHash = reader["PasswordHash"].ToString();
                nomeCompleto = reader["NomeCompleto"].ToString();
                userId = Convert.ToInt32(reader["Id"]);
            }
         
        } 

    
        if (storedHash != null && BCrypt.Net.BCrypt.Verify(pass, storedHash))
        {           
            Session["UserId"] = userId;
            Session["Username"] = user;
            Session["NomeCompleto"] = nomeCompleto;

            Response.Redirect("LoggedIn.aspx");
        }
        else
        {
       
            lblMsg.CssClass = "text-white bg-danger rounded fw-bold mb-2";
            lblMsg.Text = "&nbsp Dados inválidos! &nbsp";
        }
    }
}