using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GymMembership
{
    public partial class AvailableTrainers_Member : Form
    {
        public AvailableTrainers_Member()
        {
            InitializeComponent();

            // 5 Trainers
            dataGridView1.Rows.Add("Nash Brooks", "Bodybuilding", "Morning", "Available");
            dataGridView1.Rows.Add("Liam Gabriel", "Body Composition", "Evening", "Available");
            dataGridView1.Rows.Add("Sofia Mendoza", "Yoga", "Afternoon", "Available");
            dataGridView1.Rows.Add("Anderson Smith", "Cardio", "Morning", "Unavailable");
            dataGridView1.Rows.Add("Fiona Lane Cruz", "Fitness Coach", "Afternoon", "Available");


            // Main Row Background Color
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

            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);


            // Row Height
            dataGridView1.RowTemplate.Height = 45;
            // Header Height
            dataGridView1.ColumnHeadersHeight = 40;

            // Status Colors
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string status = Convert.ToString(row.Cells[3].Value) ?? "";

                if (status == "Available")
                {
                    row.Cells[3].Style.BackColor = Color.Green;
                    row.Cells[3].Style.ForeColor = Color.White;
                }
                else if (status == "Unavailable")
                {
                    row.Cells[3].Style.BackColor = Color.Red;
                    row.Cells[3].Style.ForeColor = Color.White;

                    // Row Header Color
                    dataGridView1.EnableHeadersVisualStyles = false;

                    dataGridView1.RowHeadersDefaultCellStyle.BackColor =
                          Color.FromArgb(52, 45, 120);

                    dataGridView1.RowHeadersDefaultCellStyle.ForeColor = Color.White;

                    dataGridView1.RowHeadersDefaultCellStyle.SelectionBackColor =
                          Color.FromArgb(90, 70, 180);
                    dataGridView1.RowHeadersDefaultCellStyle.SelectionForeColor =
                           Color.White;
                    // Row Height
                    dataGridView1.RowTemplate.Height = 60;

                    // Header Height
                    dataGridView1.ColumnHeadersHeight = 45;

                    // Row Width
                    dataGridView1.RowHeadersWidth = 60;

                    // Center Text
                    dataGridView1.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;

                    dataGridView1.BackgroundColor =
                     Color.FromArgb(30, 27, 55);

                    dataGridView1.GridColor = Color.FromArgb(90, 70, 180);
                }
            }
        }

        private void panel13_Paint(object sender, PaintEventArgs e)
        {

        }
    }

}

