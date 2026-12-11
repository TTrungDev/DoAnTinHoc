using LibraryManagement.DAO;
using LibraryManagement.DTO;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCBorrowRecord : UserControl
    {
        private Reader currentReader = null;
        private Book currentBook = null;
        private List<BorrowDetail> details = new List<BorrowDetail>();
        public UCBorrowRecord()
        {
            InitializeComponent();
            ResetUC();
        }

        private void ResetUC()
        {
            details.Clear();

            currentReader = null;
            currentBook = null;

            cboFindReader.DataSource = null;
            cboFindReader.Text = "";
            cboFindBook.DataSource = null;
            cboFindBook.Text = "";

            txtRemainingQuantityBook.Text = "";
            txtQuantityBook.Text = "";
            dtpReturnBook.Value = DateTime.Today;
            lblReaderID.Text = "Mã độc giả: ";
            lblReaderName.Text = "Tên độc giả: ";
            lblPhoneNumberReader.Text = "Số điện thoại: ";

            dtpReturnBook.Enabled = true;
            SaveBorrowSlip.Enabled = false;

            dgvBorrowDetails.DataSource = null;
        }

        private void FormatShowDetailsGrid()
        {
            dgvBorrowDetails.Columns["ID"]?.Visible = false;
            dgvBorrowDetails.Columns["ReturnDate"]?.Visible = false;
            dgvBorrowDetails.Columns["FineAmount"]?.Visible = false;
            dgvBorrowDetails.Columns["BorrowID"]?.Visible = false;
            dgvBorrowDetails.Columns["DaysLate"]?.Visible = false;
        }

        private void ShowDetails()
        {
            dgvBorrowDetails.DataSource = null;
            dgvBorrowDetails.DataSource = details;
            FormatShowDetailsGrid();
            // Cập nhật trạng thái của các nút dựa trên số lượng chi tiết mượn
            dtpReturnBook.Enabled = (details.Count == 0);
            SaveBorrowSlip.Enabled = (details.Count > 0);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ResetUC();
        }

        private void btnFindReader_Click(object sender, EventArgs e)
        {
            //string keywordSearch = txtFindReader.Text.Trim();
            //List<Reader> readers = ReaderDAO.Instance.SearchReaders(keywordSearch);
            //if (readers != null && readers.Count > 0)
            //{
            //    Reader reader = readers[0];
            //    lblReaderID.Text = "Mã độc giả:  " + reader.ID.ToString();
            //    lblReaderName.Text = "Tên độc giả: " + reader.FullName;
            //    lblPhoneNumberReader.Text = "Số điện thoại: " + reader.PhoneNumber;
            //}

            string keywordSearch = cboFindReader.Text.Trim();
            if (string.IsNullOrEmpty(keywordSearch)) return;

            List<Reader> readers = ReaderDAO.Instance.SearchReaders(keywordSearch);
            if (readers != null && readers.Count > 0)
            {
                cboFindReader.DataSource = readers;
                cboFindReader.DisplayMember = "FullName"; //+ "PhoneNumber"; // Hiển thị tên độc giả
                cboFindReader.ValueMember = "ID"; //
                cboFindReader.DroppedDown = true; // Mở danh sách xổ xuống
            }
            else
            {
                MessageBox.Show("Không tìm thấy độc giả nào!");
            }
        }

        // Xử lý sự kiện khi người dùng chọn một độc giả từ cboFindReader
        private void cboFindReader_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentReader = cboFindReader.SelectedItem as Reader; // Lưu thông tin độc giả hiện tại được chọn
            if (currentReader != null)
            {
                lblReaderID.Text = "Mã độc giả:  " + currentReader.ID.ToString();
                lblReaderName.Text = "Tên độc giả: " + currentReader.FullName;
                lblPhoneNumberReader.Text = "Số điện thoại: " + currentReader.PhoneNumber;
            }
        }

        private void btnFindBook_Click(object sender, EventArgs e)
        {
            string bookSearch = cboFindBook.Text.Trim();
            if (string.IsNullOrEmpty(bookSearch)) return;

            List<Book> books = BookDAO.Instance.SearchBooks(bookSearch);

            if (books != null && books.Count > 0)
            {
                cboFindBook.DataSource = books;
                cboFindBook.DisplayMember = "Title"; // Hiển thị tên sách
                cboFindBook.ValueMember = "ID"; //
                cboFindBook.DroppedDown = true; // Mở danh sách xổ xuống
            }
            else
            {
                MessageBox.Show("Không tìm thấy sách nào!");
            }
        }

        private void cboFindBook_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentBook = cboFindBook.SelectedItem as Book; // Lưu thông tin sách hiện tại được chọn
            if (currentBook != null)
            {
                txtRemainingQuantityBook.Text = currentBook.Available.ToString();
            }
        }
        private void btnAddBook_Click(object sender, EventArgs e)
        {
            // Xử lý điều kiện trước khi thêm sách vào danh sách mượn 
            if (currentReader == null || currentBook == null)
            {
                MessageBox.Show("Vui lòng chọn độc giả và sách trước khi thêm!");
                return;
            }
            // Cho qty = txtQuantityBook và kiểm tra nếu qty <= 0 thì thông báo lỗi
            if (!int.TryParse(txtQuantityBook.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng sách hợp lệ!");
                return;
            }
            if (dtpReturnBook.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Ngày trả không được trước hôm nay");
                return;
            }

            // Kiểm tra xem sách đã tồn tại trong danh sách mượn chưa
            // Nếu đã tồn tại thì cộng thêm số lượng, nếu chưa thì thêm mới
            BorrowDetail? existing = details.FirstOrDefault(item => item.BookID == currentBook.ID);
            // Tính tổng số lượng sách mượn hiện tại và số lượng sách mượn mới
            int total = qty + (existing != null ? existing.Quantity : 0);

            if (total > currentBook.Available)
            {
                MessageBox.Show("Chỉ còn " + currentBook.Available + " cuốn " + currentBook.Title);
                return;
            }
            if (existing == null)
            {
                // Thêm mới
                BorrowDetail newDetail = new BorrowDetail
                {
                    BookID = currentBook.ID,
                    BookTitle = currentBook.Title,
                    Quantity = qty,
                    BorrowDate = DateTime.Today,
                    DueDate = dtpReturnBook.Value.Date
                };
                details.Add(newDetail);
            }
            else
                existing.Quantity = total;

            ShowDetails();

            // Xóa lựa chọn sách để chọn cuốn tiếp theo
            cboFindBook.DataSource = null;
            cboFindBook.Text = "";
            txtRemainingQuantityBook.Text = "";
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            if (dgvBorrowDetails == null) return;

            //int index = dgvBorrowDetails.CurrentCell?.RowIndex ?? -1;
            int index;
            if (dgvBorrowDetails.CurrentCell != null)
                index = dgvBorrowDetails.CurrentCell.RowIndex;
            else
                index = -1;

            if (index < 0 || index >= details.Count) return;

            details.RemoveAt(index);

            ShowDetails();
        }

        private void btnSaveBorrowSlip_Click(object sender, EventArgs e)
        {
            // Xử lý điều kiện trước khi lưu phiếu mượn
            if (currentReader == null)
            {
                MessageBox.Show("Hãy chọn độc giả trước");
                return;
            }
            if (details.Count == 0)
            {
                MessageBox.Show("Phiếu chưa có sách nào");
                return;
            }

            // Tạo phiếu mượn
            BorrowRecord newRecord = new BorrowRecord()
            {
                ReaderID = currentReader.ID,
                IssuedBy = UserSession.CurrentAccount.UserID,
                BorrowDate = DateTime.Today,
                DueDate = dtpReturnBook.Value.Date,
                ReaderName = currentReader.FullName,
                IssuedByName = UserSession.CurrentAccount.FullName,
                Details = details
            };

            int borrowId = BorrowRecordDAO.Instance.CreateBorrowRecord(newRecord);
            if (borrowId > 0)
            {
                MessageBox.Show("Lập phiếu thành công, mã phiếu: " + borrowId);
                ResetUC();
            }
            else
            {
                MessageBox.Show("Lập phiếu thất bại");
            }

        }

    }
}
