using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GymMembership
{
    public partial class RenewalRequests_Admin : Form
    {
        public RenewalRequests_Admin()
        {
            InitializeComponent();

            // DataGridView Main Background
            dataGridView1.BackgroundColor = Color.FromArgb(30, 30, 30);
            dataGridView1.GridColor = Color.FromArgb(90, 80, 150);

            // Row Background Color
            dataGridView1.DefaultCellStyle.BackColor =
                Color.FromArgb(53, 45, 120);

            dataGridView1.DefaultCellStyle.ForeColor = Color.White;

            // Alternating Row Color
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(43, 36, 100);

            dataGridView1.AlternatingRowsDefaultCellStyle.ForeColor =
                Color.White;

            // Selected Row Color
            dataGridView1.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(90, 70, 180);

            dataGridView1.DefaultCellStyle.SelectionForeColor =
                Color.White;

            // Column Header Color
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(52, 45, 120);

            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            // Row Header Color (Left Side)
            dataGridView1.RowHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(52, 45, 120);

            dataGridView1.RowHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dataGridView1.RowHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(52, 45, 120);

            dataGridView1.RowHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;


            // Sample Renewal Requests
            dataGridView1.Rows.Add(
                "REN-001", "Matt Rex Garcia",
                "Annual", "Monthly", "Pending");

            dataGridView1.Rows.Add(
                "REN-002", "Allysa Cortez",
                "Monthly", "Quarterly", "Approved");

            dataGridView1.Rows.Add(
                "REN-003", "David Leo Medina",
                "Monthly", "Annual", "Pending");

            dataGridView1.Rows.Add(
                "REN-004", "Carlo John Santos",
                "Annual", "Quarterly", "Rejected");


            // Status Colors
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string status = Convert.ToString(row.Cells[4].Value) ?? "";

                if (status == "Pending")
                {
                    row.Cells[4].Style.BackColor = Color.Orange;
                    row.Cells[4].Style.ForeColor = Color.Black;
                }
                else if (status == "Approved")
                {
                    row.Cells[4].Style.BackColor = Color.Green;
                    row.Cells[4].Style.ForeColor = Color.White;
                }
                else if (status == "Rejected")
                {
                    row.Cells[4].Style.BackColor = Color.Red;
                    row.Cells[4].Style.ForeColor = Color.White;
                }
            }
        }

    }
}

