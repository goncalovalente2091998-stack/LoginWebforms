using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RegistarUtilizador : System.Web.UI.Page
{
    string connStr = @"Server=.\SQLEXPRESS;Database=ExercicioSendys;User Id=sa;Password=.,Exercicio123;";

    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnRegisto_Click(object sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text.Trim();
        string nomeCompleto = txtNomeCompleto.Text.Trim();

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(nomeCompleto))
        {
            lblMsg.CssClass = "text-white bg-danger rounded fw-bold mb-2";
            lblMsg.Text = "&nbsp Por favor preencha todos os campos! &nbsp";
            return;
        }

        if (!ValidarPassword(password))
        {
            lblMsg.CssClass = "text-white bg-danger rounded fw-bold mb-2";
            lblMsg.Text = "&nbsp A password deve ter pelo menos 1 letra <br> &nbsp maiúscula, 1 número e 1 caracter especial! &nbsp";
            return;
        }

        string passwordHash = HashPassword(password);
        int userId = 0;

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            SqlCommand cmd = new SqlCommand("RegistarUtilizador", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
            cmd.Parameters.AddWithValue("@NomeCompleto", nomeCompleto);

            SqlParameter outputId = new SqlParameter("@NewUserId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outputId);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();

                userId = (int)outputId.Value;

                if (userId > 0)
                {
                    Session["UserId"] = userId;
                    Session["Username"] = username;
                    Session["NomeCompleto"] = nomeCompleto;

                    lblMsg.CssClass = "text-white bg-success rounded fw-bold";
                    lblMsg.Text = "&nbsp Registo efetuado com sucesso! &nbsp";
                    Response.Redirect("LoggedIn.aspx");
                }
                else
                {
                    lblMsg.CssClass = "text-white bg-danger rounded fw-bold mb-2";
                    lblMsg.Text = "&nbsp Username já existe! &nbsp";
                }
            }
            catch (Exception ex)
            {
                lblMsg.CssClass = "text-white bg-danger rounded fw-bold";
                lblMsg.Text = "&nbsp Erro: " + ex.Message +"&nbsp";
            }
        }
    }
    private bool ValidarPassword(string password)
    {
        string pattern = @"^(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*(),.?""{}|<>]).+$";
        return Regex.IsMatch(password, pattern);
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
    protected void btnVoltarLogin_Click(object sender, EventArgs e)
    {
        Response.Redirect("Default.aspx");
    }

}