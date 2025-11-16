<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LoggedIn.aspx.cs" Inherits="LoggedIn" MasterPageFile="~/Site.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-5 ">

        <div class="card bgExercicio text-white p-4 mb-5  noBorder boxShadow rounded text-center">
            <h3 class="mb-0 ">Bem-vindo/a, <asp:Label ID="lblUser" runat="server"></asp:Label>!</h3>
        </div>
     
        <div class="card mb-5 boxShadow">
            <div class="card-header bgExercicio  text-white">
                Opção A
            </div>
            <div class="card-body ">
                <asp:Button ID="btnOpcaoA" runat="server" CssClass="btn btn-primary bgExercicio noBorder btnBoxShadow" Text="Mostrar Primeiro e Penúltimo Nome" OnClick="btnOpcaoA_Click" />

                <div class="mt-3">
                    <asp:Label ID="lblResultadoA" runat="server" CssClass="text-dark"></asp:Label>
                </div>

            </div>
        </div>
      
        <div class="card mb-5 boxShadow">
            <div class="card-header bgExercicio  text-white">
                Opção B
            </div>
            
            <div class="card-body">
                <asp:Label ID="lblInstrucaoB" runat="server" Text="Digite um número para gerar N strings:" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="txtNumero" runat="server" CssClass="form-control mb-2 TxtBoxShadow" Placeholder="Número de strings"></asp:TextBox>
                <asp:Button ID="btnOpcaoB" runat="server" CssClass="btn btn-primary bgExercicio noBorder btnBoxShadow" Text="Gerar Strings" OnClick="btnOpcaoB_Click" />
                <div class="mt-3">
                    <asp:Label ID="lblResultadoB" runat="server" CssClass="text-dark"></asp:Label>
                </div>
            </div>

        </div>

    </div>

</asp:Content>
