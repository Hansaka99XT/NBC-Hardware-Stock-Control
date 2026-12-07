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
    public partial class PurchaseForm : Form
    {
        public PurchaseForm()
        {
            InitializeComponent();

            Theme.Apply(this);
            Theme.StyleGrid(dgvPurchases);
        }

        private void PurchaseForm_Load(object sender, EventArgs e)
        {
            LoadItems();
            LoadPurchases();
        }
        private void LoadItems()
        {
            Connection db = new Connection();
            try
            {
                db.conn.Open();
                db.cmd.CommandText = "SELECT itemID, itemNAME, unitPRICE, quantity FROM ITEMST";
                db.sqlda.SelectCommand = db.cmd;
                DataTable dt = new DataTable();
                db.sqlda.Fill(dt);

                cboItem.DataSource = dt;
                cboItem.DisplayMember = "itemNAME";
                cboItem.ValueMember = "itemID";
                cboItem.SelectedIndex = -1;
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
        private void LoadPurchases()
        {
            Connection db = new Connection();
            try
            {
                db.conn.Open();
                db.cmd.CommandText = "SELECT p.purchaseID, i.itemNAME, p.quantity, p.totalPRICE, p.purchaseDATE FROM PURCHASEST p JOIN ITEMST i ON p.itemID = i.itemID";
                db.sqlda.SelectCommand = db.cmd;
                DataTable dt = new DataTable();
                db.sqlda.Fill(dt);
                dgvPurchases.DataSource = dt;
            }
            catch (SqlException)
            {
                MessageBox.Show("Can not load purchases. Check database connection", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.conn.Close();
            }
        }

        private void cboItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboItem.SelectedIndex == -1)
            {
                txtPrice.Clear();
                txtStock.Clear();
                txtTotal.Clear();
                return;
            }

            DataRowView row = (DataRowView)cboItem.SelectedItem;
            txtPrice.Text = row["unitPRICE"].ToString();
            txtStock.Text = row["quantity"].ToString();
            CalculateTotal();
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }
        private void CalculateTotal()
        {
            if (decimal.TryParse(txtPrice.Text, out decimal price) &&
                int.TryParse(txtQuantity.Text, out int qty) && qty > 0)
            {
                txtTotal.Text = (price * qty).ToString("0.00");
            }
            else
            {
                txtTotal.Clear();
            }
        }

        private void btnPurchase_Click(object sender, EventArgs e)
        {
            if (cboItem.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an item", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtQuantity.Text.Trim(), out int qty) || qty <= 0)
            {
                MessageBox.Show("Quantity must be a whole number greater than 0", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string itemId = cboItem.SelectedValue.ToString();
            Connection db = new Connection();
            SqlTransaction tx = null;

            try
            {
                db.conn.Open();
                tx = db.conn.BeginTransaction();
                db.cmd.Transaction = tx;

                db.cmd.CommandText = "UPDATE ITEMST SET quantity = quantity - @qty WHERE itemID=@id AND quantity >= @qty";
                db.cmd.Parameters.Clear();
                db.cmd.Parameters.AddWithValue("@qty", qty);
                db.cmd.Parameters.AddWithValue("@id", itemId);
                int rows = db.cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    tx.Rollback();
                    MessageBox.Show("Not enough stock available. Available: " + txtStock.Text,
                       "Insufficient stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                db.cmd.CommandText = "SELECT ISNULL(MAX(CAST(SUBSTRING(purchaseID,2,10) AS INT)),0) FROM PURCHASEST";
                db.cmd.Parameters.Clear();
                int last = (int)db.cmd.ExecuteScalar();
                string newId = "P" + (last + 1).ToString("000");

                db.cmd.CommandText = "INSERT INTO PURCHASEST (purchaseID, itemID, quantity, totalPRICE, soldby) " +
                                     "SELECT @pid, @id, @qty, unitPRICE * @qty, @user FROM ITEMST WHERE itemID=@id";
                db.cmd.Parameters.Clear();
                db.cmd.Parameters.AddWithValue("@pid", newId);
                db.cmd.Parameters.AddWithValue("@id", itemId);
                db.cmd.Parameters.AddWithValue("@qty", qty);
                db.cmd.Parameters.AddWithValue("@user", Session.UserID);
                db.cmd.ExecuteNonQuery();

                tx.Commit();

                MessageBox.Show("Purchase saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();

            }
            catch (SqlException)
            {
                if (tx != null) tx.Rollback();
                MessageBox.Show("Can not save purchase. Check database connection", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            finally
            {
                db.conn.Close();
            }
            LoadItems();
            LoadPurchases();
            CheckLowStock();
        }
        private void CheckLowStock()
        {
            Connection db = new Connection();
            try
            {
                db.conn.Open();
                db.cmd.CommandText = "SELECT itemNAME, quantity FROM ITEMST WHERE quantity < 5";
                db.cmd.Parameters.Clear();

                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                using (SqlDataReader dr = db.cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        sb.AppendLine(dr["itemNAME"] + " - only " + dr["quantity"] + " left");
                    }
                }

                if (sb.Length > 0)
                {
                    MessageBox.Show("Low stock warning!\n\n" + sb.ToString(), "Low Stock",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Can not check stock levels.", "Database error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.conn.Close();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            cboItem.SelectedIndex = -1;
            txtPrice.Clear();
            txtStock.Clear();
            txtQuantity.Clear();
            txtTotal.Clear();
        }
//----------------------------------purchasDropDwn refresh------------------------------------------------------
        

        private void cboItem_DropDown(object sender, EventArgs e)
        {
            object selected = cboItem.SelectedValue;

            LoadItems();

            if (selected != null)
                cboItem.SelectedValue = selected;
        }
    }
}
