using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Nhà xuất bản (bảng Publishers)</summary>
   public class Publisher
    {
        private int iD;
        private string name;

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

        public Publisher(int id, string name)
        {
            this.ID = id;
            this.Name = name;
        }
        public Publisher() { }
        public Publisher(DataRow row)
        {
            ID = (int)row["PublisherID"];
            Name = row["PublisherName"].ToString() ?? "";
        }
    }
}
