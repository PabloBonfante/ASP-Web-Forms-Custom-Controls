<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Select.aspx.cs" Inherits="Client.Frm.Select" %>

<%@ Register Assembly="ServerSideControl" Namespace="ServerSideControl.Controls" TagPrefix="Zr" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>ZR Select</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-sRIl4kxILFvY47J16cr9ZwB07vP4J8+LH7qKQnuqkuIAvNWLzeN8tE5YBujZqJLB" crossorigin="anonymous" />
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/js/bootstrap.bundle.min.js" integrity="sha384-FKyoEForCGlyvwx9Hj09JcYn3nv7wiPVlz7YYwJrWVcXK/BmnVDxM+D2scQbITxI" crossorigin="anonymous"></script>
</head>
<body>
    <form id="form1" runat="server">
        <br />
        <span>Zr Select Single</span>
        <br />
        <Zr:Select ID="Select1" runat="server" IsMultiSelect="false" >
            <asp:ListItem Text="Option 1" Value="1" Selected="True" />
            <asp:ListItem Text="Option 2" Value="2" />
            <asp:ListItem Text="Option 3" Value="3" />
        </Zr:Select>

        <br />
        <span>Zr Select Multiple</span>
        <br />
        <Zr:Select ID="Select2" runat="server" TotalPages="10" Width="300">
            <asp:ListItem Text="Option 1" Value="1" Selected="True" />
            <asp:ListItem Text="Option 2" Value="2" Selected="True" />
            <asp:ListItem Text="Option 3" Value="3" />
            <asp:ListItem Text="Option 4 esta super lago xp sdfa asdsd asdasf" Value="4" />
        </Zr:Select>

        <br />
        <span>DropDownList</span>
        <br />
        <asp:CheckBoxList ID="CheckBoxList1" runat="server" RepeatLayout="UnorderedList">
            <asp:ListItem Text="Option 1" Value="1" />
            <asp:ListItem Text="Option 2" Value="2" />
            <asp:ListItem Text="Option 3" Value="3" /> 
        </asp:CheckBoxList>
    </form>
</body>
</html>
