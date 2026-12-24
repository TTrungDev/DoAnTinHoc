using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    public class Reader
    {
        private int iD;
        private string fullName;
        private DateTime? birthDate;
        private string gender;
        private string phoneNumber;
        private string email;
        private string address;
        private decimal balance;
        private DateTime createdAt;



        public int ID { get => iD; set => iD = value; }
        public string FullName { get => fullName; set => fullName = value; }
        public DateTime? BirthDate { get => birthDate; set => birthDate = value; }
        public string Gender { get => gender; set => gender = value; }
        public string PhoneNumber { get => phoneNumber; set => phoneNumber = value; }
        public string Email { get => email; set => email = value; }
        public string Address { get => address; set => address = value; }
        public decimal Balance { get => balance; set => balance = value; }
        public DateTime CreatedAt { get => createdAt; set => createdAt = value; }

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
