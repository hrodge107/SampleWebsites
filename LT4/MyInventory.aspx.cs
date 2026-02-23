using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LT4
{
    public partial class MyInventory : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["MyAccessConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAccess();
                LoadDropdownDelete();
                LoadDropDownUpdate();
            }

        }

        private void ClearFields()
        {
            txtProductName.Text = "";
            txtProductDes.Text = "";
            txtProductQuantity.Text = "";

        }

        private void ClearUpdateFields()
        {
            txtEditName.Text = "";
            txtEditDes.Text = "";
            txtEditQuantity.Text = "";
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string productName = txtProductName.Text;
            string productDes = txtProductDes.Text;

            string quantity = txtProductQuantity.Text;
            int productQuantity; 
            

            if (productName == "" || productDes == "" || quantity == "")
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = "Please ensure the fields are filled up!";
                return;
            }

            try
            {
                productQuantity = Convert.ToInt32(txtProductQuantity.Text);
            }

            catch (Exception ex)
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = "Please ensure the quantity is a number!";
                return;
            }


            try
            {
                // Start DB Connection
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    string query = "INSERT INTO Inventory ( ProductName, ProductDescription, Quantity) VALUES (?, ?, ?)";

                    OleDbCommand cmd = new OleDbCommand(query, conn);

                    cmd.Parameters.AddWithValue("?", productName);
                    cmd.Parameters.AddWithValue("?", productDes);
                    cmd.Parameters.AddWithValue("?", productQuantity);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                lblResult.ForeColor = System.Drawing.Color.Green;
                lblResult.Text = "Product added successfully!";
                ClearFields();

                // Load Update
                LoadAccess();
                LoadDropdownDelete();
                LoadDropDownUpdate();
               
            }

            catch (Exception ex)
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = ex.Message;
                return;
            }
        }

        private void LoadDropdownDelete()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    string query = "SELECT ProductID, ProductName FROM Inventory ORDER BY ProductID ASC";
                    OleDbCommand cmd = new OleDbCommand(query, conn);

                    conn.Open();
                    ddlProductNameDelete.DataSource = cmd.ExecuteReader();
                    ddlProductNameDelete.DataTextField = "ProductName";
                    ddlProductNameDelete.DataValueField = "ProductID";
                    ddlProductNameDelete.DataBind();

                    ddlProductNameDelete.Items.Insert(0, new ListItem("-- Select a Product --", "0"));
                }
            }

            catch (Exception ex)
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = $"Error has occurred. {ex.Message}";
                return;
            }
        }

        private void LoadDropDownUpdate()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    string query = "SELECT ProductID, ProductName FROM Inventory ORDER BY ProductID ASC";
                    OleDbCommand cmd = new OleDbCommand(query, conn);

                    conn.Open();
                    ddlProductNameUpdate.DataSource = cmd.ExecuteReader();
                    ddlProductNameUpdate.DataTextField = "ProductName";
                    ddlProductNameUpdate.DataValueField = "ProductID";
                    ddlProductNameUpdate.DataBind();

                    ddlProductNameUpdate.Items.Insert(0, new ListItem("-- Select a Product --", "0"));
                }
            }

            catch (Exception ex)
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = $"Error has occurred. {ex.Message}";
                return;
            }
        }

        private void LoadAccess()
        {
            string connString = ConfigurationManager.ConnectionStrings["MyAccessConn"].ConnectionString;

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    string query = "SELECT * from Inventory";

                    OleDbCommand cmd = new OleDbCommand(query, conn);

                    conn.Open();
                    gridInventory.DataSource = cmd.ExecuteReader();
                    gridInventory.DataBind();
                }
            }

            catch (Exception ex)
            {
                lblResult.ForeColor = System.Drawing.Color.Green;
                lblResult.Text = "Error: " + ex.Message;
            }

        }

        // Old LT4 Function
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    string query = "DELETE FROM Inventory WHERE ProductID = (SELECT MAX(ProductID) FROM Inventory)";
                    OleDbCommand cmd = new OleDbCommand(query, conn);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                lblResult.ForeColor = System.Drawing.Color.Green;
                lblResult.Text = "Delete Success";

                LoadAccess();
                LoadDropDownUpdate();
                LoadDropdownDelete();
            }

            catch (Exception ex)
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = ex.Message;
                return;
            }

        }

        protected void btnDeleteByRecord_Click(object sender, EventArgs e)
        {
            string deletedProductName = ddlProductNameDelete.SelectedItem.Text;

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    // None Selected
                    if (ddlProductNameDelete.SelectedValue == "0")
                    {
                        lblResult.ForeColor = System.Drawing.Color.Red;
                        lblResult.Text = "Please select a product to delete!";
                        return;
                    }



                    string query = "DELETE FROM Inventory WHERE ProductID = ?";

                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.Parameters.AddWithValue("?",ddlProductNameDelete.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadAccess();
                LoadDropDownUpdate();
                LoadDropdownDelete();

                lblResult.ForeColor = System.Drawing.Color.Green;
                lblResult.Text = $"Deleted [{deletedProductName}] Successfully";
            }

            catch (Exception ex)
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = "Error in Deletion: " + ex.Message;
                return;
            }

        }

        protected void btnSubmitUpdate_Click(object sender, EventArgs e)
        {
            string newName = txtEditName.Text;
            string newDes = txtEditDes.Text;
            string quantity = txtEditQuantity.Text;

            int newQuantity;

            if (newName == "" || newDes == "" || quantity == "")
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = "Please ensure the fields are filled up!";
                return;
            }

            try
            {
                newQuantity = Convert.ToInt32(quantity);
            }

            catch (Exception ex)
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = "Please ensure the quantity is a number!";
                return;
            }

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    string query = "UPDATE Inventory SET ProductName = ?, ProductDescription = ?, Quantity = ? WHERE ProductID = ?";

                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.Parameters.AddWithValue("?", txtEditName.Text);
                    cmd.Parameters.AddWithValue("?", txtEditDes.Text);
                    cmd.Parameters.AddWithValue("?", txtEditQuantity.Text);
                    cmd.Parameters.AddWithValue("?", ddlProductNameUpdate.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                lblResult.ForeColor = System.Drawing.Color.Green;
                lblResult.Text = "Update Success";

                ClearUpdateFields();

                LoadAccess();
                LoadDropDownUpdate();
                LoadDropdownDelete();
            }

            catch (Exception ex)
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = "Error in Updating: " + ex.Message;
                return;
            }
        }


    }
}