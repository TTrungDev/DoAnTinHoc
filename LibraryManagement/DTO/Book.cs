using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Sách (bảng Books). CategoryName/AuthorName/PublisherName chỉ có khi query JOIN, dùng để hiển thị lên lưới</summary>
    public class Book
    {
        private int iD;
        private string title;
        private int categoryID;
        private int authorID;
        private int publisherID;
        private int publishYear;
        private int quantity;
        private int available;
        private string description;
        private DateTime createdAt;
        private string categoryName;
        private string authorName;
        private string publisherName;

        public int ID
        {
            get { return iD; }
            set { iD = value; }
        }
        public string Title
        {
            get { return title; }
            set { title = value; }
        }
        public int CategoryID
        {
            get { return categoryID; }
            set { categoryID = value; }
        }
        public int AuthorID
        {
            get { return authorID; }
            set { authorID = value; }
        }
        public int PublisherID
        {
            get { return publisherID; }
            set { publisherID = value; }
        }
        public int? PublishYear
        {
            get { return publishYear; }
            set { publishYear = value; }
        }
        public int Quantity 
        {
            get { return quantity; }
            set { quantity = value; }
        }
        public int Available 
        {
            get { return available; }
            set { available = value; }
        }
        public string Description 
        {
            get { return description; }
            set { description = value; }
        }
        public DateTime CreatedAt 
        {
            get { return createdAt; }
            set { createdAt = value; }
        }
        public string CategoryName 
        {
            get { return categoryName; }
            set { categoryName = value; }
        }
        public string AuthorName 
        {
            get { return authorName; }
            set { authorName = value; }
        }
        public string PublisherName 
        {
            get { return publisherName; }
            set { publisherName = value; }
        }

        public Book(int iD, string title, int categoryID, int authorID, int publisherID, int? publishYear, int quantity, int available, string description, DateTime createdAt, string categoryName, string authorName, string publisherName)
        {
            this.ID = iD;
            this.Title = title;
            this.CategoryID = categoryID;
            this.AuthorID = authorID;
            this.PublisherID = publisherID;
            this.PublishYear = publishYear;
            this.Quantity = quantity;
            this.Available = available;
            this.Description = description;
            this.CreatedAt = createdAt;
            this.CategoryName = categoryName;
            this.AuthorName = authorName;
            this.PublisherName = publisherName;
        }
        public Book() { }

        public Book(DataRow row)
        {
            ID = (int)row["BookID"];
            Title = row["Title"].ToString() ?? "";
            CategoryID = (int)row["CategoryID"];
            AuthorID = (int)row["AuthorID"];
            PublisherID = (int)row["PublisherID"];
            PublishYear = row["PublishYear"] == DBNull.Value ? (int?)null : (int)row["PublishYear"];
            Quantity = (int)row["Quantity"];
            Available = (int)row["Available"];
            Description = row["Description"].ToString() ?? "";
            CreatedAt = (DateTime)row["CreatedAt"];
            CategoryName = row.Table.Columns.Contains("CategoryName") ? (row["CategoryName"].ToString() ?? "") : "";
            AuthorName = row.Table.Columns.Contains("AuthorName") ? (row["AuthorName"].ToString() ?? "") : "";
            PublisherName = row.Table.Columns.Contains("PublisherName") ? (row["PublisherName"].ToString() ?? "") : "";
        }
    }
}
