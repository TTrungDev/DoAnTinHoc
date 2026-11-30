using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Cấu hình hệ thống (bảng Settings)</summary>
    public class Setting
    {
        private string key;
        private string value;
        private string description;

        public string Key
        {
            get { return key; }
            set { key = value; }
        }

        public string Value
        {
            get { return value; }
            set { this.value = value; }// Trùng tên value
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public Setting() { }
        public Setting(string key, string value, string description)
        {
            this.Key = key;
            this.Value = value;
            this.Description = description;
        }
        public Setting(DataRow row)
        {
            Key = row["SettingKey"].ToString() ?? "";
            Value = row["SettingValue"].ToString() ?? "";
            Description = row["Description"].ToString() ?? "";
        }
    }
}
