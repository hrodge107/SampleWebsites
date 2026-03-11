<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="MK_Website.Admin.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>

    <style>
        * {
            box-sizing: border-box;
            font-family: Arial;
            margin: 0;
            padding: 0;
        }

        html, body {
            height: 100%;
        }

        #form1 {
            height: 100%;
            position: relative;
        }

        #main {
            display: flex;
            justify-content: center;
            align-items: center;

            background-image: linear-gradient(to bottom, #008900, #005500);
            min-height: 100%;
            padding: 1px 0;
        }

        #loginForm {
            height: 50%;
            width: 40%;
            color: white;

            display: flex;
            flex-direction: column;
            padding: 1em 3em;
            gap: 1em;

            border: 1px solid #004400; 
            background-image: linear-gradient(to top, #005800 0%, #005400 100%);
            box-shadow: 0 10px 25px rgba(0, 0, 0, 0.3);
            border-radius: 8px;
        }

        .btn {
            font-weight: 700;
            padding: 0.5em 2em;
            align-self: center;
            border-radius: 2em;
            color: white;
            background-color: #c5a028;
            border: 1px solid #997604;
            margin-top: 2em;
            transition: background-color 0.3s ease, transform 0.2s;
        }

        .btn:hover {
            background-color: #aa850b;
            transform: translateY(-2px);
        }

        .txt {
            border-radius: 1em;
            border: none;
            height: 2em;
            width: 100%;
            padding: 0 1em;
        }

        p {
            font-size: 0.9em;
        }

        h1, h3 {
            text-align: center;
            font-weight: 700;
            color: #c5a028;
        }

        .stone-left, .stone-right {
            position: fixed;
            bottom: 0;
            height: 12em;
            z-index: 1;
        }

        .stone-left {
            left: 0;
        }

        .stone-right {
            right: 0;
            transform: scaleX(-1);
        }

    </style>
</head>

<body>

    <form id="form1" runat="server">
        <div id="main">

            <div id="loginForm">
                <h1>MASAHEKING</h1>
                <h3>WELLNESS SPA</h3>
                <br />

                <p>Email or Username</p>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="txt"></asp:TextBox>

                <p>Password</p>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="txt" TextMode="Password"></asp:TextBox>
            
            <br /> 

                <asp:Button ID="btnSignIn" runat="server" CssClass="btn" Text="Sign In"/>
            <br /> <br />
            </div>

            <asp:Image ID="imgStonesLeft" runat="server" ImageUrl="~/Admin/images/stone.png" AlternateText="Stones" CssClass="stone-left" />
            <asp:Image ID="imgStonesRight" runat="server" ImageUrl="~/Admin/images/stone.png" AlternateText="Stones" CssClass="stone-right" />
        </div>

    </form>


</body>

</html>