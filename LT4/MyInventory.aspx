<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MyInventory.aspx.cs" Inherits="LT4.MyInventory" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <link rel="stylesheet" href="style.css" />
    <title>Inventory - Mapilisan</title>
    <script src="main.js"></script>
</head>

<body>

    <header>
        <h2>Inventory</h2>

        <div class="links">
            <a href="Default.aspx">Email</a>
            <a href="MyInventory.aspx">Inventory</a>
        </div>
    </header>

    <!-- Confirmation Modal -->
    <div id="confirmModal" class="modalOverlay">
        <div class="modalBox">
            <h3>Confirm Action</h3>
            <p id="confirmMessage"></p>
            <div class="modalButtons">
                <button type="button" class="btnCancel" onclick="closeConfirmModal()">Cancel</button>
                <button type="button" class="btnConfirm" onclick="confirmAction()">Confirm</button>
            </div>
        </div>
    </div>

    <form id="mainFormBody" runat="server">

        <div id="controlContainers">

            <!-- Changes the View -->
            <div class="headerControls">
                <asp:Button ID="btnShowAdd" runat="server" ClientIDMode="Static" Text="Add View" CssClass="toggle active" OnClientClick="showForm('add'); return false;" />
                <asp:Button ID="btnShowDelete" runat="server" ClientIDMode="Static" Text="Delete View" CssClass="toggle" OnClientClick="showForm('delete'); return false;" />
                <asp:Button ID="btnShowUpdate" runat="server" ClientIDMode="Static" Text="Update View" CssClass="toggle" OnClientClick="showForm('update'); return false;" />
            </div>

            <!-- INPUT FORM -->
            <div class="formContainer" id="addContainer">

                <div class="inputRow">
                    <asp:Label ID="lblProductName" runat="server" Text="Product Name:  "></asp:Label>
                    <asp:TextBox ID="txtProductName" runat="server" MaxLength="50"></asp:TextBox>
                </div>

                <div class="inputRow">
                    <asp:Label ID="lblProductDes" CssClass="bigTextbox" runat="server" Text="Description:"></asp:Label>
                    <asp:TextBox ID="txtProductDes" runat="server"></asp:TextBox>
                </div>


                <div class="inputRow">
                    <asp:Label ID="lblProductQuantity" runat="server" Text="Quantity:  "></asp:Label>
                    <asp:TextBox ID="txtProductQuantity" runat="server" min="1" max="999" TextMode="Number"></asp:TextBox>
                </div>


                <div style="align-self: center; margin-top: 1em;">
                    <asp:Button ID="btnSubmit" CssClass="submitBtn" runat="server" Text="Submit" OnClick="btnSubmit_Click"/>

                </div>

            </div>


            <!-- DELETE FORM -->
            <div class="formContainer" id="deleteContainer" style="display: none;">
                <div class="inputRow">
                    <asp:Label ID="lblDropdown" runat="server" Text="Delete by Name:"></asp:Label>
                    <asp:DropDownList ID="ddlProductNameDelete" runat="server"></asp:DropDownList>
                    <asp:Button ID="btnDeleteByRecord" runat="server" CssClass="deleteBtn" Text="Delete" OnClientClick="return confirmDelete();" OnClick="btnDeleteByRecord_Click" />
                </div>

                <div class="inputRow">
                    <asp:Label ID="lblDeleteLatest" runat="server" Text="Delete Latest Record:"></asp:Label>
                    <asp:Button ID="btnDelete" ClientIDMode="Static" CssClass="deleteBtn" runat="server" Text="Delete" OnClientClick="return confirmDeleteLatest();" OnClick="btnDelete_Click" />
                </div>
           </div>


            <!-- UPDATE FORM -->
            <div class="formContainer" id="updateContainer" style="display: none;">

                <div class="inputRow">
                    <asp:Label ID="lblUpdate" runat="server" Text="Select Product to Update:"></asp:Label>
                    <asp:DropDownList ID="ddlProductNameUpdate" runat="server"></asp:DropDownList>
                </div>

                <div class="inputRow">
                    <asp:Label ID="lblEditName" runat="server" Text="Updated Name:  "></asp:Label>
                    <asp:TextBox ID="txtEditName" runat="server" MaxLength="50"></asp:TextBox>
                </div>

                <div class="inputRow">
                    <asp:Label ID="lblEditDes" CssClass="bigTextbox" runat="server" Text="Updated Description:"></asp:Label>
                    <asp:TextBox ID="txtEditDes" runat="server"></asp:TextBox>
                </div>


                <div class="inputRow">
                    <asp:Label ID="lblEditQuantity" runat="server" Text="Updated Quantity:  "></asp:Label>
                    <asp:TextBox ID="txtEditQuantity" runat="server" min="1" max="999" TextMode="Number"></asp:TextBox>
                </div>


                <div style="align-self: center; margin-top: 1em;">
                    <asp:Button ID="btnSubmitUpdate" CssClass="submitBtn" runat="server" Text="Update" OnClientClick="return confirmUpdate();" OnClick="btnSubmitUpdate_Click"/>

                </div>

            </div>

 
           <asp:Label ID="lblResult" CssClass="result" runat="server"></asp:Label>
            
     </div>



    <asp:GridView ID="gridInventory" runat="server" AutoGenerateColumns="true" EmptyDataText="No products found." CssClass="grid">
    </asp:GridView>

    </form>


</body>


</html>
