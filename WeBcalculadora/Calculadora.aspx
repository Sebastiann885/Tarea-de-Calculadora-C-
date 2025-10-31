<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Calculadora.aspx.cs" Inherits="WeBcalculadora.Calculadora" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Calculadora</title>
    <style>
        body {
            background-color: #f0f8ff;
            font-family: Arial, sans-serif;
        }

        h1 {
            color: mediumpurple;
            text-align: center;
        }

        .seccion {
            margin-top: 15px;
        }

        .seccion label, .seccion input {
            margin: 5px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Calculadora</h1>
            <br />
            <asp:Label ID="lresultado" runat="server" Font-Size="XX-Large" ForeColor="Red"></asp:Label>
            <asp:Label ID="lresultado1" runat="server" Font-Size="XX-Large" ForeColor="Red"></asp:Label>
            <asp:Label ID="lresultado2" runat="server" Font-Size="XX-Large" ForeColor="Red"></asp:Label>
            <asp:Label ID="lresultado3" runat="server" Font-Size="XX-Large" ForeColor="Red"></asp:Label>
            <br />
            <asp:Label ID="Label1" runat="server" Text="Número 1:"></asp:Label>
            <asp:TextBox ID="tvalor1" runat="server"></asp:TextBox>
            <br />
            <asp:Label ID="Label2" runat="server" Text="Número 2:"></asp:Label>
            <asp:TextBox ID="tvalor2" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Button ID="bcalcular" runat="server" Text="Calcular" OnClick="bcalcular_Click" />
        </div>

        <!-- Radios -->
        <div class="seccion">
            <asp:RadioButton ID="rsuma" Text="Sumar" GroupName="op" runat="server" />
            <asp:RadioButton ID="rresta" Text="Restar" GroupName="op" runat="server" />
        </div>

        <!-- Checkboxes -->
        <div class="seccion">
            <asp:CheckBox ID="Csuma" Text="Sumar" runat="server" />
            <br />
            <asp:CheckBox ID="Cresta" Text="Restar" runat="server" />
        </div>

        <!-- Dropdown -->
        <div class="seccion">
            <asp:DropDownList ID="Dlista" runat="server">
                <asp:ListItem>Suma</asp:ListItem>
                <asp:ListItem>Resta</asp:ListItem>
                <asp:ListItem>Multiplicacion</asp:ListItem>
                <asp:ListItem>Division</asp:ListItem>
            </asp:DropDownList>
        </div>

        <!-- ListBox -->
        <div class="seccion">
            <asp:ListBox ID="ListBox1" runat="server" SelectionMode="Multiple">
                <asp:ListItem>Suma</asp:ListItem>
                <asp:ListItem>Resta</asp:ListItem>
                <asp:ListItem>Multiplicacion</asp:ListItem>
                <asp:ListItem>Division</asp:ListItem>
            </asp:ListBox>
        </div>
    </form>
</body>
</html>
