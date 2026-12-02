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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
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
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(255, 252, 250);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(lblDemo);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(972, 103);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(235, 96, 80);
            label1.Location = new Point(20, 16);
            label1.Name = "label1";
            label1.Size = new Size(920, 50);
            label1.TabIndex = 0;
            label1.Text = "Mượn sách";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDemo
            // 
            lblDemo.Font = new Font("Segoe UI", 10F);
            lblDemo.ForeColor = Color.FromArgb(111, 100, 95);
            lblDemo.Location = new Point(22, 70);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(920, 28);
            lblDemo.TabIndex = 1;
            lblDemo.Text = "Lập phiếu mượn thử • Không ghi cơ sở dữ liệu";
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(255, 252, 250);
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
            panel1.Location = new Point(20, 112);
            panel1.Name = "panel1";
            panel1.Size = new Size(932, 210);
            panel1.TabIndex = 1;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(73, 52, 45);
            label3.Location = new Point(15, 8);
            label3.Name = "label3";
            label3.Size = new Size(250, 32);
            label3.TabIndex = 0;
            label3.Text = "1. Độc giả";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox3
            // 
            textBox3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Font = new Font("Segoe UI", 10F);
            textBox3.ForeColor = Color.FromArgb(73, 52, 45);
            textBox3.Location = new Point(15, 48);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Mã hoặc tên độc giả";
            textBox3.Size = new Size(355, 30);
            textBox3.TabIndex = 1;
            // 
            // button6
            // 
            button6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button6.BackColor = Color.FromArgb(235, 96, 80);
            button6.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.ForeColor = Color.White;
            button6.Location = new Point(385, 44);
            button6.Name = "button6";
            button6.Size = new Size(110, 36);
            button6.TabIndex = 2;
            button6.Text = "Tìm kiếm";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button7.BackColor = Color.FromArgb(255, 252, 250);
            button7.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            button7.FlatStyle = FlatStyle.Flat;
            button7.ForeColor = Color.FromArgb(73, 52, 45);
            button7.Location = new Point(510, 44);
            button7.Name = "button7";
            button7.Size = new Size(110, 36);
            button7.TabIndex = 3;
            button7.Text = "Làm mới";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // label11
            // 
            label11.Font = new Font("Segoe UI", 10F);
            label11.ForeColor = Color.FromArgb(73, 52, 45);
            label11.Location = new Point(15, 85);
            label11.Name = "label11";
            label11.Size = new Size(190, 30);
            label11.TabIndex = 4;
            label11.Text = "Mã: —";
            label11.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.FromArgb(73, 52, 45);
            label5.Location = new Point(215, 85);
            label5.Name = "label5";
            label5.Size = new Size(300, 30);
            label5.TabIndex = 5;
            label5.Text = "Tên: —";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.FromArgb(73, 52, 45);
            label6.Location = new Point(530, 85);
            label6.Name = "label6";
            label6.Size = new Size(375, 30);
            label6.TabIndex = 6;
            label6.Text = "Trạng thái: —";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(73, 52, 45);
            label8.Location = new Point(15, 120);
            label8.Name = "label8";
            label8.Size = new Size(330, 30);
            label8.TabIndex = 7;
            label8.Text = "2. Tên sách";
            label8.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label7.Font = new Font("Segoe UI", 10F);
            label7.ForeColor = Color.FromArgb(73, 52, 45);
            label7.Location = new Point(355, 120);
            label7.Name = "label7";
            label7.Size = new Size(100, 30);
            label7.TabIndex = 8;
            label7.Text = "Số lượng";
            label7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label9.Font = new Font("Segoe UI", 10F);
            label9.ForeColor = Color.FromArgb(73, 52, 45);
            label9.Location = new Point(470, 120);
            label9.Name = "label9";
            label9.Size = new Size(140, 30);
            label9.TabIndex = 9;
            label9.Text = "Ngày mượn";
            label9.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.FromArgb(73, 52, 45);
            label4.Location = new Point(640, 120);
            label4.Name = "label4";
            label4.Size = new Size(140, 30);
            label4.TabIndex = 10;
            label4.Text = "Ngày trả";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.ForeColor = Color.FromArgb(73, 52, 45);
            textBox1.Location = new Point(15, 154);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Tên sách";
            textBox1.Size = new Size(325, 30);
            textBox1.TabIndex = 11;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 10F);
            textBox2.ForeColor = Color.FromArgb(73, 52, 45);
            textBox2.Location = new Point(355, 154);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "1";
            textBox2.Size = new Size(100, 30);
            textBox2.TabIndex = 12;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(470, 154);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(155, 30);
            dateTimePicker1.TabIndex = 13;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dateTimePicker2.Format = DateTimePickerFormat.Short;
            dateTimePicker2.Location = new Point(640, 154);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(155, 30);
            dateTimePicker2.TabIndex = 14;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = Color.FromArgb(235, 96, 80);
            button1.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(805, 150);
            button1.Name = "button1";
            button1.Size = new Size(112, 38);
            button1.TabIndex = 15;
            button1.Text = "Thêm sách";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.FromArgb(255, 252, 250);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(dataGridView1);
            panel3.Controls.Add(button4);
            panel3.Controls.Add(button3);
            panel3.Location = new Point(20, 334);
            panel3.Name = "panel3";
            panel3.Size = new Size(932, 291);
            panel3.TabIndex = 2;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(73, 52, 45);
            label2.Location = new Point(15, 8);
            label2.Name = "label2";
            label2.Size = new Size(900, 32);
            label2.TabIndex = 0;
            label2.Text = "3. Chi tiết phiếu";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 245, 238);
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.ColumnHeadersHeight = 38;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colBookName, colQuantity, colBorrowDate, colDueDate });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(250, 219, 216);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(234, 217, 204);
            dataGridView1.Location = new Point(15, 48);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(902, 183);
            dataGridView1.TabIndex = 1;
            // 
            // colBookName
            // 
            colBookName.HeaderText = "Tên sách";
            colBookName.MinimumWidth = 6;
            colBookName.Name = "colBookName";
            colBookName.ReadOnly = true;
            colBookName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colQuantity
            // 
            colQuantity.HeaderText = "Số lượng";
            colQuantity.MinimumWidth = 6;
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            colQuantity.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colBorrowDate
            // 
            colBorrowDate.HeaderText = "Ngày mượn";
            colBorrowDate.MinimumWidth = 6;
            colBorrowDate.Name = "colBorrowDate";
            colBorrowDate.ReadOnly = true;
            colBorrowDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDueDate
            // 
            colDueDate.HeaderText = "Ngày trả";
            colDueDate.MinimumWidth = 6;
            colDueDate.Name = "colDueDate";
            colDueDate.ReadOnly = true;
            colDueDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button4.BackColor = Color.FromArgb(255, 252, 250);
            button4.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            button4.FlatStyle = FlatStyle.Flat;
            button4.ForeColor = Color.FromArgb(73, 52, 45);
            button4.Location = new Point(650, 242);
            button4.Name = "button4";
            button4.Size = new Size(125, 36);
            button4.TabIndex = 2;
            button4.Text = "Xóa dòng";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button3.BackColor = Color.FromArgb(235, 96, 80);
            button3.Enabled = false;
            button3.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.White;
            button3.Location = new Point(790, 242);
            button3.Name = "button3";
            button3.Size = new Size(127, 36);
            button3.TabIndex = 3;
            button3.Text = "Lưu phiếu";
            button3.UseVisualStyleBackColor = false;
            // 
            // UCBorrowRecord
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 245, 238);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panel3);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(73, 52, 45);
            Name = "UCBorrowRecord";
            Size = new Size(972, 653);
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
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
