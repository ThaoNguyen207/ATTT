namespace QuanLyEMP
{
    partial class DANGKI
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
            butDK = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtDK = new TextBox();
            txtMKDK = new TextBox();
            avatar = new PictureBox();
            butthoat = new Button();
            ((System.ComponentModel.ISupportInitialize)avatar).BeginInit();
            SuspendLayout();
            // 
            // butDK
            // 
            butDK.ForeColor = SystemColors.Highlight;
            butDK.Location = new Point(496, 295);
            butDK.Name = "butDK";
            butDK.Size = new Size(94, 29);
            butDK.TabIndex = 0;
            butDK.Text = "ĐĂNG KÝ";
            butDK.UseVisualStyleBackColor = true;
            butDK.Click += butDK_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(484, 46);
            label1.Name = "label1";
            label1.Size = new Size(304, 38);
            label1.TabIndex = 1;
            label1.Text = "ĐĂNG KÝ TÀI KHOẢN";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Highlight;
            label2.Location = new Point(374, 144);
            label2.Name = "label2";
            label2.Size = new Size(99, 23);
            label2.TabIndex = 2;
            label2.Text = "TÀI KHOẢN";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.Highlight;
            label3.Location = new Point(374, 221);
            label3.Name = "label3";
            label3.Size = new Size(102, 23);
            label3.TabIndex = 3;
            label3.Text = "MẬT KHẨU ";
            // 
            // txtDK
            // 
            txtDK.Location = new Point(482, 140);
            txtDK.Name = "txtDK";
            txtDK.Size = new Size(306, 27);
            txtDK.TabIndex = 4;
            // 
            // txtMKDK
            // 
            txtMKDK.Location = new Point(482, 217);
            txtMKDK.Name = "txtMKDK";
            txtMKDK.Size = new Size(306, 27);
            txtMKDK.TabIndex = 5;
            txtMKDK.UseSystemPasswordChar = true;
            // 
            // avatar
            // 
            avatar.Location = new Point(52, 98);
            avatar.Name = "avatar";
            avatar.Size = new Size(225, 238);
            avatar.SizeMode = PictureBoxSizeMode.StretchImage;
            avatar.TabIndex = 6;
            avatar.TabStop = false;
            // 
            // butthoat
            // 
            butthoat.ForeColor = SystemColors.Highlight;
            butthoat.Location = new Point(682, 295);
            butthoat.Name = "butthoat";
            butthoat.Size = new Size(94, 29);
            butthoat.TabIndex = 7;
            butthoat.Text = "THOÁT";
            butthoat.UseVisualStyleBackColor = true;
            butthoat.Click += butthoat_Click;
            // 
            // DANGKI
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(butthoat);
            Controls.Add(avatar);
            Controls.Add(txtMKDK);
            Controls.Add(txtDK);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(butDK);
            Name = "DANGKI";
            Text = "DANGKI";
            ((System.ComponentModel.ISupportInitialize)avatar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button butDK;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtDK;
        private TextBox txtMKDK;
        private PictureBox avatar;
        private Button butthoat;
    }
}