<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login - WebForms + Bootstrap</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="Content/Site.css"/>
</head>
<body class="bgLogIn">

    <form id="form" runat="server">
        <div class="container vh-100 d-flex justify-content-center align-items-center">
            <div class="card shadow-sm p-4" style="width: 100%; max-width: 400px;">
                <h3 class="card-title text-center mb-3">Login</h3>

                <asp:Label ID="lblMsg" CssClass="text-danger mb-2 d-block" runat="server"></asp:Label>

                <div class="mb-3">
                    <asp:Label ID="Label1" runat="server" Text="Utilizador:" AssociatedControlID="txtUser" CssClass="form-label"></asp:Label>
                    <asp:TextBox ID="txtUser" runat="server" CssClass="form-control TxtBoxShadow" placeholder="Nome de utilizador"></asp:TextBox>
                </div>

                <div class="mb-3">
                    <asp:Label ID="Label2" runat="server" Text="Password:" AssociatedControlID="txtPass" CssClass="form-label"></asp:Label>
                    <asp:TextBox ID="txtPass" runat="server" CssClass="form-control TxtBoxShadow" TextMode="Password" placeholder="Password"></asp:TextBox>
                </div>

                <div class="d-grid">
                    <asp:Button ID="btnLogin" runat="server" CssClass="btn btn-primary btnBoxShadow" Text="Entrar" OnClick="btnLogin_Click" />
                </div>

                <div class="mt-3 text-center">
                    <a href="PasswordEsquecida">Esqueceu-se da password?</a>  <br /><br />
                    <a href="RegistarUtilizador.aspx">Se ainda não tem conta, por favor clique aqui para registar-se</a>
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>