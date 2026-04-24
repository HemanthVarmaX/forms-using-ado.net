<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="login_ado.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblfirstname" runat="server" Text="Firstname" ></asp:Label><br />
            <asp:TextBox ID="txtfirstname" runat="server"></asp:TextBox><br />
            <asp:RequiredFieldValidator ID="rfvfirstname" runat="server" ControlToValidate="txtfirstname" ErrorMessage="First name is required" ForeColor="Red"></asp:RequiredFieldValidator><br />
            <asp:Label ID="lbllastname" runat="server" Text="Lastname" ></asp:Label><br />
               <asp:TextBox ID="txtLastname" runat="server"></asp:TextBox><br />
          <asp:RequiredFieldValidator ID="RfvLastname" runat="server" ControlToValidate="txtLastname" ErrorMessage="LAST name is required" ForeColor="Red"></asp:RequiredFieldValidator><br />

             <asp:Label ID="lblnumber" runat="server" Text="Number" ></asp:Label><br />
             <asp:TextBox ID="txtnumber" runat="server"></asp:TextBox><br />
            
             <asp:RequiredFieldValidator ID="Rfvnumber" runat="server" ControlToValidate="txtnumber" ErrorMessage="Number  is required" ForeColor="Red"></asp:RequiredFieldValidator><br /> <br />

            <asp:Button ID="btnsubmit" runat="server" Text="Submit" OnClick="btnsubmit_Click" />
        </div>
    </form>
</body>
</html>
 