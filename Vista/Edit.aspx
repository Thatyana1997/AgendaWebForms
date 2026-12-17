<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Edit.aspx.cs" Async="true" Inherits="AgendaWebForms.Vista.Edit" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Editar Contacto - Agenda Web</title>
    <link href="Estilos.css" rel="stylesheet" /> 
</head>
<body>
    <form id="form1" runat="server">
        <div class="formulario-container">
            <h2 class="formulario-titulo">Editar Contacto</h2>
            <label id= "lblMensaje" runat="server"></label>
            <!-- Campo oculto para el ID -->
            <asp:HiddenField ID="hdnId" runat="server" />
            
            <!-- Campo Nombre -->
            <div class="formulario-campo">
                <label class="formulario-label">Nombre Completo</label>
                <asp:TextBox ID="txtNombre" runat="server" 
                    CssClass="formulario-input" 
                    placeholder="Ej: Tatiana Brenes Campos"
                    required="required" />
                <div class="formulario-error">El nombre es obligatorio</div>
            </div>
            
            <!-- Campo Email -->
            <div class="formulario-campo">
                <label class="formulario-label">Correo Electrónico</label>
                <asp:TextBox ID="txtEmail" runat="server" 
                    CssClass="formulario-input" 
                    placeholder="ejemplo@correo.com"
                    TextMode="Email"
                    required="required" />
                <div class="formulario-error">Ingrese un email válido</div>
            </div>
            
            <!-- Campo Teléfono -->
            <div class="formulario-campo">
                <label class="formulario-label">Número Telefónico</label>
                <asp:TextBox ID="txtTelefono" runat="server" 
                    CssClass="formulario-input" 
                    placeholder="+506 8888 8888" />
            </div>
            
            <!-- Información adicional (solo lectura) -->
            <div class="info-adicional">
                <h4>Información del Sistema</h4>
                
                <!-- Fecha Adición -->
                <div class="formulario-campo">
                    <label class="formulario-label">Fecha de Creación</label>
                    <asp:TextBox ID="txtFechaAdicion" runat="server" 
                        CssClass="formulario-input campo-lectura" 
                        ReadOnly="true" />
                </div>
                
                <!-- Adicionado Por -->
                <div class="formulario-campo">
                    <label class="formulario-label">Creado Por</label>
                    <asp:TextBox ID="txtAdicionadoPor" runat="server" 
                        CssClass="formulario-input campo-lectura" 
                        ReadOnly="true" />
                </div>
                
                <!-- Fecha Modificación -->
                <div class="formulario-campo">
                    <label class="formulario-label">Fecha de Modificación</label>
                    <asp:TextBox ID="txtFechaModificacion" runat="server" 
                        CssClass="formulario-input campo-lectura" 
                        ReadOnly="true" />
                </div>
                
                <!-- Modificado Por -->
                <div class="formulario-campo">
                    <label class="formulario-label">Modificado Por</label>
                    <asp:TextBox ID="txtModificadoPor" runat="server" 
                        CssClass="formulario-input campo-lectura" 
                        ReadOnly="true" />
                </div>
            </div>
            
            <!-- Botones -->
            <div class="formulario-botonera">
                <asp:Button ID="btnGuardar" runat="server" 
                    Text="Guardar Cambios" 
                    OnClick="btnGuardar_Click" />
                
                <asp:LinkButton ID="btnCancelar" runat="server" 
                    Text="Cancelar" 
                    OnClick="btnCancelar_Click" />
            </div>
        </div>
    </form>
</body>
</html>