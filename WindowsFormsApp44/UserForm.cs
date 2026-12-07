using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Hansaka_017_GUI_CW_2026
{
    public partial class UserForm : Form
    {
        public UserForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            Theme.StyleGrid(dgvUsers);

        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }
        private void LoadUsers()
        {
            Connection db = new Connection();
            try
            {
                db.conn.Open();
                db.cmd.CommandText = "SELECT userID, userNAME, ROLE FROM USERT";
                db.sqlda.SelectCommand = db.cmd;

                DataTable dt = new DataTable();
                db.sqlda.Fill(dt);
                dgvUsers.DataSource = dt;
            }
            catch (SqlException)
            {
                MessageBox.Show("Can not load user. Chech database connection", " Database error ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.conn.Close();
            }


        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Connection db = new Connection();

            try
            {
                string username = txtNewUserName.Text.Trim();
                string password = txtNewPassword.Text;

                if (username == "" || password == "" || txtComfirmPassword.Text == "")
                {
                    MessageBox.Show("Please fill all fields", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (password.Length < 4)
                {
                    MessageBox.Show("Password must be at least 4 characters long", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;

                }
                if (password != txtComfirmPassword.Text)
                {
                    MessageBox.Show("Passwords do not match", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                db.conn.Open();
                db.cmd.CommandText = "SELECT COUNT(*) FROM USERT WHERE userNAME=@u";
                db.cmd.Parameters.Clear();
                db.cmd.Parameters.AddWithValue("@u", username);
                int exists = (int)db.cmd.ExecuteScalar();

                if (exists > 0)
                {
                    MessageBox.Show("Username already exists", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                db.cmd.CommandText = "SELECT COUNT(*) FROM USERT";
                db.cmd.Parameters.Clear();
                int count = (int)db.cmd.ExecuteScalar();
                string newId = "U" + (count + 1).ToString("000");

                db.cmd.CommandText =
                    "INSERT INTO USERT (userID, userNAME, passwordVAR, ROLE) VALUES (@id, @u, @p, 'Staff')";
                db.cmd.Parameters.Clear();
                db.cmd.Parameters.AddWithValue("@id", newId);
                db.cmd.Parameters.AddWithValue("@u", username);
                db.cmd.Parameters.AddWithValue("@p", PasswordHelper.Hash(password));
                db.cmd.ExecuteNonQuery();

                MessageBox.Show("Staff created successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (SqlException)
            {
                MessageBox.Show("Can not save account. Database error occurred", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.conn.Close();

            }
            LoadUsers();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            txtNewUserName.Clear();
            txtNewPassword.Clear();
            txtComfirmPassword.Clear();
        }

        private void MainMDI_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to delete", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string userID = dgvUsers.CurrentRow.Cells["userID"].Value.ToString();

            DialogResult answer = MessageBox.Show("Are you sure you want to delete this user?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            Connection db = new Connection();

            try
            {
                db.conn.Open();
                db.cmd.Parameters.Clear();
                db.cmd.CommandText = "DELETE FROM USERT WHERE userID = @id";
                db.cmd.Parameters.AddWithValue("@id", userID);

                db.cmd.ExecuteNonQuery();

                MessageBox.Show("User deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not delete. Please check the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.conn.Close();
            }
        }
    }
}
