using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Tác giả (bảng Authors)</summary>
    public class Author
    {
        private int iD;
        private string authorsName;

        public int ID
        {
            get { return iD; }
            set { iD = value; }
        }
        public string AuthorsName
        {
            get { return authorsName; }
            set { authorsName = value; }
        }

        public Author(int iD,string authorsName)
        {
            this.ID = iD;
            this.AuthorsName = authorsName;
        }
        public Author() { }

        public Author(DataRow row)
        {
            ID = (int)row["AuthorID"];
            AuthorsName = row["AuthorName"].ToString() ?? "";
        }
    }
}
