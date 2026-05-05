<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="figura20_17_PRACT4_6439050.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
     
<asp:Label runat="server" Text="Product" />
   <asp:SqlDataSource runat="server" ID="sdsListBoxProduct"
    ConnectionString="<%$ConnectionStrings:SportsPlay%>"
    SelectCommand="SELECT ProductID, Product
                   FROM Product
                   ORDER BY Product;">
</asp:SqlDataSource>

            <br />

<asp:ListBox runat="server" ID="libProduct"
    DataSourceID="sdsListBoxProduct"
    DataTextField="Product"
    DataValueField="ProductID"
    Rows="7" /> 
        </div>
    </form>
</body>
</html>
