<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Create.aspx.cs" Async="true"
    Inherits="AgendaWebForms.Vista.Create" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Crear Contacto - Agenda Web</title>

    <!-- Google Fonts -->
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700&display=swap" rel="stylesheet">

    <!-- Estilos principales -->
    <link href="Estilos.css" rel="stylesheet" />


</head>
<body>
    <form id="form1" runat="server">
        <div class="tarjeta-container">
            <div class="tarjeta">
                <h1 class="tarjeta-titulo">
                    <i class="fas fa-address-card"></i>
                    Crear Nuevo Contacto
                </h1>

                <label id= "lblMensaje" runat="server"></label>
                 
                <div class="tarjeta-campo">
                    <label class="tarjeta-label"> Nombre</label>
                    <asp:TextBox ID="txtNombre" runat="server"
                        CssClass="tarjeta-input" 
                        required="required" /> 
                </div>
                 
                <div class="tarjeta-campo">
                    <label class="tarjeta-label">  
                    Email
                    </label>
                    <asp:TextBox ID="txtEmail" runat="server"
                        CssClass="tarjeta-input" 
                        TextMode="Email"
                        required="required" />
                </div>
                 
                <div class="tarjeta-campo">
                    <label class="tarjeta-label">
                        <i class="fas fa-phone"></i>
                        Número Telefónico
                    </label>
                    <asp:TextBox ID="txtTelefono" runat="server"
                        CssClass="tarjeta-input"
                        TextMode="Phone" />

                </div>

                <!-- Botones -->
                <div class="tarjeta-botonera">
                    <asp:Button ID="btnGuardar" runat="server"
                        CssClass="tarjeta-boton tarjeta-boton-guardar"
                        Text="Guardar Contacto"
                        OnClick="btnGuardar_Click" />

                    <asp:LinkButton ID="btnCancelar" runat="server"
                        CssClass="tarjeta-boton tarjeta-boton-cancelar"
                        Text="Cancelar"
                        OnClick="btnCancelar_Click" />
                </div>

                <!-- Información adicional -->
                <div style="text-align: center; margin-top: 20px; font-size: 12px; color: #999;">
                </div>
            </div>
        </div>
    </form>
</body>
</html>
