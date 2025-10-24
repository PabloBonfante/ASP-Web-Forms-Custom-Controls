<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Select.aspx.cs" Inherits="Client.Frm.Select" %>

<%@ Register Assembly="ServerSideControl" Namespace="ServerSideControl.Controls" TagPrefix="Zr" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>ZR Select</title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>ZR Select</h1>
        <Zr:Select ID="Select1" runat="server" Text="Hello Word" />
    </form>
</body>
</html>
