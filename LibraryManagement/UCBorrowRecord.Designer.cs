using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class UCBorrowRecord
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panel2 = new Panel();
            label1 = new Label();
            lblDemo = new Label();
            panel1 = new Panel();
            label3 = new Label();
            textBox3 = new TextBox();
            button6 = new Button();
            button7 = new Button();
            label11 = new Label();
            label5 = new Label();
            label6 = new Label();
            label8 = new Label();
            label7 = new Label();
            label9 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            button1 = new Button();
            panel3 = new Panel();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            colBookName = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colBorrowDate = new DataGridViewTextBoxColumn();
            colDueDate = new DataGridViewTextBoxColumn();
            button4 = new Button();
            button3 = new Button();
            SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            // panel2
            panel2.Location = new Point(0, 0);
            panel2.Size = new Size(972, 103);
            panel2.Name = "panel2";
            panel2.BackColor = Color.FromArgb(255, 252, 250);
            // label1
            label1.Location = new Point(20, 16);
            label1.Size = new Size(920, 50);
            label1.Name = "label1";
            label1.Text = "Mượn sách";
            label1.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(235, 96, 80);
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // lblDemo
            lblDemo.Location = new Point(22, 70);
            lblDemo.Size = new Size(920, 28);
            lblDemo.Name = "lblDemo";
            lblDemo.Text = "Lập phiếu mượn thử • Không ghi cơ sở dữ liệu";
            lblDemo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblDemo.ForeColor = Color.FromArgb(111, 100, 95);
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // panel1
            panel1.Location = new Point(20, 112);
            panel1.Size = new Size(932, 210);
            panel1.Name = "panel1";
            panel1.BackColor = Color.FromArgb(255, 252, 250);
            // label3
            label3.Location = new Point(15, 8);
            label3.Size = new Size(250, 32);
            label3.Name = "label3";
            label3.Text = "1. Độc giả";
            label3.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(73, 52, 45);
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // textBox3
            textBox3.Location = new Point(15, 48);
            textBox3.Size = new Size(355, 32);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Mã hoặc tên độc giả";
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.ForeColor = Color.FromArgb(73, 52, 45);
            textBox3.Font = new Font("Segoe UI", 10F);
            // button6
            button6.Location = new Point(385, 44);
            button6.Size = new Size(110, 36);
            button6.Name = "button6";
            button6.Text = "Tìm kiếm";
            button6.BackColor = Color.FromArgb(235, 96, 80);
            button6.ForeColor = Color.White;
            button6.FlatStyle = FlatStyle.Flat;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            button6.UseVisualStyleBackColor = false;
            button6.Enabled = true;
            // button7
            button7.Location = new Point(510, 44);
            button7.Size = new Size(110, 36);
            button7.Name = "button7";
            button7.Text = "Làm mới";
            button7.BackColor = Color.FromArgb(255, 252, 250);
            button7.ForeColor = Color.FromArgb(73, 52, 45);
            button7.FlatStyle = FlatStyle.Flat;
            button7.FlatAppearance.BorderSize = 1;
            button7.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            button7.UseVisualStyleBackColor = false;
            button7.Enabled = true;
            // label11
            label11.Location = new Point(15, 85);
            label11.Size = new Size(190, 30);
            label11.Name = "label11";
            label11.Text = "Mã: —";
            label11.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            label11.ForeColor = Color.FromArgb(73, 52, 45);
            label11.TextAlign = ContentAlignment.MiddleLeft;
            // label5
            label5.Location = new Point(215, 85);
            label5.Size = new Size(300, 30);
            label5.Name = "label5";
            label5.Text = "Tên: —";
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            label5.ForeColor = Color.FromArgb(73, 52, 45);
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // label6
            label6.Location = new Point(530, 85);
            label6.Size = new Size(375, 30);
            label6.Name = "label6";
            label6.Text = "Trạng thái: —";
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            label6.ForeColor = Color.FromArgb(73, 52, 45);
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // label8
            label8.Location = new Point(15, 120);
            label8.Size = new Size(330, 30);
            label8.Name = "label8";
            label8.Text = "2. Tên sách";
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(73, 52, 45);
            label8.TextAlign = ContentAlignment.MiddleLeft;
            // label7
            label7.Location = new Point(355, 120);
            label7.Size = new Size(100, 30);
            label7.Name = "label7";
            label7.Text = "Số lượng";
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            label7.ForeColor = Color.FromArgb(73, 52, 45);
            label7.TextAlign = ContentAlignment.MiddleLeft;
            // label9
            label9.Location = new Point(470, 120);
            label9.Size = new Size(140, 30);
            label9.Name = "label9";
            label9.Text = "Ngày mượn";
            label9.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            label9.ForeColor = Color.FromArgb(73, 52, 45);
            label9.TextAlign = ContentAlignment.MiddleLeft;
            // label4
            label4.Location = new Point(640, 120);
            label4.Size = new Size(140, 30);
            label4.Name = "label4";
            label4.Text = "Ngày trả";
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            label4.ForeColor = Color.FromArgb(73, 52, 45);
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // textBox1
            textBox1.Location = new Point(15, 154);
            textBox1.Size = new Size(325, 32);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Tên sách";
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.ForeColor = Color.FromArgb(73, 52, 45);
            textBox1.Font = new Font("Segoe UI", 10F);
            // textBox2
            textBox2.Location = new Point(355, 154);
            textBox2.Size = new Size(100, 32);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "1";
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.ForeColor = Color.FromArgb(73, 52, 45);
            textBox2.Font = new Font("Segoe UI", 10F);
            // dateTimePicker1
            dateTimePicker1.Location = new Point(470, 154);
            dateTimePicker1.Size = new Size(155, 32);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            // dateTimePicker2
            dateTimePicker2.Location = new Point(640, 154);
            dateTimePicker2.Size = new Size(155, 32);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Format = DateTimePickerFormat.Short;
            // button1
            button1.Location = new Point(805, 150);
            button1.Size = new Size(112, 38);
            button1.Name = "button1";
            button1.Text = "Thêm sách";
            button1.BackColor = Color.FromArgb(235, 96, 80);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            button1.UseVisualStyleBackColor = false;
            button1.Enabled = true;
            // panel3
            panel3.Location = new Point(20, 334);
            panel3.Size = new Size(932, 291);
            panel3.Name = "panel3";
            panel3.BackColor = Color.FromArgb(255, 252, 250);
            // label2
            label2.Location = new Point(15, 8);
            label2.Size = new Size(900, 32);
            label2.Name = "label2";
            label2.Text = "3. Chi tiết phiếu";
            label2.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(73, 52, 45);
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // dataGridView1
            dataGridView1.Location = new Point(15, 48);
            dataGridView1.Size = new Size(902, 183);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.GridColor = Color.FromArgb(234, 217, 204);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersHeight = 38;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 96, 80);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(73, 52, 45);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 219, 216);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 245, 238);
            // colBookName
            colBookName.Name = "colBookName";
            colBookName.HeaderText = "Tên sách";
            colBookName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // colQuantity
            colQuantity.Name = "colQuantity";
            colQuantity.HeaderText = "Số lượng";
            colQuantity.SortMode = DataGridViewColumnSortMode.NotSortable;
            // colBorrowDate
            colBorrowDate.Name = "colBorrowDate";
            colBorrowDate.HeaderText = "Ngày mượn";
            colBorrowDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // colDueDate
            colDueDate.Name = "colDueDate";
            colDueDate.HeaderText = "Ngày trả";
            colDueDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.Columns.AddRange(colBookName, colQuantity, colBorrowDate, colDueDate);
            // button4
            button4.Location = new Point(650, 242);
            button4.Size = new Size(125, 36);
            button4.Name = "button4";
            button4.Text = "Xóa dòng";
            button4.BackColor = Color.FromArgb(255, 252, 250);
            button4.ForeColor = Color.FromArgb(73, 52, 45);
            button4.FlatStyle = FlatStyle.Flat;
            button4.FlatAppearance.BorderSize = 1;
            button4.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            button4.UseVisualStyleBackColor = false;
            button4.Enabled = true;
            // button3
            button3.Location = new Point(790, 242);
            button3.Size = new Size(127, 36);
            button3.Name = "button3";
            button3.Text = "Lưu phiếu";
            button3.BackColor = Color.FromArgb(235, 96, 80);
            button3.ForeColor = Color.White;
            button3.FlatStyle = FlatStyle.Flat;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            button3.UseVisualStyleBackColor = false;
            button3.Enabled = false;
            Controls.Add(panel2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(lblDemo);
            Controls.Add(panel1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(dateTimePicker2);
            panel1.Controls.Add(button1);
            Controls.Add(panel3);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(dataGridView1);
            panel3.Controls.Add(button4);
            panel3.Controls.Add(button3);
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 245, 238);
            ForeColor = Color.FromArgb(73, 52, 45);
            Font = new Font("Segoe UI", 10F);
            Name = "UCBorrowRecord";
            Size = new Size(972, 653);
            button6.Click += button6_Click;
            button7.Click += button7_Click;
            button1.Click += button1_Click;
            button4.Click += button4_Click;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private Panel panel2 = null!;
        private Label label1 = null!;
        private Label lblDemo = null!;
        private Panel panel1 = null!;
        private Label label3 = null!;
        private TextBox textBox3 = null!;
        private Button button6 = null!;
        private Button button7 = null!;
        private Label label11 = null!;
        private Label label5 = null!;
        private Label label6 = null!;
        private Label label8 = null!;
        private Label label7 = null!;
        private Label label9 = null!;
        private Label label4 = null!;
        private TextBox textBox1 = null!;
        private TextBox textBox2 = null!;
        private DateTimePicker dateTimePicker1 = null!;
        private DateTimePicker dateTimePicker2 = null!;
        private Button button1 = null!;
        private Panel panel3 = null!;
        private Label label2 = null!;
        private DataGridView dataGridView1 = null!;
        private DataGridViewTextBoxColumn colBookName = null!;
        private DataGridViewTextBoxColumn colQuantity = null!;
        private DataGridViewTextBoxColumn colBorrowDate = null!;
        private DataGridViewTextBoxColumn colDueDate = null!;
        private Button button4 = null!;
        private Button button3 = null!;
    }
}
