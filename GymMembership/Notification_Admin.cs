using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GymMembership
{
    public partial class Notification_Admin : Form
    {
        public Notification_Admin()
        {
            InitializeComponent();

            // 8 Sample Notifications
            dataGridView1.Rows.Add("NOT-001", "Membership Reminder", "All Members", "Dec 15, 2026", "Sent");
            dataGridView1.Rows.Add("NOT-002", "Holiday Schedule", "All Members", "Dec 10, 2026", "Sent");
            dataGridView1.Rows.Add("NOT-003", "Payment Reminder", "All Members", "Dec 05, 2026", "Sent");
            dataGridView1.Rows.Add("NOT-004", "Gym Event", "All Members", "Nov 28, 2026", "Sent");
            dataGridView1.Rows.Add("NOT-005", "Maintenance Notice", "All Members", "Nov 20, 2026", "Sent");
            dataGridView1.Rows.Add("NOT-006", "New Membership Promo", "All Members", "Oct 15, 2026", "Sent");
            dataGridView1.Rows.Add("NOT-007", "Trainer Schedule Update", "All Members", "Nov 10, 2026", "Sent");
            dataGridView1.Rows.Add("NOT-008", "Membership Renewal Notice", "Expiring Members", "Oct 05, 2026", "Sent");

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

            // Header Color
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(52, 45, 120);

            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            // Row Header Color (Left Side)
            dataGridView1.RowHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(52, 45, 120);

            dataGridView1.RowHeadersDefaultCellStyle.ForeColor =
                Color.White;

            // Sent Status Color
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string status = Convert.ToString(row.Cells[4].Value) ?? "";

                if (status == "Sent")
                {
                    row.Cells[4].Style.BackColor = Color.Green;
                    row.Cells[4].Style.ForeColor = Color.White;
            
                }
            }
        }

    }
}
