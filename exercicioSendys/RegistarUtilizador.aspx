<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RegistarUtilizador.aspx.cs" Inherits="RegistarUtilizador" %>

<!DOCTYPE html>
<html lang="pt">
<head runat="server">
    <meta charset="UTF-8">
    <title>Registo</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="Content/Site.css">
</head>
<body class="bgLogIn">
    <form id="form1" runat="server">
        <div class="container vh-100 d-flex justify-content-center align-items-center">
            <div class="card p-4 shadow-sm" style="max-width: 400px; width: 100%;">
                <h3 class="card-title text-center mb-3">Registo</h3>

                <asp:Label ID="lblMsg" runat="server" CssClass="text-danger mb-2 d-block"></asp:Label>

                <div class="mb-3">
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control TxtBoxShadow" Placeholder="Username"></asp:TextBox>
                </div>
                <div class="mb-3">
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control TxtBoxShadow" TextMode="Password" Placeholder="Password"></asp:TextBox>
                </div>
                <div class="mb-3">
                    <asp:TextBox ID="txtNomeCompleto" runat="server" CssClass="form-control TxtBoxShadow" Placeholder="Nome Completo"></asp:TextBox>
                </div>

                <div class="d-grid mb-2">
                    <asp:Button ID="btnRegisto" runat="server" CssClass="btn btn-primary btnBoxShadow" Text="Registar" OnClick="btnRegisto_Click" />
                </div>

                <div class="text-center mt-2">
                     <a href="Default.aspx" style="color: #0d6efd; text-decoration: none;">Voltar ao Login</a>
                </div>
            </div>
        </div>
    </form>
</body>
</html>