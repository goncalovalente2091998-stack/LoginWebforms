using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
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

        string passHash = HashPassword(pass);

        string connStr = @"Server=.\SQLEXPRESS;Database=ExercicioSendys;User Id=sa;Password=.,Exercicio123;";

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            SqlCommand cmd = new SqlCommand("LoginUtilizador", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", user);
            cmd.Parameters.AddWithValue("@PasswordHash", passHash);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.HasRows)
            {
                reader.Read();
                string nomeCompleto = reader["NomeCompleto"].ToString();
                int userId = Convert.ToInt32(reader["Id"]); 
             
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
    private string HashPassword(string password)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            byte[] hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }

}