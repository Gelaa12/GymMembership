using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GymMembership
{
    public partial class Members_Admin : Form
    {
        public Members_Admin()
        {
            InitializeComponent();


            // Sample Members
            dataGridView1.Rows.Add("MEM-001", "Carlo John Santos", 29, "Annual", "Mar 18, 2026", "Mar 18, 2027", "Active");

            dataGridView1.Rows.Add("MEM-002", "Matt Rex Garcia", 37, "Annual", "Sep 14, 2026", "Nov 17, 2026", "Expired");

            dataGridView1.Rows.Add("MEM-003", "David Leo Medina", 35, "Monthly", "Dec 05, 2026", "Jan 05, 2027", "Active");

            dataGridView1.Rows.Add("MEM-004", "Mario Carl Ramos", 25, "Quarterly", "Oct 20, 2026", "Jan 20, 2027", "Active");

            dataGridView1.Rows.Add("MEM-005", "Danine Ashly Egera", 23, "Monthly", "Nov 23, 2026", "Dec 23, 2026", "Expired");

            dataGridView1.Rows.Add("MEM-006", "Allysa Cortez", 29, "Annual", "Mar 10, 2026", "Mar 10, 2027", "Active");

            dataGridView1.Rows.Add("MEM-007", "Jerome Renz", 26, "Monthly", "Sep 15, 2026", "Dec 15, 2026", "Expired");


            // Status Colors
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string status = Convert.ToString(row.Cells[6].Value) ?? "";

                if (status == "Active")
                {
                    row.Cells[6].Style.BackColor = Color.Green;
                    row.Cells[6].Style.ForeColor = Color.White;
                }
                else if (status == "Expired")
                {
                    row.Cells[6].Style.BackColor = Color.Red;
                    row.Cells[6].Style.ForeColor = Color.White;


                    // Row Background Color
                    dataGridView1.DefaultCellStyle.BackColor =
                        Color.FromArgb(53, 45, 120);

                    dataGridView1.DefaultCellStyle.ForeColor = Color.White;

                    // Alternate Row Color
                    dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                        Color.FromArgb(43, 36, 100);

                    dataGridView1.AlternatingRowsDefaultCellStyle.ForeColor =
                        Color.White;

                    // Selected Row Color
                    dataGridView1.DefaultCellStyle.SelectionBackColor =
                        Color.FromArgb(90, 70, 180);

                    dataGridView1.DefaultCellStyle.SelectionForeColor =
                        Color.White;


                    // Row Header Color
                    dataGridView1.EnableHeadersVisualStyles = false;

                    dataGridView1.RowHeadersDefaultCellStyle.BackColor =
                        Color.FromArgb(52, 45, 120);

                    dataGridView1.RowHeadersDefaultCellStyle.ForeColor = Color.White;

                    dataGridView1.RowHeadersDefaultCellStyle.SelectionBackColor =
                        Color.FromArgb(52, 45, 120);

                    dataGridView1.RowHeadersDefaultCellStyle.SelectionForeColor =
                        Color.White;


                }
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }
    }
}
