namespace LibraryManagement
{
    partial class FormDangNhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDangNhap));
            label1 = new Label();
            txtusername = new TextBox();
            txtpassword = new TextBox();
            checkMK = new CheckBox();
            btnSignIn = new Button();
            btnSignUp = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            panel1 = new Panel();
            label5 = new Label();
            lblSlogan = new Label();
            lblBrand = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.IndianRed;
            label1.Location = new Point(407, 21);
            label1.Name = "label1";
            label1.Size = new Size(175, 36);
            label1.TabIndex = 0;
            label1.Text = "Đăng Nhập";
            // 
            // txtusername
            // 
            txtusername.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtusername.ForeColor = SystemColors.Desktop;
            txtusername.Location = new Point(417, 105);
            txtusername.Margin = new Padding(3, 4, 3, 4);
            txtusername.Name = "txtusername";
            txtusername.PlaceholderText = "Nhập tên đăng nhập";
            txtusername.Size = new Size(273, 22);
            txtusername.TabIndex = 1;
            // 
            // txtpassword
            // 
            txtpassword.ForeColor = SystemColors.Desktop;
            txtpassword.ImeMode = ImeMode.NoControl;
            txtpassword.Location = new Point(417, 180);
            txtpassword.Margin = new Padding(3, 4, 3, 4);
            txtpassword.Name = "txtpassword";
            txtpassword.PlaceholderText = ".......";
            txtpassword.Size = new Size(273, 27);
            txtpassword.TabIndex = 2;
            txtpassword.UseSystemPasswordChar = true;
            // 
            // checkMK
            // 
            checkMK.AutoSize = true;
            checkMK.Location = new Point(417, 215);
            checkMK.Margin = new Padding(3, 4, 3, 4);
            checkMK.Name = "checkMK";
            checkMK.Size = new Size(145, 24);
            checkMK.TabIndex = 3;
            checkMK.Text = "hiển thị mật khẩu";
            checkMK.UseVisualStyleBackColor = true;
            checkMK.CheckedChanged += checkMK_CheckedChanged;
            // 
            // btnSignIn
            // 
            btnSignIn.BackColor = Color.LightCoral;
            btnSignIn.ForeColor = SystemColors.ButtonHighlight;
            btnSignIn.Location = new Point(417, 280);
            btnSignIn.Margin = new Padding(3, 4, 3, 4);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(273, 35);
            btnSignIn.TabIndex = 4;
            btnSignIn.Text = "Đăng nhập";
            btnSignIn.UseVisualStyleBackColor = false;
            btnSignIn.Click += btnSignIn_Click;
            // 
            // btnSignUp
            // 
            btnSignUp.BackColor = Color.LightCoral;
            btnSignUp.ForeColor = SystemColors.ButtonHighlight;
            btnSignUp.Location = new Point(417, 345);
            btnSignUp.Margin = new Padding(3, 4, 3, 4);
            btnSignUp.Name = "btnSignUp";
            btnSignUp.Size = new Size(273, 38);
            btnSignUp.TabIndex = 5;
            btnSignUp.Text = "Đăng ký";
            btnSignUp.UseVisualStyleBackColor = false;
            btnSignUp.Click += btnSignUp_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(112, 105);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 7.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(417, 76);
            label3.Name = "label3";
            label3.Size = new Size(101, 16);
            label3.TabIndex = 9;
            label3.Text = "Tên Đăng Nhập:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 7.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(417, 151);
            label4.Name = "label4";
            label4.Size = new Size(66, 16);
            label4.TabIndex = 10;
            label4.Text = "Mật Khẩu:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(228, 96, 90);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(lblSlogan);
            panel1.Controls.Add(lblBrand);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(375, 433);
            panel1.TabIndex = 11;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 11F);
            label5.ForeColor = Color.FromArgb(255, 227, 224);
            label5.Location = new Point(22, 396);
            label5.Name = "label5";
            label5.Size = new Size(320, 28);
            label5.TabIndex = 2;
            label5.Text = "Kết nối tri thức-Mở lối tương lai";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSlogan
            // 
            lblSlogan.Font = new Font("Segoe UI", 11F);
            lblSlogan.ForeColor = Color.FromArgb(255, 227, 224);
            lblSlogan.Location = new Point(22, 265);
            lblSlogan.Name = "lblSlogan";
            lblSlogan.Size = new Size(320, 28);
            lblSlogan.TabIndex = 1;
            lblSlogan.Text = "Chào mừng bạn trở lại";
            lblSlogan.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBrand
            // 
            lblBrand.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(41, 125);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(287, 116);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "HỆ THỐNG QUẢN LÝ THƯ VIỆN";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(724, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(400, 380);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // FormDangNhap
            // 
            AcceptButton = btnSignIn;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 241);
            ClientSize = new Size(1170, 433);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnSignUp);
            Controls.Add(btnSignIn);
            Controls.Add(checkMK);
            Controls.Add(txtpassword);
            Controls.Add(txtusername);
            Controls.Add(label1);
            Cursor = Cursors.Hand;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bảng Đăng Nhập";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtusername;
        private System.Windows.Forms.TextBox txtpassword;
        private System.Windows.Forms.CheckBox checkMK;
        private System.Windows.Forms.Button btnSignIn;
        private System.Windows.Forms.Button btnSignUp;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private Panel panel1;
        private Label lblBrand;
        private Label lblSlogan;
        private Label label5;
        private PictureBox pictureBox1;
    }
}

