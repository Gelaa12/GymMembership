namespace GymMembership
{
    partial class AvailableTrainers_Member
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            panel1 = new Panel();
            panel14 = new Panel();
            dataGridView1 = new DataGridView();
            colMemberID = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            panel13 = new Panel();
            label3 = new Label();
            panel2 = new Panel();
            pictureBox12 = new PictureBox();
            pictureBox11 = new PictureBox();
            pictureBox7 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            button11 = new Button();
            panel4 = new Panel();
            button10 = new Button();
            button7 = new Button();
            button5 = new Button();
            button4 = new Button();
            button2 = new Button();
            button1 = new Button();
            panel3 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            panel14.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(28, 25, 54);
            panel1.Controls.Add(panel14);
            panel1.Controls.Add(panel13);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1370, 749);
            panel1.TabIndex = 11;
            // 
            // panel14
            // 
            panel14.BackColor = Color.Black;
            panel14.Controls.Add(dataGridView1);
            panel14.Location = new Point(359, 157);
            panel14.Name = "panel14";
            panel14.Size = new Size(895, 369);
            panel14.TabIndex = 9;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.BackgroundColor = Color.FromArgb(30, 30, 30);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(52, 45, 118);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.Info;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colMemberID, Column2, Column3, Column4 });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(32, 30);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 40;
            dataGridView1.Size = new Size(826, 316);
            dataGridView1.TabIndex = 15;
            // 
            // colMemberID
            // 
            colMemberID.HeaderText = "Trainer Name";
            colMemberID.Name = "colMemberID";
            colMemberID.Width = 280;
            // 
            // Column2
            // 
            Column2.HeaderText = "Specialization";
            Column2.Name = "Column2";
            Column2.Width = 200;
            // 
            // Column3
            // 
            Column3.HeaderText = "Schedule";
            Column3.Name = "Column3";
            Column3.Width = 150;
            // 
            // Column4
            // 
            Column4.HeaderText = "Status";
            Column4.Name = "Column4";
            Column4.Width = 150;
            // 
            // panel13
            // 
            panel13.BackColor = Color.MediumSlateBlue;
            panel13.Location = new Point(359, 70);
            panel13.Name = "panel13";
            panel13.Size = new Size(105, 10);
            panel13.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(346, 17);
            label3.Name = "label3";
            label3.Size = new Size(330, 50);
            label3.TabIndex = 1;
            label3.Text = "Available Trainers";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(pictureBox12);
            panel2.Controls.Add(pictureBox11);
            panel2.Controls.Add(pictureBox7);
            panel2.Controls.Add(pictureBox6);
            panel2.Controls.Add(pictureBox5);
            panel2.Controls.Add(pictureBox4);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(button11);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(button10);
            panel2.Controls.Add(button7);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(12, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(302, 695);
            panel2.TabIndex = 0;
            // 
            // pictureBox12
            // 
            pictureBox12.ErrorImage = null;
            pictureBox12.Image = Properties.Resources.logout;
            pictureBox12.Location = new Point(47, 591);
            pictureBox12.Name = "pictureBox12";
            pictureBox12.Size = new Size(44, 31);
            pictureBox12.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox12.TabIndex = 27;
            pictureBox12.TabStop = false;
            // 
            // pictureBox11
            // 
            pictureBox11.ErrorImage = null;
            pictureBox11.Image = Properties.Resources.gear1;
            pictureBox11.Location = new Point(47, 454);
            pictureBox11.Name = "pictureBox11";
            pictureBox11.Size = new Size(44, 19);
            pictureBox11.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox11.TabIndex = 26;
            pictureBox11.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.ErrorImage = null;
            pictureBox7.Image = Properties.Resources.credit_card;
            pictureBox7.Location = new Point(47, 212);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(44, 19);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 22;
            pictureBox7.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.ErrorImage = null;
            pictureBox6.Image = Properties.Resources.group__2_1;
            pictureBox6.Location = new Point(47, 327);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(44, 31);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 21;
            pictureBox6.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.ErrorImage = null;
            pictureBox5.Image = Properties.Resources.secure_payment;
            pictureBox5.Location = new Point(47, 270);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(44, 19);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 20;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.ErrorImage = null;
            pictureBox4.Image = Properties.Resources.chat_bubble;
            pictureBox4.Location = new Point(47, 399);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(44, 19);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 19;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.ErrorImage = null;
            pictureBox3.Image = Properties.Resources.home__1_;
            pictureBox3.Location = new Point(47, 156);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(44, 19);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 18;
            pictureBox3.TabStop = false;
            // 
            // button11
            // 
            button11.BackColor = Color.Transparent;
            button11.FlatAppearance.BorderSize = 0;
            button11.FlatStyle = FlatStyle.Flat;
            button11.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button11.ForeColor = Color.FromArgb(169, 154, 239);
            button11.Location = new Point(106, 591);
            button11.Name = "button11";
            button11.Size = new Size(78, 31);
            button11.TabIndex = 16;
            button11.Text = "Logout";
            button11.UseVisualStyleBackColor = false;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(52, 45, 118);
            panel4.Location = new Point(19, 545);
            panel4.Name = "panel4";
            panel4.Size = new Size(252, 10);
            panel4.TabIndex = 15;
            // 
            // button10
            // 
            button10.BackColor = Color.Transparent;
            button10.FlatAppearance.BorderSize = 0;
            button10.FlatStyle = FlatStyle.Flat;
            button10.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button10.ForeColor = Color.FromArgb(169, 154, 239);
            button10.Location = new Point(110, 435);
            button10.Name = "button10";
            button10.Size = new Size(74, 38);
            button10.TabIndex = 14;
            button10.Text = "Settings";
            button10.UseVisualStyleBackColor = false;
            // 
            // button7
            // 
            button7.BackColor = Color.Transparent;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button7.ForeColor = Color.FromArgb(169, 154, 239);
            button7.Location = new Point(106, 390);
            button7.Name = "button7";
            button7.Size = new Size(87, 28);
            button7.TabIndex = 11;
            button7.Text = "Inquiries";
            button7.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.Transparent;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.FromArgb(169, 154, 239);
            button5.Location = new Point(106, 261);
            button5.Name = "button5";
            button5.Size = new Size(135, 28);
            button5.TabIndex = 9;
            button5.Text = "Payment History";
            button5.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.Transparent;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.FromArgb(169, 154, 239);
            button4.Location = new Point(97, 330);
            button4.Name = "button4";
            button4.Size = new Size(150, 28);
            button4.TabIndex = 8;
            button4.Text = "Available Trainers";
            button4.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.FromArgb(169, 154, 239);
            button2.Location = new Point(97, 203);
            button2.Name = "button2";
            button2.Size = new Size(150, 28);
            button2.TabIndex = 6;
            button2.Text = "My Membership";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.FlatAppearance.BorderColor = Color.SlateGray;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(169, 154, 239);
            button1.Location = new Point(106, 147);
            button1.Name = "button1";
            button1.Size = new Size(103, 28);
            button1.TabIndex = 5;
            button1.Text = "Dashboard";
            button1.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(52, 45, 118);
            panel3.Location = new Point(30, 119);
            panel3.Name = "panel3";
            panel3.Size = new Size(241, 10);
            panel3.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(169, 154, 239);
            label1.Location = new Point(19, 59);
            label1.Name = "label1";
            label1.Size = new Size(266, 36);
            label1.TabIndex = 2;
            label1.Text = "Gym Membership";
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = null;
            pictureBox1.Image = Properties.Resources.weight;
            pictureBox1.Location = new Point(79, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(139, 51);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // AvailableTrainers_Member
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 749);
            Controls.Add(panel1);
            Name = "AvailableTrainers_Member";
            Text = "AvailableTrainers_Member";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel14.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel13;
        private Label label3;
        private Panel panel2;
        private PictureBox pictureBox12;
        private PictureBox pictureBox11;
        private PictureBox pictureBox7;
        private PictureBox pictureBox6;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private Button button11;
        private Panel panel4;
        private Button button10;
        private Button button7;
        private Button button5;
        private Button button4;
        private Button button2;
        private Button button1;
        private Panel panel3;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel panel14;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn colMemberID;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
    }
}