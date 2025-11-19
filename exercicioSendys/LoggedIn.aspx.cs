using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LoggedIn : System.Web.UI.Page
{

    string connStr = ConfigurationManager.ConnectionStrings["ExercicioSendysDB"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["Username"] == null)
                Response.Redirect("Default.aspx");

            string nomeOriginal = Session["NomeCompleto"].ToString().Trim();
            lblUser.Text = CapitalizarNome(nomeOriginal);
        }
    }
    protected void btnOpcaoA_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(lblResultadoA.Text))
        {
            lblResultadoA.Text = "";
            lblResultadoA.CssClass = "";
            return;
        }
  
        if (Session["NomeCompleto"] != null)
        {
            string nomeCompleto = Session["NomeCompleto"].ToString();
            string[] nomes = nomeCompleto.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (nomes.Length >= 2)
            {
                string primeiro = CapitalizarNome(nomes[0]);
                string penultimo = CapitalizarNome(nomes[nomes.Length - 2]);

                lblResultadoA.CssClass = "text-dark";
                lblResultadoA.Text = $"Primeiro nome: {primeiro} <br> Penúltimo nome: {penultimo}";
            }
            else
            {
                lblResultadoA.CssClass = "text-white bg-danger rounded fw-bold";
                lblResultadoA.Text = "&nbsp Nome completo não tem penúltimo nome. &nbsp";
            }
        }
    }
    protected void btnOpcaoB_Click(object sender, EventArgs e)
    {
        lblResultadoB.Text = "";

        if (!int.TryParse(txtNumero.Text.Trim(), out int N))
        {
            lblResultadoB.CssClass = "text-white bg-danger rounded fw-bold";
            lblResultadoB.Text = "&nbsp Por favor, insira um número válido. &nbsp";
            return;
        }

        if (N <= 0)
        {
            lblResultadoB.CssClass = "text-white bg-danger rounded fw-bold";
            lblResultadoB.Text = "&nbsp O número deve ser maior que zero. &nbsp";
            return;
        }

        int max = 1000;
        if (N > max)
        {
            lblResultadoB.CssClass = "text-white bg-danger rounded fw-bold";
            lblResultadoB.Text = $"&nbsp Número muito grande! Limite máximo: {max} &nbsp";
            return;
        }

        Random rnd = new Random();
        var stringsGeradas = new HashSet<string>();

        while (stringsGeradas.Count < N)
        {
            char[] caracteres = new char[10];
            string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            for (int i = 0; i < 10; i++)
            {
                if (i == 1) caracteres[i] = 'A';
                else if (i == 8) caracteres[i] = 'B';
                else caracteres[i] = chars[rnd.Next(chars.Length)];
            }

            string novaString = new string(caracteres);
            stringsGeradas.Add(novaString);
        }

        lblResultadoB.CssClass = "text-dark"; 
        lblResultadoB.Text = string.Join("<br/>", stringsGeradas);
    }
    private string CapitalizarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome)) return "";
        string[] partes = nome.Split(' ');
        for (int i = 0; i < partes.Length; i++)
        {
            if (partes[i].Length > 0)
            {
                partes[i] = char.ToUpper(partes[i][0]) + partes[i].Substring(1).ToLower();
            }
        }
        return string.Join(" ", partes);
    }
}




