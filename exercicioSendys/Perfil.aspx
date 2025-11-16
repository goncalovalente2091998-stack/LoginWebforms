<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Perfil.aspx.cs" Inherits="Perfil" MasterPageFile="~/Site.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-5 mb-5">

        <div class="row justify-content-center ">
            <div class="col-md-6 ">

                <div class="card shadow-lg">
                    <div class="card-header bgExercicio text-white text-center ">
                        <h4>O Meu Perfil</h4>
                    </div>

                    <div class="card-body">
                        <asp:Label ID="lblMsg" runat="server" CssClass="fw-bold"></asp:Label>

                        <div class="text-center mb-3 ">
                            <asp:Image ID="imgFoto" runat="server" Width="150" Height="150"
                                CssClass="rounded-circle border " />
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Alterar Foto:</label>
                            <asp:FileUpload ID="fileFoto" runat="server" CssClass="form-control TxtBoxShadow" />
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Nome Completo:</label>
                            <asp:TextBox ID="txtNomeCompleto" runat="server" CssClass="form-control TxtBoxShadow "></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Telefone:</label>
                            <asp:TextBox ID="txtTelefone" runat="server" CssClass="form-control TxtBoxShadow"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Morada:</label>
                            <asp:TextBox ID="txtMorada" runat="server" CssClass="form-control  TxtBoxShadow"
                                            TextMode="MultiLine" Rows="2"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Data de Nascimento:</label>
                            <asp:TextBox ID="txtDataNascimento" runat="server" CssClass="form-control TxtBoxShadow" TextMode="Date"></asp:TextBox>
                        </div>

                        <div class="text-center">
                            <asp:Button ID="btnGuardar" runat="server" CssClass="btn btn-dark px-4 btnBoxShadow"
                                        Text="Guardar Alterações" OnClick="btnGuardar_Click" />
                        </div>

                    </div>
                </div>

            </div>
        </div>

    </div>

</asp:Content>

