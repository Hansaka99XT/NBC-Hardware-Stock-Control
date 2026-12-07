using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Hansaka_017_GUI_CW_2026
{
    public partial class MainMDI : Form
    {
        public MainMDI()
        {
            InitializeComponent();
            Theme.Apply(this);

            foreach (Control control in this.Controls)
            {
                if (control is MdiClient mdiClient)
                {
                    mdiClient.BackColor = Color.FromArgb(245, 247, 250);
                    break;
                }
            }
        }

        private void MainMDI_Load(object sender, EventArgs e)
        {
            if (Session.Role != "Manager")
            {
                toolStripMenuItem1.Visible = false;
                reportsToolStripMenuItem.Visible = false;
            }
        }
        private bool isLoggingOut = false;
        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                isLoggingOut = true;
                Session.UserID = null;
                Session.Role = null;

                foreach (Form f in Application.OpenForms)
                {
                    loginForm login = f as loginForm;
                    if (login != null)
                    {
                        login.ResetForm();
                        login.Show();
                        break;
                    }
                }
                this.Close();
            }
        }
        

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm is UserForm)
                {
                    openForm.Activate();
                    return;
                }
            }

            UserForm f = new UserForm();
            f.MdiParent = this;
            f.Show();
        }

        private void suppliersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm is SupplierForm)
                {
                    openForm.Activate();
                    return;
                }
            }

            SupplierForm f = new SupplierForm();
            f.MdiParent = this;
            f.Show();
        }

        private void itemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm is ItemForm)
                {
                    openForm.Activate();
                    return;
                }
            }

            ItemForm f = new ItemForm();
            f.MdiParent = this;
            f.Show();
        }

        private void purchasesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm is PurchaseForm)
                {
                    openForm.Activate();
                    return;
                }
            }

            PurchaseForm f = new PurchaseForm();
            f.MdiParent = this;
            f.Show();
        }

        private void MainMDI_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!isLoggingOut)
                Application.Exit();
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm is ReportForm)
                {
                    openForm.Activate();
                    return;
                }
            }

            ReportForm f = new ReportForm();
            f.MdiParent = this;
            f.Show();
        }
    }
}
