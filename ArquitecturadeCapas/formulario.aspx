<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="formulario.aspx.cs" Inherits="ArquitecturadeCapas.formulario" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            height: 26px;
        }
        .auto-style3 {
            width: 289px;
        }
        .auto-style4 {
            height: 26px;
            width: 289px;
        }
        .auto-style5 {
            width: 395px;
        }
        .auto-style6 {
            height: 26px;
            width: 395px;
        }
        .auto-style7 {
            width: 289px;
            height: 29px;
        }
        .auto-style8 {
            width: 395px;
            height: 29px;
        }
        .auto-style9 {
            height: 29px;
        }
        .auto-style10 {
            width: 289px;
            height: 33px;
        }
        .auto-style11 {
            width: 395px;
            height: 33px;
        }
        .auto-style12 {
            height: 33px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <table class="auto-style1">
        <tr>
            <td class="auto-style4"></td>
            <td class="auto-style6"></td>
            <td class="auto-style2"></td>
        </tr>
        <tr>
            <td class="auto-style10">
                <asp:Label ID="lblCod_citas" runat="server" Text="Codigo Cita:"></asp:Label>
            </td>
            <td class="auto-style11">
                <asp:TextBox ID="txtcod_citas" runat="server"></asp:TextBox>
            </td>
            <td class="auto-style12">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar Cita" OnClick="btnGuardar_Click" />
            </td>
        </tr>
        <tr>
            <td class="auto-style3">
                <asp:Label ID="lblfecha" runat="server" Text="Fecha:"></asp:Label>
            </td>
            <td class="auto-style5">
                <asp:TextBox ID="txtfecha" runat="server"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style3">
                <asp:Label ID="lblHora" runat="server" Text="Hora:"></asp:Label>
            </td>
            <td class="auto-style5">
                <asp:TextBox ID="txthora" runat="server"></asp:TextBox>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style3">
                <asp:Label ID="lblidpaciente" runat="server" Text="ID Paciente:"></asp:Label>
            </td>
            <td class="auto-style5">
                <asp:TextBox ID="txtidpaciente" runat="server"></asp:TextBox>
            </td>
            <td>
                <asp:Button ID="btnconsultarcita" runat="server" Text="Consultar cita" OnClick="btnconsultarcita_Click" />
            </td>
        </tr>
        <tr>
            <td class="auto-style4">
                <asp:Label ID="Label5" runat="server" Text="Label"></asp:Label>
            </td>
            <td class="auto-style6">
                <asp:Label ID="Label11" runat="server" Text="Label"></asp:Label>
            </td>
            <td class="auto-style2">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style4">
                <asp:Label ID="lblidmedico" runat="server" Text="ID Medico:"></asp:Label>
            </td>
            <td class="auto-style6">
                <asp:TextBox ID="txtidmedico" runat="server"></asp:TextBox>
            </td>
            <td class="auto-style2">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style4">
                <asp:Label ID="Label7" runat="server" Text="Label"></asp:Label>
            </td>
            <td class="auto-style6">
                <asp:Label ID="Label12" runat="server" Text="Label"></asp:Label>
            </td>
            <td class="auto-style2">
                <asp:Button ID="btnanularcita" runat="server" Text="Anular Cita" OnClick="btnanularcita_Click" />
            </td>
        </tr>
        <tr>
            <td class="auto-style7">
                <asp:Label ID="lblvalor" runat="server" Text="Valor:"></asp:Label>
            </td>
            <td class="auto-style8">
                <asp:TextBox ID="txtvalor" runat="server"></asp:TextBox>
            </td>
            <td class="auto-style9"></td>
        </tr>
        <tr>
            <td class="auto-style4">
                <asp:Label ID="lbldignostico" runat="server" Text="Diagnostico:"></asp:Label>
            </td>
            <td class="auto-style6">
                <asp:TextBox ID="txtdignostico" runat="server"></asp:TextBox>
            </td>
            <td class="auto-style2">
                <asp:Label ID="lblrespuesta" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="auto-style3">
                <asp:Label ID="lblNAcompañante" runat="server" Text="Nombre del Acompañante:"></asp:Label>
            </td>
            <td class="auto-style5">
                <asp:TextBox ID="txtNacompañante" runat="server"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style3">&nbsp;</td>
            <td class="auto-style5">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style4"></td>
            <td class="auto-style6"></td>
            <td class="auto-style2"></td>
        </tr>
        <tr>
            <td class="auto-style10">
                &nbsp;</td>
            <td class="auto-style11"></td>
            <td class="auto-style12"></td>
        </tr>
        <tr>
            <td class="auto-style3">&nbsp;</td>
            <td class="auto-style5">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style4"></td>
            <td class="auto-style6"></td>
            <td class="auto-style2"></td>
        </tr>
        <tr>
            <td class="auto-style3">&nbsp;</td>
            <td class="auto-style5">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style3">&nbsp;</td>
            <td class="auto-style5">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style3">&nbsp;</td>
            <td class="auto-style5">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style3">&nbsp;</td>
            <td class="auto-style5">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>
        <div>
        </div>
    </form>
</body>
</html>

