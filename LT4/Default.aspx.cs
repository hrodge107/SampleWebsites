using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

// Added
using System.Configuration;
using System.Data.OleDb;

namespace LT4
{
    public partial class Default : System.Web.UI.Page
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

        private bool CheckIfNameExists(string name)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    string query = "SELECT COUNT(*) FROM Users WHERE UserName = ?";

                    OleDbCommand cmd = new OleDbCommand(query, conn);

                    cmd.Parameters.AddWithValue("?", name);

                    conn.Open();

                    int match = Convert.ToInt32(cmd.ExecuteScalar());

                    return (match > 0);
                }
            } 

            catch (Exception ex) 
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = ex.Message;
                return false;
            }

        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtAge.Text = "";
            txtEmail.Text = "";
        }

        private void ClearUpdateFields()
        {
            txtEditAge.Text = "";
            txtEditName.Text = "";
            txtEditEmail.Text = "";
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            // Input Fields
            string name = txtName.Text;
            string age = txtAge.Text;
            string email = txtEmail.Text;

            // Gender Radio Button
            string gender = (rbFemale.Checked ? "F" : "M");


            // Check if there's no empty fields
            List<String> fields = new List<String>() { name, age, email };

            foreach (string field in fields)
            {
                if (String.IsNullOrEmpty(field))
                {
                    lblResult.ForeColor = System.Drawing.Color.Red;
                    lblResult.Text = "Please ensure all fields are filled up";
                    return;
                }
            }

            // Existence of User must not duplicated
            if (CheckIfNameExists(name) == true)
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = "User already exists!";
                return;
            }

            // Integer inputs
            try
            {
                int numericAge = int.Parse(age);
            }

            catch (Exception ex)
            {
                lblResult.Text = "Error: " + ex.Message;
                return;
            }


            // Database Connection
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    string query = "INSERT INTO Users ( UserName, Age, Email, Gender) VALUES (?, ?, ?, ?)";
                    OleDbCommand cmd = new OleDbCommand(query, conn);

                    cmd.Parameters.AddWithValue("?", name);
                    cmd.Parameters.AddWithValue("?", age);
                    cmd.Parameters.AddWithValue("?", email);
                    cmd.Parameters.AddWithValue("?", gender);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                lblResult.ForeColor = System.Drawing.Color.Green;
                lblResult.Text = "Added Successfully";
                ClearFields();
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
                    string query = "SELECT ID, UserName FROM Users ORDER BY ID ASC";
                    OleDbCommand cmd = new OleDbCommand(query, conn);

                    conn.Open();
                    ddlUserNameDelete.DataSource = cmd.ExecuteReader();
                    ddlUserNameDelete.DataTextField = "UserName";
                    ddlUserNameDelete.DataValueField = "ID";
                    ddlUserNameDelete.DataBind();

                    ddlUserNameDelete.Items.Insert(0, new ListItem("-- Select a User --", "0"));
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
                    string query = "SELECT ID, UserName FROM Users ORDER BY ID ASC";
                    OleDbCommand cmd = new OleDbCommand(query, conn);

                    conn.Open();
                    ddlUserNameUpdate.DataSource = cmd.ExecuteReader();
                    ddlUserNameUpdate.DataTextField = "UserName";
                    ddlUserNameUpdate.DataValueField = "ID";
                    ddlUserNameUpdate.DataBind();

                    ddlUserNameUpdate.Items.Insert(0, new ListItem("-- Select a User --", "0"));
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
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    string query = "SELECT * from Users";

                    OleDbCommand cmd = new OleDbCommand(query, conn);

                    conn.Open();
                    gridUsers.DataSource = cmd.ExecuteReader();
                    gridUsers.DataBind();
                }
            }

            catch (Exception ex)
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = "Error: " + ex.Message;
            }

        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    string query = "DELETE FROM Users WHERE ID = (SELECT MAX(ID) FROM Users)";
                    OleDbCommand cmd = new OleDbCommand(query, conn);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                lblResult.ForeColor = System.Drawing.Color.Green;
                lblResult.Text = "Delete Success";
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

        protected void btnDeleteByRecord_Click(object sender, EventArgs e)
        {
            string deletedUserName = ddlUserNameDelete.SelectedItem.Text;

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    // None Selected
                    if (ddlUserNameDelete.SelectedValue == "0")
                    {
                        lblResult.ForeColor = System.Drawing.Color.Red;
                        lblResult.Text = "Please select a user to delete!";
                        return;
                    }



                    string query = "DELETE FROM Users WHERE ID = ?";

                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.Parameters.AddWithValue("?", ddlUserNameDelete.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadAccess();
                LoadDropDownUpdate();
                LoadDropdownDelete();

                lblResult.ForeColor = System.Drawing.Color.Green;
                lblResult.Text = $"Deleted [{deletedUserName}] Successfully";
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
            string age = txtEditAge.Text;
            string newEmail = txtEditEmail.Text;

            int newAge;

            // Gender Radio Button
            string newGender = (rbEditFemale.Checked ? "F" : "M");

            if (newName == "" || age == "" || newEmail == "")
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = "Please ensure the fields are filled up!";
                return;
            }

            try
            {
                newAge = Convert.ToInt32(age);
            }

            catch (Exception ex)
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = "Please ensure the age is a number!";
                return;
            }

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    string query = "UPDATE Users SET UserName = ?, Age = ?, Email = ?, Gender = ? WHERE ID = ?";

                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.Parameters.AddWithValue("?", txtEditName.Text);
                    cmd.Parameters.AddWithValue("?", txtEditAge.Text);
                    cmd.Parameters.AddWithValue("?", txtEditEmail.Text);
                    cmd.Parameters.AddWithValue("?", newGender);
                    cmd.Parameters.AddWithValue("?", ddlUserNameUpdate.SelectedValue);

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