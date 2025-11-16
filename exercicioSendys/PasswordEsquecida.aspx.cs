using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PasswordEsquecida : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
    
    }
    protected void btnEnviar_Click(object sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();

        if (string.IsNullOrEmpty(username))
        {
            lblMsg.Text = "Escreva o username!";
            return;
        }

        lblMsg.CssClass = "text-white bg-danger rounded fw-bold";
        lblMsg.Text = "&nbsp Contacte o administrador para redefinir a password. goncalo_valente1998@hotmail.com &nbsp";
    }
    protected void btnVoltarLogin_Click(object sender, EventArgs e)
    {
        Response.Redirect("Default.aspx");
    }
}


