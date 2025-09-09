namespace QuanLyEMP
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtTK = new TextBox();
            txtMK = new TextBox();
            butTK = new Button();
            butMK = new Button();
            avatar = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)avatar).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(428, 46);
            label1.Name = "label1";
            label1.Size = new Size(349, 38);
            label1.TabIndex = 0;
            label1.Text = "ĐĂNG NHẬP TÀI KHOẢN";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Highlight;
            label2.Location = new Point(374, 147);
            label2.Name = "label2";
            label2.Size = new Size(99, 23);
            label2.TabIndex = 1;
            label2.Text = "TÀI KHOẢN";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.Highlight;
            label3.Location = new Point(374, 242);
            label3.Name = "label3";
            label3.Size = new Size(97, 23);
            label3.TabIndex = 2;
            label3.Text = "MẬT KHẨU";
            // 
            // txtTK
            // 
            txtTK.Location = new Point(492, 140);
            txtTK.Name = "txtTK";
            txtTK.Size = new Size(285, 27);
            txtTK.TabIndex = 3;
            // 
            // txtMK
            // 
            txtMK.Location = new Point(486, 239);
            txtMK.Name = "txtMK";
            txtMK.Size = new Size(291, 27);
            txtMK.TabIndex = 4;
            txtMK.UseSystemPasswordChar = true;
            // 
            // butTK
            // 
            butTK.ForeColor = SystemColors.Highlight;
            butTK.Location = new Point(504, 321);
            butTK.Name = "butTK";
            butTK.Size = new Size(103, 29);
            butTK.TabIndex = 5;
            butTK.Text = "ĐĂNG NHẬP";
            butTK.UseVisualStyleBackColor = true;
            butTK.Click += butTK_Click;
            // 
            // butMK
            // 
            butMK.ForeColor = SystemColors.Highlight;
            butMK.Location = new Point(666, 321);
            butMK.Name = "butMK";
            butMK.Size = new Size(94, 29);
            butMK.TabIndex = 6;
            butMK.Text = "THOÁT";
            butMK.UseVisualStyleBackColor = true;
            butMK.Click += butMK_Click;
            // 
            // avatar
            // 
            avatar.Location = new Point(62, 100);
            avatar.Name = "avatar";
            avatar.Size = new Size(190, 206);
            avatar.SizeMode = PictureBoxSizeMode.StretchImage;
            avatar.TabIndex = 7;
            avatar.TabStop = false;
            avatar.Click += pictureBox1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(avatar);
            Controls.Add(butMK);
            Controls.Add(butTK);
            Controls.Add(txtMK);
            Controls.Add(txtTK);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "ĐĂNG NHẬP";
            ((System.ComponentModel.ISupportInitialize)avatar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtTK;
        private TextBox txtMK;
        private Button butTK;
        private Button butMK;
        private PictureBox avatar;
    }
}
