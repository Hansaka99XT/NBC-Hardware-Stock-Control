using Microsoft.Data.SqlClient;
using System.Data.Common;
using System.Diagnostics.Eventing.Reader;

namespace Hansaka_017_GUI_CW_2026
{
    public partial class loginForm : Form
    {
        public loginForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void ResetForm()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            
            Connection db = new Connection();
            try
            {
                if(string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Type username and password", "Login error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                db.conn.Open();
                db.cmd.CommandText = "SELECT userID, ROLE FROM USERT WHERE userNAME=@u AND passwordVAR=@p";
                db.cmd.Parameters.Clear();
                db.cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                db.cmd.Parameters.AddWithValue("@p", PasswordHelper.Hash(txtPassword.Text));

                using (SqlDataReader dr = db.cmd.ExecuteReader()) 
                  { 
                    if (dr.Read())
                    {
                        Session.UserID = dr["userID"].ToString();
                        Session.Role = dr["ROLE"].ToString();
                        MainMDI main = new MainMDI();
                        main.Show();
                        this.Hide();

                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password", "Login error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

            }
            catch(SqlException)
            {
                MessageBox.Show("Database error occurred", "Login error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch(Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Login error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.conn.Close();
            }
        }
    }
}
