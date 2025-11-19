using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Perfil : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["ExercicioSendysDB"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Default.aspx");
                return;
            }

            CarregarPerfil();
        }
    }
    private void CarregarPerfil()
    {
        int userId = Convert.ToInt32(Session["UserId"]);

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            SqlCommand cmd = new SqlCommand("SelecionarPerfil", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", userId);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtNomeCompleto.Text = dr["NomeCompleto"]?.ToString();
                txtTelefone.Text = dr["Telefone"]?.ToString();
                txtMorada.Text = dr["Morada"]?.ToString();

                if (dr["DataNascimento"] != DBNull.Value)
                    txtDataNascimento.Text = Convert.ToDateTime(dr["DataNascimento"]).ToString("yyyy-MM-dd");

                if (dr["Foto"] != DBNull.Value)
                {
                    byte[] foto = (byte[])dr["Foto"];
                    string base64 = Convert.ToBase64String(foto);
                    imgFoto.ImageUrl = $"data:image/png;base64,{base64}";
                }
                else
                {
                    imgFoto.ImageUrl = ""; 
                }
            }
        }
    }
    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        int userId = Convert.ToInt32(Session["UserId"]);

        string nome = txtNomeCompleto.Text.Trim();
        string telefone = txtTelefone.Text.Trim();
        string morada = txtMorada.Text.Trim();

        DateTime? dataNasc = null;
        if (!string.IsNullOrWhiteSpace(txtDataNascimento.Text))
            dataNasc = Convert.ToDateTime(txtDataNascimento.Text);

        byte[] fotoBytes = null;
        if (fileFoto.HasFile)
        {
            using (BinaryReader br = new BinaryReader(fileFoto.PostedFile.InputStream))
            {
                fotoBytes = br.ReadBytes(fileFoto.PostedFile.ContentLength);
            }
        }

        if (!Regex.IsMatch(telefone, @"^[0-9]+$") && telefone != "")
        {
            lblMsg.Text = "&nbsp O telefone deve conter apenas números! &nbsp";
            lblMsg.CssClass = "text-white bg-danger rounded fw-bold";
            return;
        }

        if (dataNasc.HasValue)
        {
            int idade = DateTime.Today.Year - dataNasc.Value.Year;

            if (dataNasc.Value.Date > DateTime.Today.AddYears(-idade))
                idade--;

            if (idade < 16)
            {
                lblMsg.Text = "&nbsp O utilizador deve ter pelo menos 16 anos! &nbsp";
                lblMsg.CssClass = "text-white bg-danger rounded fw-bold";
                return;
            }
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            lblMsg.Text = "&nbsp O nome completo não pode estar vazio! &nbsp";
            lblMsg.CssClass = "text-white bg-danger rounded fw-bold";
            return;
        }
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();
   
            SqlCommand cmdNome = new SqlCommand("AtualizarNomeCompleto", conn);
            cmdNome.CommandType = CommandType.StoredProcedure;
            cmdNome.Parameters.AddWithValue("@UserId", userId);
            cmdNome.Parameters.AddWithValue("@NomeCompleto", nome);
            cmdNome.ExecuteNonQuery();

            Session["NomeCompleto"] = nome;

            SqlCommand cmd = new SqlCommand("AtualizarPerfil", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@Telefone", telefone);
            cmd.Parameters.AddWithValue("@Morada", morada);

            if (dataNasc.HasValue)
                cmd.Parameters.AddWithValue("@DataNascimento", dataNasc.Value);
            else
                cmd.Parameters.AddWithValue("@DataNascimento", DBNull.Value);
            if (fotoBytes != null)
            {
                SqlParameter paramFoto = new SqlParameter("@Foto", SqlDbType.VarBinary, -1);
                paramFoto.Value = fotoBytes;
                cmd.Parameters.Add(paramFoto);
            }
            cmd.ExecuteNonQuery();
        }

        lblMsg.Text = "&nbsp Perfil atualizado com sucesso! &nbsp";
        lblMsg.CssClass = "text-white bg-success rounded fw-bold";

        CarregarPerfil();
    }
}



    
