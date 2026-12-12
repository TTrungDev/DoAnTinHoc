using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class FormDangKy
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
            btnCancel = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            checkBox1 = new CheckBox();
            label6 = new Label();
            label2 = new Label();
            btnRegister = new Button();
            txtConfirmPassword = new TextBox();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            txtUserName = new TextBox();
            label1 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtPhoneNumber = new TextBox();
            txtFullName = new TextBox();
            groupBox1 = new GroupBox();
            rbtnFemale = new RadioButton();
            rbtnMale = new RadioButton();
            dtpBirthDate = new DateTimePicker();
            txtAddress = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.LightCoral;
            btnCancel.Location = new Point(241, 400);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(158, 40);
            btnCancel.TabIndex = 30;
            btnCancel.Text = "Hủy bỏ";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(77, 295);
            label5.Name = "label5";
            label5.Size = new Size(158, 20);
            label5.TabIndex = 29;
            label5.Text = "Xác nhận mật khẩu:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(77, 227);
            label4.Name = "label4";
            label4.Size = new Size(83, 20);
            label4.TabIndex = 28;
            label4.Text = "Mật khẩu:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(77, 159);
            label3.Name = "label3";
            label3.Size = new Size(56, 20);
            label3.TabIndex = 27;
            label3.Text = "Email:";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.ForeColor = Color.Black;
            checkBox1.Location = new Point(77, 366);
            checkBox1.Margin = new Padding(3, 4, 3, 4);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(267, 24);
            checkBox1.TabIndex = 26;
            checkBox1.Text = "tôi đồng ý với tất cả các điều khoản";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(67, 434);
            label6.Name = "label6";
            label6.Size = new Size(0, 20);
            label6.TabIndex = 25;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(77, 95);
            label2.Name = "label2";
            label2.Size = new Size(123, 20);
            label2.TabIndex = 24;
            label2.Text = "Tên đăng nhập:";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.LightCoral;
            btnRegister.ForeColor = SystemColors.ButtonHighlight;
            btnRegister.Location = new Point(77, 398);
            btnRegister.Margin = new Padding(3, 4, 3, 4);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(158, 42);
            btnRegister.TabIndex = 23;
            btnRegister.Text = "Đăng ký";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(77, 319);
            txtConfirmPassword.Margin = new Padding(3, 4, 3, 4);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(325, 27);
            txtConfirmPassword.TabIndex = 22;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(77, 251);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(325, 27);
            txtPassword.TabIndex = 21;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(77, 183);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(325, 27);
            txtEmail.TabIndex = 20;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(77, 119);
            txtUserName.Margin = new Padding(3, 4, 3, 4);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(325, 27);
            txtUserName.TabIndex = 19;
            // 
            // label1
            // 
            label1.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.IndianRed;
            label1.Location = new Point(114, 35);
            label1.Name = "label1";
            label1.Size = new Size(246, 44);
            label1.TabIndex = 18;
            label1.Text = "Tạo Tài Khoản";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(480, 295);
            label7.Name = "label7";
            label7.Size = new Size(61, 20);
            label7.TabIndex = 38;
            label7.Text = "Địa chỉ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Arial", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.Location = new Point(480, 227);
            label8.Name = "label8";
            label8.Size = new Size(88, 20);
            label8.TabIndex = 37;
            label8.Text = "Ngày sinh:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Arial", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label9.Location = new Point(480, 159);
            label9.Name = "label9";
            label9.Size = new Size(111, 20);
            label9.TabIndex = 36;
            label9.Text = "Số điện thoại:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Arial", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label10.Location = new Point(480, 95);
            label10.Name = "label10";
            label10.Size = new Size(97, 20);
            label10.TabIndex = 35;
            label10.Text = "Tên đầy đủ:";
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(480, 183);
            txtPhoneNumber.Margin = new Padding(3, 4, 3, 4);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(325, 27);
            txtPhoneNumber.TabIndex = 32;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(480, 119);
            txtFullName.Margin = new Padding(3, 4, 3, 4);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(325, 27);
            txtFullName.TabIndex = 31;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbtnFemale);
            groupBox1.Controls.Add(rbtnMale);
            groupBox1.Location = new Point(488, 384);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(291, 85);
            groupBox1.TabIndex = 39;
            groupBox1.TabStop = false;
            groupBox1.Text = "Giới tính";
            // 
            // rbtnFemale
            // 
            rbtnFemale.AutoSize = true;
            rbtnFemale.Location = new Point(155, 32);
            rbtnFemale.Name = "rbtnFemale";
            rbtnFemale.Size = new Size(50, 24);
            rbtnFemale.TabIndex = 1;
            rbtnFemale.TabStop = true;
            rbtnFemale.Text = "Nữ";
            rbtnFemale.UseVisualStyleBackColor = true;
            // 
            // rbtnMale
            // 
            rbtnMale.AutoSize = true;
            rbtnMale.Location = new Point(22, 32);
            rbtnMale.Name = "rbtnMale";
            rbtnMale.Size = new Size(62, 24);
            rbtnMale.TabIndex = 0;
            rbtnMale.TabStop = true;
            rbtnMale.Text = "Nam";
            rbtnMale.UseVisualStyleBackColor = true;
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Location = new Point(480, 251);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(325, 27);
            dtpBirthDate.TabIndex = 40;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(480, 319);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(325, 27);
            txtAddress.TabIndex = 41;
            // 
            // FormDangKy
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            ClientSize = new Size(886, 562);
            Controls.Add(txtAddress);
            Controls.Add(dtpBirthDate);
            Controls.Add(groupBox1);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtFullName);
            Controls.Add(btnCancel);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(checkBox1);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(btnRegister);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Controls.Add(txtUserName);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormDangKy";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormDangKy";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label label1;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox textBox1;
        private TextBox txtPhoneNumber;
        private TextBox txtFullName;
        private GroupBox groupBox1;
        private RadioButton rbtnMale;
        private RadioButton rbtnFemale;
        private DateTimePicker dtpBirthDate;
        private TextBox txtAddress;
    }
}