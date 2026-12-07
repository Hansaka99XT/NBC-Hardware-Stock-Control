using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Hansaka_017_GUI_CW_2026
{
    public partial class SupplierForm : Form
    {
        public SupplierForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            Theme.StyleGrid(dgvSuppliers);
            Theme.StyleGrid(dgvSupplyItems);
        }

        private void SupplierForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
        }
        private void LoadSuppliers()
        {
            Connection db = new Connection();
            try
            {
                db.conn.Open();
                db.cmd.CommandText = "SELECT supplierID, sName, address, contactNO FROM SUPPLIERST";
                db.sqlda.SelectCommand = db.cmd;
                DataTable dt = new DataTable();
                db.sqlda.Fill(dt);
                dgvSuppliers.DataSource = dt;
            }
            catch (SqlException)
            {
                MessageBox.Show("Can not load suppliers. Check database connection", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.conn.Close();
            }
        }
            private bool IsValideInput()
            {
                if (txtSName.Text.Trim() == "" || txtAddress.Text.Trim() == "" || txtContact.Text.Trim() == "")
                {
                    MessageBox.Show("Please fill all fields", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;

                }
                string phone = txtContact.Text.Trim();
                if (phone.Length != 10 || !phone.All(char.IsDigit))
                {
                    MessageBox.Show("Please enter a valid 10-digit phone number (Ex: 0712345678)", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                return true;
            }
        

        private void btnAdd_Click(object sender, EventArgs e)
        {
           
            if (!IsValideInput()) return;

            Connection db = new Connection();
            try
            {
                db.conn.Open();

                db.cmd.CommandText =
                    "SELECT ISNULL(MAX(CAST(SUBSTRING(supplierID,2,10) AS INT)),0) FROM SUPPLIERST";
                db.cmd.Parameters.Clear();
                int last = (int)db.cmd.ExecuteScalar();
                string newId = "S" + (last + 1).ToString("000");

                db.cmd.CommandText = "INSERT INTO SUPPLIERST (supplierID, sName, address, contactNO) VALUES (@id, @name, @address, @contact)";
                db.cmd.Parameters.AddWithValue("@id", newId);
                db.cmd.Parameters.AddWithValue("@name", txtSName.Text.Trim());
                db.cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                db.cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim());
                db.cmd.ExecuteNonQuery();

                MessageBox.Show("Supplier added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (SqlException)
            {
                MessageBox.Show("Can not add supplier. Check database connection", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.conn.Close();
            }
            LoadSuppliers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtSupplierID.Text == "")
            {
                MessageBox.Show("Please select a supplier to update", "Selection error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!IsValideInput()) return;

            Connection db = new Connection();
            try
            {
                db.conn.Open();
                db.cmd.CommandText = "UPDATE SUPPLIERST SET sName=@name, address=@address, contactNO=@contact WHERE supplierID=@id";
                db.cmd.Parameters.Clear();
                db.cmd.Parameters.AddWithValue("@id", txtSupplierID.Text);
                db.cmd.Parameters.AddWithValue("@name", txtSName.Text.Trim());
                db.cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                db.cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim());
                db.cmd.ExecuteNonQuery();

                MessageBox.Show("Supplier updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();

            }
            catch (SqlException)
            {
                MessageBox.Show("Can not update supplier. Check database connection", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.conn.Close();

            }
            LoadSuppliers();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtSupplierID.Text == "")
            {
                MessageBox.Show("Please select a supplier to delete", "Selection error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this supplier?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            Connection db = new Connection();

            try
            {
                db.conn.Open();
                db.cmd.CommandText = "DELETE FROM SUPPLIERST WHERE supplierID=@id";
                db.cmd.Parameters.Clear();
                db.cmd.Parameters.AddWithValue("@id", txtSupplierID.Text);
                db.cmd.ExecuteNonQuery();

                MessageBox.Show("Supplier deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("Cannot delete supplier. There are supply items associated with this supplier.", "Delete error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Can not delete supplier. Check database connection", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                db.conn.Close();
            }
            LoadSuppliers();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            txtSupplierID.Clear();
            txtSName.Clear();
            txtAddress.Clear();
            txtContact.Clear();
            dgvSupplyItems.DataSource = null;
            txtSName.Focus();
        }
        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvSuppliers.Rows[e.RowIndex];
            txtSupplierID.Text = row.Cells["supplierID"].Value.ToString();
            txtSName.Text = row.Cells["sName"].Value.ToString();
            txtAddress.Text = row.Cells["address"].Value.ToString();
            txtContact.Text = row.Cells["contactNO"].Value.ToString();

            LoadSupplyItems(txtSupplierID.Text);
        }

        private void LoadSupplyItems(string supplierId)
        {
            Connection db = new Connection();
            try
            {
                db.conn.Open();
                db.cmd.CommandText = "SELECT itemID, itemNAME, quantity FROM ITEMST WHERE supplierID=@supplierId";
                db.cmd.Parameters.Clear();
                db.cmd.Parameters.AddWithValue("@supplierId", supplierId);
                db.sqlda.SelectCommand = db.cmd;

                DataTable dt = new DataTable();
                db.sqlda.Fill(dt);
                dgvSupplyItems.DataSource = dt;
            }
            catch (SqlException)
            {
                MessageBox.Show("Can not load supply items. Check database connection", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.conn.Close();
            }
        }
    }
}
