using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GymMembership
{
    public partial class Trainers_Admin : Form
    {
        public Trainers_Admin()
        {
            InitializeComponent();

            // 8 Sample Trainers

            dataGridView1.Rows.Add("TRA-501", "Nash Brooks", "Bodybuilding", "Evening", "09171234890", "Active");
            dataGridView1.Rows.Add("TRA-502", "Liam Gabriel", "Body Composition", "Morning", "09239900765", "Active");
            dataGridView1.Rows.Add("TRA-503", "Sofia Mendoza", "Mobility", "Evening", "09664445377", "Active");
            dataGridView1.Rows.Add("TRA-504", "Anderson Smith", "Cardio", "Morning", "09112348799", "Active");
            dataGridView1.Rows.Add("TRA-505", "Martinez Gonzales", "Weight Training", "Afternoon", "09981105442", "Inactive");
            dataGridView1.Rows.Add("TRA-506", "Hunter Miller", "Fitness Coach", "Afternoon", "09675400457", "Inactive");
            dataGridView1.Rows.Add("TRA-507", "Williams James", "Cardio", "Morning", "09778856433", "Active");
            dataGridView1.Rows.Add("TRA-508", "Fiona Lane Cruz", "Yoga", "Morning", "09117896545", "Active");
            dataGridView1.Rows.Add("TRA-509", "Ken Jackson", "Bodybuilding", "Afternoon", "09220008176", "Inactive");
            dataGridView1.Rows.Add("TRA-500", "Sarah Santos", "Yoga", "Evening", "09876655544", "Active");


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
                else if (status == "Inactive")
                {
                    row.Cells[5].Style.BackColor = Color.Red;
                    row.Cells[5].Style.ForeColor = Color.White;
                }
            }

            // Table Background

            dataGridView1.DefaultCellStyle.BackColor =
                Color.FromArgb(53, 45, 120);

            dataGridView1.DefaultCellStyle.ForeColor = Color.White;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(43, 36, 100);

            dataGridView1.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;

            // Selected Row

            dataGridView1.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(90, 70, 180);

            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

            // Row Header

            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.RowHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(52, 45, 120);

            dataGridView1.RowHeadersDefaultCellStyle.ForeColor = Color.White;

        }
    }
}
