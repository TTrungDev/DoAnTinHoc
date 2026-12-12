using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Policy;

namespace LibraryManagement.DAO
{
    //Sách, tìm kiếm, lọc, sắp xếp
    internal class BookDAO
    {
        private static BookDAO instance;

        public static BookDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new BookDAO();
                return instance;
            }
            private set { instance = value; }
        }

        //Lấy toàn bộ sách (JOIN để có CategoryName, AuthorName, PublisherName)
        public List<Book> LoadBookList()
        {
            List<Book> books = new List<Book>();
            DataTable data = DataProvider.Instance.ExecuteQuery("USP_GetBooks");
            foreach (DataRow item in data.Rows)
            {
                Book book = new Book(item);
                books.Add(book);
            }
            return books;
        }

        //Tìm/lọc/sắp xếp. criteria: ID | Title | Author | Publisher | Category (rỗng = tìm mọi cột). categoryId null = không lọc. sortBy: Title | PublishYear | Quantity
        public List<Book> SearchBooks(string title)
        {
           string query = "EXEC USP_SearchBooks @title";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { title});
            List<Book> books = new List<Book>();
            foreach (DataRow item in data.Rows)
            {
                Book book = new Book(item);
                books.Add(book);
            }
            return books;
        }

        //Lấy 1 cuốn sách, không có thì null
        public Book? GetBookById(int bookId)
        {
            string query = "EXEC USP_GetBookById @bookId";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { bookId });
            if (data.Rows.Count > 0)
            {
                return new Book(data.Rows[0]);
            }
            return null;
        }

        //Thêm sách (Available ban đầu = Quantity)
        public bool AddBook(string title, int categoryID, int authorID, int publisherID, int publishYear, int quantity)
        {
            string query = "EXEC USP_AddBook @title , @categoryID , @authorID , @publisherID , @publishYear , @quantity                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        ";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[]                                                                            {                                   
                 title,
                 categoryID,
                 authorID,
                 publisherID,
                 publishYear,
                 quantity
            });
            return result > 0;
        }

        //Sửa sách theo book.ID
        
        public bool UpdateBook(Book book)
        {
            string query = "EXEC USP_UpdateBook @bookId , @title , @categoryID , @authorID , @publisherID , @publishYear , @quantity";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { book.ID, book.Title, book.CategoryID, book.AuthorID, book.PublisherID, book.PublishYear, book.Quantity });
            return result > 0;
        }

        //Xóa sách; trả false nếu sách đã có trong phiếu mượn
        public bool DeleteBook(int bookId)
        {
            string query = "EXEC USP_DeleteBook @bookId";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { bookId });
            return result > 0;
        }

        //Các sách độc giả đã mượn (có Description), làm dữ liệu cho AI đề xuất
        public List<Book> LoadBooksBorrowedByReader(int readerId)
        {
            string query = "EXEC USP_GetBooksBorrowedByReader @readerId";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { readerId });
            List<Book> books = new List<Book>();
            foreach (DataRow item in data.Rows)
            {
                Book book = new Book(item);
                books.Add(book);
            }
            return books;
        }
    }
}
