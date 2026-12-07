using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WindowsFormsApp44;

namespace Hansaka_017_GUI_CW_2026
{
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboReport.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a report", "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboReport.Text == "Stock Report")
                {
                    StockReport rpt = new StockReport();
                    crystalReportViewer1.ReportSource = rpt;
                }
                else
                {
                    PurchaseReport rpt = new PurchaseReport();
                    crystalReportViewer1.ReportSource = rpt;
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                if (ex.InnerException != null)msg += "\n\nInner: " + ex.InnerException.Message;

                MessageBox.Show("Can not load the report: " + msg, "Report error",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
