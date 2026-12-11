using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class UCStatistical
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            lblTitle = new Label();
            pnlMonthlyChart = new Panel();
            lblMonthly = new Label();
            pnlCategoryChart = new Panel();
            lblCategory = new Label();
            pnlTopBooks = new Panel();
            lblTop = new Label();
            dgvTopBooks = new DataGridView();
            label1 = new Label();
            pnlMonthlyChart.SuspendLayout();
            pnlCategoryChart.SuspendLayout();
            pnlTopBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopBooks).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(235, 96, 80);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(932, 92);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Thống kê & Báo cáo";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlMonthlyChart
            // 
            pnlMonthlyChart.BackColor = Color.FromArgb(255, 252, 250);
            pnlMonthlyChart.Controls.Add(lblMonthly);
            pnlMonthlyChart.Location = new Point(20, 115);
            pnlMonthlyChart.Name = "pnlMonthlyChart";
            pnlMonthlyChart.Size = new Size(535, 295);
            pnlMonthlyChart.TabIndex = 2;
            pnlMonthlyChart.Paint += pnlMonthlyChart_Paint;
            // 
            // lblMonthly
            // 
            lblMonthly.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblMonthly.ForeColor = Color.FromArgb(73, 52, 45);
            lblMonthly.Location = new Point(15, 8);
            lblMonthly.Name = "lblMonthly";
            lblMonthly.Size = new Size(505, 35);
            lblMonthly.TabIndex = 0;
            lblMonthly.Text = "Lượt mượn theo tháng";
            lblMonthly.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCategoryChart
            // 
            pnlCategoryChart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlCategoryChart.BackColor = Color.FromArgb(255, 252, 250);
            pnlCategoryChart.Controls.Add(lblCategory);
            pnlCategoryChart.Location = new Point(561, 115);
            pnlCategoryChart.Name = "pnlCategoryChart";
            pnlCategoryChart.Size = new Size(391, 295);
            pnlCategoryChart.TabIndex = 3;
            pnlCategoryChart.Paint += pnlCategoryChart_Paint;
            // 
            // lblCategory
            // 
            lblCategory.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(73, 52, 45);
            lblCategory.Location = new Point(15, 8);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(350, 35);
            lblCategory.TabIndex = 0;
            lblCategory.Text = "Thể loại sách";
            lblCategory.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTopBooks
            // 
            pnlTopBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlTopBooks.BackColor = Color.FromArgb(255, 252, 250);
            pnlTopBooks.Controls.Add(lblTop);
            pnlTopBooks.Controls.Add(dgvTopBooks);
            pnlTopBooks.Location = new Point(20, 425);
            pnlTopBooks.Name = "pnlTopBooks";
            pnlTopBooks.Size = new Size(932, 200);
            pnlTopBooks.TabIndex = 4;
            // 
            // lblTop
            // 
            lblTop.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTop.ForeColor = Color.FromArgb(73, 52, 45);
            lblTop.Location = new Point(15, 10);
            lblTop.Name = "lblTop";
            lblTop.Size = new Size(900, 33);
            lblTop.TabIndex = 0;
            lblTop.Text = "Sách được mượn nhiều";
            lblTop.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvTopBooks
            // 
            dgvTopBooks.AllowUserToAddRows = false;
            dgvTopBooks.AllowUserToDeleteRows = false;
            dgvTopBooks.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(255, 245, 238);
            dgvTopBooks.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvTopBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTopBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopBooks.BackgroundColor = Color.White;
            dgvTopBooks.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvTopBooks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvTopBooks.ColumnHeadersHeight = 40;
            dgvTopBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle6.SelectionBackColor = Color.MistyRose;
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvTopBooks.DefaultCellStyle = dataGridViewCellStyle6;
            dgvTopBooks.EnableHeadersVisualStyles = false;
            dgvTopBooks.GridColor = Color.FromArgb(234, 217, 204);
            dgvTopBooks.Location = new Point(15, 48);
            dgvTopBooks.MultiSelect = false;
            dgvTopBooks.Name = "dgvTopBooks";
            dgvTopBooks.ReadOnly = true;
            dgvTopBooks.RowHeadersVisible = false;
            dgvTopBooks.RowHeadersWidth = 51;
            dgvTopBooks.RowTemplate.Height = 38;
            dgvTopBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTopBooks.Size = new Size(902, 137);
            dgvTopBooks.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(614, 240);
            label1.Name = "label1";
            label1.Size = new Size(191, 23);
            label1.TabIndex = 5;
            label1.Text = "chỗ này chừa nằm hả??";
            // 
            // UCStatistical
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 245, 238);
            Controls.Add(lblTitle);
            Controls.Add(pnlMonthlyChart);
            Controls.Add(pnlCategoryChart);
            Controls.Add(pnlTopBooks);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(73, 52, 45);
            Name = "UCStatistical";
            Size = new Size(972, 653);
            pnlMonthlyChart.ResumeLayout(false);
            pnlCategoryChart.ResumeLayout(false);
            pnlTopBooks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTopBooks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private Label lblTitle;
        private Panel pnlMonthlyChart;
        private Panel pnlCategoryChart;
        private Label lblMonthly;
        private Label lblCategory;
        private Panel pnlTopBooks;
        private Label lblTop;
        private DataGridView dgvTopBooks;
        private Label label1;
    }
}
