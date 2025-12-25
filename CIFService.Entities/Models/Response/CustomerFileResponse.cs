using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Response
{
    public class CustomerFileResponse
    {
        /// <summary>ID File hồ sơ</summary>
        public int? CustomerFileID { get; set; }
        /// <summary>ID Khách hàng</summary>
        public Nullable<int> CustomerID { get; set; }
        /// <summary>Loại file</summary>
        public Nullable<int> FileType { get; set; }
        public string? Code { get; set; }
        public string? FolderCode { get; set; }
        public string? Name { get; set; }
        /// <summary>Đường dẫn 1</summary>
        public string Path { get; set; }
        /// <summary>Đường dẫn 2</summary>
        public string Path2 { get; set; }
        /// <summary>Mô tả</summary>
        public string Description { get; set; }
        /// <summary>Tình trạng: 1: Sử đụng 0: Không sử dụng</summary>
        public Nullable<sbyte> Status { get; set; }
        /// <summary>Ngày tạo</summary>
        public Nullable<System.DateTime> Created { get; set; }
        /// <summary>Người tạo</summary>
        public string CreatedBy { get; set; }
        /// <summary>Ngày cập nhật</summary>
        public Nullable<System.DateTime> Updated { get; set; }
        /// <summary>Người cập nhật</summary>
        public string UpdatedBy { get; set; }
    }
    public class CustomerFileByFolderCodeRequest
    {
        public string CifCode { get; set; }
        public List<string> FolderCodes { get; set; }
    }
    public class CustomerFileByFolderCodesResponse
    {
        /// <summary>ID File hồ sơ</summary>
        public int? CustomerFileID { get; set; }
        /// <summary>ID Khách hàng</summary>
        public Nullable<int> CustomerID { get; set; }
        /// <summary>Loại file</summary>
        public Nullable<int> FileType { get; set; }
        public string? Code { get; set; }
        public string? FolderCode { get; set; }
        public string? Name { get; set; }
        /// <summary>Đường dẫn 1</summary>
        public string Path { get; set; }
        /// <summary>Đường dẫn 2</summary>
        public string Path2 { get; set; }
        /// <summary>Mô tả</summary>
        public string Description { get; set; }
        /// <summary>Tình trạng: 1: Sử đụng 0: Không sử dụng</summary>
        public Nullable<sbyte> Status { get; set; }
        /// <summary>Ngày tạo</summary>
        public long? Created { get; set; }
        /// <summary>Người tạo</summary>
        public string CreatedBy { get; set; }
        /// <summary>Ngày cập nhật</summary>
        public long? Updated { get; set; }
        /// <summary>Người cập nhật</summary>
        public string UpdatedBy { get; set; }
    }
}
