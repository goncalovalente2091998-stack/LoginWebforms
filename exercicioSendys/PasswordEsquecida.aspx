<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PasswordEsquecida.aspx.cs" Inherits="PasswordEsquecida" %>

<!DOCTYPE html>
<html lang="pt">
<head runat="server">
    <meta charset="UTF-8">
    <title>Esqueceu a Password</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-dark">
    <form runat="server">
        <div class="container vh-100 d-flex justify-content-center align-items-center">
            <div class="card p-4 shadow-sm" style="max-width: 400px; width:100%;">
                <h3 class="card-title text-center mb-3">Esqueceu a Password</h3>

                <asp:Label ID="lblMsg" runat="server" CssClass="text-danger mb-2 d-block"></asp:Label>

                <div class="mb-3">
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" Placeholder="Username"></asp:TextBox>
                </div>

                <div class="d-grid mb-2">
                    <asp:Button ID="btnEnviar" runat="server" CssClass="btn btn-primary" Text="Recuperar Password" OnClick="btnEnviar_Click" />
                </div>

                <div class="d-grid">
                    <asp:Button ID="btnVoltarLogin" runat="server" CssClass="btn btn-secondary" Text="Voltar ao Login" OnClick="btnVoltarLogin_Click" />
                </div>

            </div>
        </div>
    </form>
</body>
</html>