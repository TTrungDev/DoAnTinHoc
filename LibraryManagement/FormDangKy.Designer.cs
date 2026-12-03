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
            txtRegPassword = new TextBox();
            textBox2 = new TextBox();
            txtRegUsername = new TextBox();
            label1 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            textBox1 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            groupBox1 = new GroupBox();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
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
            label2.Click += label2_Click;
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
            // txtRegPassword
            // 
            txtRegPassword.Location = new Point(77, 251);
            txtRegPassword.Margin = new Padding(3, 4, 3, 4);
            txtRegPassword.Name = "txtRegPassword";
            txtRegPassword.Size = new Size(325, 27);
            txtRegPassword.TabIndex = 21;
            txtRegPassword.UseSystemPasswordChar = true;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(77, 183);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(325, 27);
            textBox2.TabIndex = 20;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // txtRegUsername
            // 
            txtRegUsername.Location = new Point(77, 119);
            txtRegUsername.Margin = new Padding(3, 4, 3, 4);
            txtRegUsername.Name = "txtRegUsername";
            txtRegUsername.Size = new Size(325, 27);
            txtRegUsername.TabIndex = 19;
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
            label1.Click += label1_Click;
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
            // textBox1
            // 
            textBox1.Location = new Point(480, 319);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(325, 27);
            textBox1.TabIndex = 34;
            textBox1.UseSystemPasswordChar = true;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(480, 251);
            textBox3.Margin = new Padding(3, 4, 3, 4);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(325, 27);
            textBox3.TabIndex = 33;
            textBox3.UseSystemPasswordChar = true;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(480, 183);
            textBox4.Margin = new Padding(3, 4, 3, 4);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(325, 27);
            textBox4.TabIndex = 32;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(480, 119);
            textBox5.Margin = new Padding(3, 4, 3, 4);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(325, 27);
            textBox5.TabIndex = 31;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Location = new Point(488, 384);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(291, 85);
            groupBox1.TabIndex = 39;
            groupBox1.TabStop = false;
            groupBox1.Text = "Giới tính";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(22, 32);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(62, 24);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "Nam";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(155, 32);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(50, 24);
            radioButton2.TabIndex = 1;
            radioButton2.TabStop = true;
            radioButton2.Text = "Nữ";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // FormDangKy
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            ClientSize = new Size(886, 562);
            Controls.Add(groupBox1);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(textBox1);
            Controls.Add(textBox3);
            Controls.Add(textBox4);
            Controls.Add(textBox5);
            Controls.Add(btnCancel);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(checkBox1);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(btnRegister);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtRegPassword);
            Controls.Add(textBox2);
            Controls.Add(txtRegUsername);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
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
        private System.Windows.Forms.TextBox txtRegPassword;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox txtRegUsername;
        private System.Windows.Forms.Label label1;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox textBox1;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private GroupBox groupBox1;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
    }
}