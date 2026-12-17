<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Async="true" Inherits="AgendaWebForms.Vista.Index" %>


<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Lista de Contactos</title>
    <link href="Estilos.css" rel="stylesheet" /> 
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2 class="titulo-principal">Lista de Contactos</h2> 
            
            <label id= "lblMensaje" runat="server"></label>
             
            <asp:GridView ID="GridViewContactos" runat="server" AutoGenerateColumns="False"
                OnRowCommand="GridViewContactos_RowCommand"
                DataKeyNames="Id"
                CssClass="gridview"
                HeaderStyle-CssClass="gridview-header"
                RowStyle-CssClass="gridview-row"
                AlternatingRowStyle-CssClass="gridview-alternating">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="ID" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="Email" HeaderText="Email" />
                    <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="Edit" 
                                CommandArgument='<%# Eval("Id") %>' 
                                CssClass="boton-editar"
                                Text="Editar" />
                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" 
                                CommandArgument='<%# Eval("Id") %>' 
                                CssClass="boton-eliminar"
                                Text="Eliminar" 
                                OnClientClick="return confirm('¿Está seguro de eliminar este contacto?');" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <br />
            <asp:LinkButton ID="btnCreate" runat="server" OnClick="btnCreate_Click" 
                CssClass="boton-crear"
                Text="Crear Nuevo Contacto" />
        </div>
    </form>
</body>
</html>

