using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DAO
{
    //Tác giả
    internal class AuthorDAO
    {
        private static AuthorDAO? instance;

        public static AuthorDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new AuthorDAO();
                return instance;
            }
            private set { instance = value; }
        }

        private AuthorDAO() { }

        //Lấy toàn bộ tác giả
        public List<Author> LoadAuthorList()
        {
            List<Author> authors = new List<Author>();
            DataTable data = DataProvider.Instance.ExecuteQuery("USP_GetAuthors");
            foreach (DataRow item in data.Rows)
            {
                Author author = new Author(item);
                authors.Add(author);
            }
            return authors;
        }

        //Tìm tác giả theo tên (LIKE)
        public List<Author> SearchAuthors(string AuthorsName)
        {
            string query = "EXEC USP_SearchAuthors @AthorsName";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { AuthorsName});
            List<Author> authors = new List<Author>();
            foreach (DataRow item in data.Rows)
            {
                Author author = new Author(item);
                authors.Add(author);
            }
            return authors;
        }

        //Thêm tác giả
        public bool AddAuthor(Author author)
        {
            string query = "EXEC USP_AddAuthor @name , @ID";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { author.AuthorsName,author.ID });
            return result > 0;
        }

        //Sửa tác giả theo author.ID
        public bool UpdateAuthor(Author author)
        {
            string query = "EXEC USP_UpdateAuthor @name , @ID";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { author.AuthorsName, author.ID });
            return result > 0;
        }

        //Xóa tác giả; trả false nếu còn sách của tác giả này
         public bool DeleteAuthor(int authorId)
        {
            string query = "EXEC USP_DeleteAuthor @authorId";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { authorId });
            return result > 0;
        }
    }
}
