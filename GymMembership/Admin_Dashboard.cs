using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GymMembership
{
    public partial class Admin_Dashboard : Form
    {
        public Admin_Dashboard()
        {
            InitializeComponent();

            // 5 Members
            dataGridView1.Rows.Add("MEM-001", "David Leo Medina", "Monthly", "Dec 05, 2026", "Feb 01, 2027", "Active");
            dataGridView1.Rows.Add("MEM-002", "Mario Carl Ramos", "Quarterly", "Oct 20, 2026", "Jan 12, 2027", "Active");
            dataGridView1.Rows.Add("MEM-003", "Danine Ashly Egera", "Monthly", "Nov 23, 2026", "Dec 10, 2026", "Expired");
            dataGridView1.Rows.Add("MEM-004", "Carlo John Santos", "Annual", "Mar 18, 2026", "Jan 15, 2027", "Active");
            dataGridView1.Rows.Add("MEM-005", "Matt Rex Garcia", "Annual", "Sep 14, 2026", "Nov 17, 2026", "Expired");


            // Row Background Color
            dataGridView1.DefaultCellStyle.BackColor =
                Color.FromArgb(53, 45, 120);

            dataGridView1.DefaultCellStyle.ForeColor = Color.White;

            // Row Color
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(43, 36, 100);

            dataGridView1.AlternatingRowsDefaultCellStyle.ForeColor =
                Color.White;

            // Selected Row Color
            dataGridView1.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(90, 70, 180);

            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

            // Row Header Color
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.RowHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(52, 45, 120);

            dataGridView1.RowHeadersDefaultCellStyle.ForeColor = Color.White;

            dataGridView1.RowHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(52, 45, 120);

            dataGridView1.RowHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;


            // Status Colors
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string status = Convert.ToString(row.Cells[5].Value) ?? "";

                if (status == "Active")
                {
                    row.Cells[5].Style.BackColor = Color.Green;
                    row.Cells[5].Style.ForeColor = Color.White;
                }
                else if (status == "Expired")
                {
                    row.Cells[5].Style.BackColor = Color.Red;
                    row.Cells[5].Style.ForeColor = Color.White;
                }
            }
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
