using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Thể loại sách (bảng Categories)</summary>
   public class Category
    {
        private int iD;
        private string name;
        private string description;

        public int ID
        {
            get { return iD; }
            set { iD = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public Category() { }

        public Category(DataRow row)
        {
            ID = (int)row["CategoryID"];
            Name = row["CategoryName"].ToString() ?? "";
            Description = row["Description"].ToString() ?? "";
        }
        public Category() { }
        public Category(int id, string name, string description)
        {
            this.ID = id;
            this.Name = name;
            this.Description = description;
        }
    }
}
