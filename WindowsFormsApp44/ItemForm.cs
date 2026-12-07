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
    public partial class ItemForm : Form
    {
        public ItemForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            Theme.StyleGrid(dgvItems);
        }
        private void ItemForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
            LoadItems();
            CheckLowStock();
        }

        private void LoadSuppliers()
        {
            Connection db = new Connection();
            try
            {
                db.conn.Open();
                db.cmd.CommandText = "SELECT supplierID, sName FROM SUPPLIERST";
                db.sqlda.SelectCommand = db.cmd;
                DataTable dt = new DataTable();
                db.sqlda.Fill(dt);

                cboSupplier.DataSource = dt;
                cboSupplier.DisplayMember = "sName";
                cboSupplier.ValueMember = "supplierID";
                cboSupplier.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Can not load suppliers. Check database connection", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.conn.Close();
            }
        }
        private void LoadItems()
        {
            Connection db = new Connection();
            try
            {
                db.conn.Open();
                db.cmd.CommandText = "SELECT itemID, itemNAME, catogary, unitPRICE, quantity, supplierID FROM ITEMST";
                db.sqlda.SelectCommand = db.cmd;
                DataTable dt = new DataTable();
                db.sqlda.Fill(dt);
                dgvItems.DataSource = dt;

                foreach (DataGridViewRow row in dgvItems.Rows)
                {
                    int qty = Convert.ToInt32(row.Cells["quantity"].Value);
                    row.DefaultCellStyle.BackColor = qty < 5 ? Color.LightCoral : Color.White;
                }
            }

            catch (SqlException)
            {
                MessageBox.Show("Can not load items. Check database connection", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                db.conn.Close();
            }
        }

        private void CheckLowStock()
        {
            Connection db = new Connection();
            try
            {
                db.conn.Open();
                db.cmd.CommandText = "SELECT itemNAME, quantity FROM ITEMST WHERE quantity < 5";
                db.cmd.Parameters.Clear();

                StringBuilder sb = new StringBuilder();
                using (SqlDataReader dr = db.cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        sb.AppendLine(dr["itemNAME"] + " - only " + dr["quantity"] + " left");
                    }
                }
                if (sb.Length > 0)
                {
                    MessageBox.Show(sb.ToString(), "Low Stock Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while checking low stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.conn.Close();
            }
        }

        private bool IsValidInput()
        {
            if (txtItemName.Text.Trim() == "" || cboCategory.Text.Trim() == "" || txtPrice.Text.Trim() == "" || txtQuantity.Text.Trim() == "" || cboSupplier.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price <= 0)
            {
                MessageBox.Show("Price must be a number greater than 0", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), out int qty) || qty < 0)
            {
                MessageBox.Show("Quantity must be a whole number (0 or more)", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }



        private void button1_Click(object sender, EventArgs e)
        {
            if (!IsValidInput()) return;

            Connection db = new Connection();
            try
            {
                db.conn.Open();

                // අලුත් ID එක (I001, I002, ...)
                db.cmd.CommandText =
                    "SELECT ISNULL(MAX(CAST(SUBSTRING(itemID,2,10) AS INT)),0) FROM ITEMST";
                db.cmd.Parameters.Clear();
                int last = (int)db.cmd.ExecuteScalar();
                string newId = "I" + (last + 1).ToString("000");

                db.cmd.CommandText =
                    "INSERT INTO ITEMST (itemID, itemNAME, catogary, unitPRICE, quantity, supplierID) " +
                    "VALUES (@id, @name, @cat, @price, @qty, @sup)";
                db.cmd.Parameters.Clear();
                db.cmd.Parameters.AddWithValue("@id", newId);
                db.cmd.Parameters.AddWithValue("@name", txtItemName.Text.Trim());
                db.cmd.Parameters.AddWithValue("@cat", cboCategory.Text.Trim());
                db.cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text.Trim()));
                db.cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text.Trim()));
                db.cmd.Parameters.AddWithValue("@sup", cboSupplier.SelectedValue.ToString());
                db.cmd.ExecuteNonQuery();

                MessageBox.Show("Item added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnClear_Click(null, null);
            }
            catch (SqlException)
            {
                MessageBox.Show("Can not add item. Check database connection", "Database error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.conn.Close();
            }
            LoadItems();
            CheckLowStock();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtItemID.Text == "")
            {
                MessageBox.Show("Please select an item to update", "Selection error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!IsValidInput()) return;

            Connection db = new Connection();
            try
            {
                db.conn.Open();
                db.cmd.CommandText =
                    "UPDATE ITEMST SET itemNAME=@name, catogary=@cat, unitPRICE=@price, " +
                    "quantity=@qty, supplierID=@sup WHERE itemID=@id";
                db.cmd.Parameters.Clear();
                db.cmd.Parameters.AddWithValue("@id", txtItemID.Text);
                db.cmd.Parameters.AddWithValue("@name", txtItemName.Text.Trim());
                db.cmd.Parameters.AddWithValue("@cat", cboCategory.Text.Trim());
                db.cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text.Trim()));
                db.cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text.Trim()));
                db.cmd.Parameters.AddWithValue("@sup", cboSupplier.SelectedValue.ToString());
                db.cmd.ExecuteNonQuery();

                MessageBox.Show("Item updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (SqlException)
            {
                MessageBox.Show("Can not update item. Check database connection", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.conn.Close();
            }
            LoadItems();
            CheckLowStock();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtItemID.Text == "")
            {
                MessageBox.Show("Please select an item to delete", "Selection error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this item?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            Connection db = new Connection();
            try
            {
                db.conn.Open();
                db.cmd.CommandText = "DELETE FROM ITEMST WHERE itemID=@id";
                db.cmd.Parameters.Clear();
                db.cmd.Parameters.AddWithValue("@id", txtItemID.Text);
                db.cmd.ExecuteNonQuery();

                MessageBox.Show("Item deleted successfully", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) //// Foreign Key error
                {
                    MessageBox.Show("Cannot delete item. It has purchase records.", "Delete error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Can not delete item. Check database connection", "Database error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                db.conn.Close();
            }
            LoadItems();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            txtItemID.Clear();
            txtItemName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            txtQuantity.Clear();
            cboSupplier.SelectedIndex = -1;
            txtItemName.Focus();
        }

        private void dgvItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvItems.Rows[e.RowIndex];
            txtItemID.Text = row.Cells["itemID"].Value.ToString();
            txtItemName.Text = row.Cells["itemNAME"].Value.ToString();
            cboCategory.Text = row.Cells["catogary"].Value.ToString();
            txtPrice.Text = row.Cells["unitPRICE"].Value.ToString();
            txtQuantity.Text = row.Cells["quantity"].Value.ToString();
            cboSupplier.SelectedValue = row.Cells["supplierID"].Value.ToString();
        }
    }
}



