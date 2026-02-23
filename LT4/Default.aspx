<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LT4.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="style.css" />

 <title>Emails - Mapilisan</title>

  <script src="main.js"></script>
</head>

<body>
    <header>
        <h2>Email</h2>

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
                    <asp:Label ID="lblName" runat="server" Text="Name:  "></asp:Label>
                    <asp:TextBox ID="txtName" runat="server" MaxLength="50"></asp:TextBox>
                </div>

                <div class="inputRow">
                    <asp:Label ID="lblAge" runat="server" Text="Age:  "></asp:Label>
                    <asp:TextBox ID="txtAge" runat="server" min="1" max="150" TextMode="Number"></asp:TextBox>
                </div>

                <div class="inputRow">
                    <asp:Label ID="lblGender" runat="server" Text="Gender:  "></asp:Label>

                    <div style="margin-right: 2em;">
                        <asp:RadioButton ID="rbMale" runat="server" Text="Male" GroupName="Gender" Checked="true"/>
                        <asp:RadioButton ID="rbFemale" runat="server" Text="Female" GroupName="Gender" />
                    </div>
                </div>

                <div class="inputRow">
                    <asp:Label ID="lblEmail" runat="server" Text="Email:  "></asp:Label>
                    <asp:TextBox ID="txtEmail" runat="server" MaxLength="30"></asp:TextBox>
                    </div>

                <div style="align-self: center; margin-top: 1em;">
                    <asp:Button ID="btnSubmit" CssClass="submitBtn" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
                </div>
             </div>


                <!-- DELETE FORM -->
                <div class="formContainer" id="deleteContainer" style="display: none;">
                    <div class="inputRow">
                        <asp:Label ID="lblDropdown" runat="server" Text="Delete by Name:"></asp:Label>
                        <asp:DropDownList ID="ddlUserNameDelete" ClientIDMode="Static" runat="server"></asp:DropDownList>
                        <asp:Button ID="btnDeleteByRecord" ClientIDMode="Static" runat="server" CssClass="deleteBtn" Text="Delete" OnClientClick="return confirmDeleteUser();" OnClick="btnDeleteByRecord_Click" />
                  </div>

                    <div class="inputRow">
                       <asp:Label ID="lblDeleteLatest" runat="server" Text="Delete Latest Record:"></asp:Label>
                        <asp:Button ID="btnDelete" ClientIDMode="Static" CssClass="deleteBtn" runat="server" Text="Delete" OnClientClick="return confirmDeleteLatestUser();" OnClick="btnDelete_Click" />
                    </div>
                </div>


              <!-- UPDATE FORM -->
              <div class="formContainer" id="updateContainer" style="display: none;">
                <div class="inputRow">
                    <asp:Label ID="lblUpdate" runat="server" Text="Select User to Update:"></asp:Label>
                    <asp:DropDownList ID="ddlUserNameUpdate" ClientIDMode="Static" runat="server"></asp:DropDownList>
                </div>

               <div class="inputRow">
                   <asp:Label ID="lblEditName" runat="server" Text="Updated Name:  "></asp:Label>
                   <asp:TextBox ID="txtEditName" ClientIDMode="Static" runat="server" MaxLength="50"></asp:TextBox>
               </div>

                <div class="inputRow">
                  <asp:Label ID="lblEditAge" runat="server" Text="Updated Age:  "></asp:Label>
                      <asp:TextBox ID="txtEditAge" ClientIDMode="Static" runat="server" min="1" max="150" TextMode="Number"></asp:TextBox>
                    </div>

                 <div class="inputRow">
                 <asp:Label ID="lblEditGender" runat="server" Text="Updated Gender:  "></asp:Label>

                  <div style="margin-right: 2em;">
                            <asp:RadioButton ID="rbEditMale" ClientIDMode="Static" runat="server" Text="Male" GroupName="EditGender" Checked="true"/>
                            <asp:RadioButton ID="rbEditFemale" ClientIDMode="Static" runat="server" Text="Female" GroupName="EditGender" />
                      </div>

                 </div>

                <div class="inputRow">
                        <asp:Label ID="lblEditEmail" runat="server" Text="Updated Email:  "></asp:Label>
                        <asp:TextBox ID="txtEditEmail" ClientIDMode="Static" runat="server" MaxLength="30"></asp:TextBox>
                </div>


              <div style="align-self: center; margin-top: 1em;">
                   <asp:Button ID="btnSubmitUpdate" ClientIDMode="Static" CssClass="submitBtn" runat="server" Text="Update" OnClientClick="return confirmUpdateUser();" OnClick="btnSubmitUpdate_Click"/>

              </div>

                </div>

        
            <asp:Label ID="lblResult" CssClass="result" runat="server"></asp:Label>


        <!-- END of Forms -->
        </div>



   <asp:GridView ID="gridUsers" runat="server" AutoGenerateColumns="false" EmptyDataText="No users found." CssClass="grid">
   <Columns>
       <asp:BoundField Datafield="ID" HeaderText="ID"/>
        <asp:BoundField Datafield="UserName" HeaderText="Name"/>
                <asp:BoundField DataField="Age" HeaderText="Age" />
        <asp:BoundField DataField="Gender" HeaderText="Gender" />
    <asp:BoundField DataField="Email" HeaderText="Email Address" />
            </Columns>
        </asp:GridView>

    </form>

</body>

</html>
