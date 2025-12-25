using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Request
{
    public class VerifyRequestModel
    {
        public CustomerProfileVerifyRequestModel profile { get; set; }
        public List<CompanyVerifyRequestModel> companies { get; set; }
    }

    public class CustomerProfileVerifyRequestModel
    {
        /// <summary>Tên khách hàng</summary>
        public string Name { get; set; }
        /// <summary>Ngày sinh</summary>
        public long? Birthday { get; set; }
        /// <summary>Giới tính</summary>
        public string Gender { get; set; }
        /// <summary>Ngày cấp GPLX</summary>
        public long? GPLXDate { get; set; }
        /// <summary>Ngày cấp hộ chiếu</summary>
        public long? PassportDate { get; set; }
        /// <summary>Ngày cấp CMND</summary>
        public long? CMNDDate { get; set; }
        /// <summary>Ngày cấp giấy tờ khác</summary>
        public long? OtherIDDate { get; set; }
        /// <summary>Số điện thoại chính</summary>
        public string PrimaryPhone { get; set; }
        /// <summary>Số điện thoại phụ</summary>
        public string SubPhone { get; set; }
        /// <summary>Số CMND</summary>
        public string CMND { get; set; }
        /// <summary>Số hộ chiếu</summary>
        public string Passport { get; set; }
        /// <summary>Số CCCD</summary>
        public string IDNumber { get; set; }
        /// <summary>Số giấy phép lái xe</summary>
        public string GPLX { get; set; }
        /// <summary>Số giấy tờ khác</summary>
        public string OtherId { get; set; }
        /// <summary>
        /// Hệ thống thêm dữ liệu
        /// </summary>
        public string RequestSystem { get; set; }
        /// <summary>Mã CIF</summary>
        public string CIFCODE { get; set; }
        /// <summary>Loại khách hàng: 1:Cá nhân/2:Doanh nghiệp/3:Đầu tư</summary>
        public string ClientType { get; set; }
        /// <summary>Ngày cấp CCCD</summary>
        public long? IDDate { get; set; }

    }
    public class CompanyVerifyRequestModel
    {
        public string Name { get; set; }
        /// <summary>Mã số doanh nghiệp, số đăng ký dinh doanh</summary>
        public string IdentityCode { get; set; }
        /// <summary>Ngày cấp số đăng ký</summary>
        public long? IdentityDate { get; set; }
    }
    public class VerifyModel
    {
        public CustomerProfileVerifyModel profile { get; set; }
        public List<CompanyVerifyModel> companies { get; set; }
    }

    public class CustomerProfileVerifyModel
    {
        /// <summary>Tên khách hàng</summary>
        public string Name { get; set; }
        /// <summary>Ngày sinh</summary>
        public DateTime? Birthday { get; set; }
        /// <summary>Giới tính</summary>
        public string Gender { get; set; }
        /// <summary>Ngày cấp GPLX</summary>
        public DateTime? GPLXDate { get; set; }
        /// <summary>Ngày cấp hộ chiếu</summary>
        public DateTime? PassportDate { get; set; }
        /// <summary>Ngày cấp CMND</summary>
        public DateTime? CMNDDate { get; set; }
        /// <summary>Ngày cấp giấy tờ khác</summary>
        public DateTime? OtherIDDate { get; set; }
        /// <summary>Số điện thoại chính</summary>
        public string PrimaryPhone { get; set; }
        /// <summary>Số điện thoại phụ</summary>
        public string SubPhone { get; set; }
        /// <summary>Số CMND</summary>
        public string CMND { get; set; }
        /// <summary>Số hộ chiếu</summary>
        public string Passport { get; set; }
        /// <summary>Số CCCD</summary>
        public string IDNumber { get; set; }
        /// <summary>Số giấy phép lái xe</summary>
        public string GPLX { get; set; }
        /// <summary>Số giấy tờ khác</summary>
        public string OtherId { get; set; }
        /// <summary>
        /// Hệ thống thêm dữ liệu
        /// </summary>
        public string RequestSystem { get; set; }
        /// <summary>Mã CIF</summary>
        public string CIFCODE { get; set; }
        /// <summary>Loại khách hàng: 1:Cá nhân/2:Doanh nghiệp/3:Đầu tư</summary>
        public string ClientType { get; set; }
        /// <summary>Ngày cấp CCCD</summary>
        public DateTime? IDDate { get; set; }

    }
    public class CompanyVerifyModel
    {
        public string Name { get; set; }
        /// <summary>Mã số doanh nghiệp, số đăng ký dinh doanh</summary>
        public string IdentityCode { get; set; }
        /// <summary>Ngày cấp số đăng ký</summary>
        public DateTime? IdentityDate { get; set; }
    }
}
