using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Độc giả (bảng Users). Balance là số dư quỹ</summary>
    public class Reader
    {
        private int iD;
        private string fullName;
        private DateTime? birthDate;
        private string gender;

        public int ID
        {
            get { return iD; }
            set { iD = value; }
        }

        public string FullName
        {
            get { return fullName; }
            set { fullName = value; }
        }

        public DateTime? BirthDate
        {
            get { return birthDate; }
            set { birthDate = value; }
        }

        public string Gender
        {
            get { return gender; }
            set { gender = value; }
        }
        public string PhoneNumber { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public decimal Balance { get; set; }
        public DateTime CreatedAt { get; set; }

        public Reader() { }

        public Reader(DataRow row)
        {
            ID = (int)row["UserID"];
            FullName = row["FullName"].ToString() ?? "";
            BirthDate = row["BirthDate"] == DBNull.Value ? (DateTime?)null : (DateTime)row["BirthDate"];
            Gender = row["Gender"].ToString() ?? "";
            PhoneNumber = row["PhoneNumber"].ToString() ?? "";
            Email = row["Email"].ToString() ?? "";
            Address = row["Address"].ToString() ?? "";
            Balance = (decimal)row["Balance"];
            CreatedAt = (DateTime)row["CreatedAt"];
        }

        public Reader(string fullName, DateTime? birthDate, string gender, string phoneNumber, string email, string address, decimal balance, DateTime createdAt)
        {
            FullName = fullName;
            BirthDate = birthDate;
            Gender = gender;
            PhoneNumber = phoneNumber;
            Email = email;
            Address = address;
            Balance = balance;
            CreatedAt = createdAt;
        }
    }
}
