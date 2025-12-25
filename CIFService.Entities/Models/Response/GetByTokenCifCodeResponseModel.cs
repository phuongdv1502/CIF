using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Response
{
    public class GetByTokenCifCodeResponseModel
    {
        public int ID { get; set; }

        /// <summary>
        /// Mã ID khách hàng ( không dùng)
        /// </summary>
        public int CustomerID { get; set; }
        /// <summary>Mã nguồn cung cấp</summary>
        public string SourceID { get; set; }

        /// <summary>Ngày cấp CCCD</summary>
        public long? IDDate { get; set; }

        /// <summary>Nơi cấp CCCD</summary>
        public string IDPlace { get; set; }

        /// <summary>Ảnh CCCD</summary>
        public string IDImg { get; set; }

        /// <summary>Mô tả khác</summary>
        public string OtherNote { get; set; }

        /// <summary>Tỷ lệ/Hạng</summary>
        public Nullable<int> Rate { get; set; }

        /// <summary>Tên khách hàng</summary>
        public string Name { get; set; }

        /// <summary>Ngày sinh</summary>
        public long? Birthday { get; set; }

        /// <summary>Giới tính</summary>
        public Gender Gender { get; set; }

        /// <summary>Nghề nghiệp</summary>
        public string Job { get; set; }

        /// <summary>Hòm thư</summary>
        public string Email { get; set; }

        /// <summary>Tên công ty</summary>
        public string CompanyName { get; set; }

        /// <summary>Số điện thoại công ty</summary>
        public string CompanyPhone { get; set; }

        /// <summary>Địa chỉ công ty</summary>
        public string CompanyAddress { get; set; }
        /// <summary>Tình trạng</summary>
        public Nullable<short> Status { get; set; }
        /// <summary>Thời gian tạo</summary>
        public long? Created { get; set; }

        /// <summary>Người tạo</summary>
        public Nullable<int> CreatedBy { get; set; }

        /// <summary>Thời gian cập nhật</summary>
        public long? Updated { get; set; }
        /// <summary>Người cập nhật</summary>
        public Nullable<int> UpdatedBy { get; set; }
        /// <summary>Ngày cấp GPLX</summary>
        public long? GPLXDate { get; set; }
        /// <summary>Nơi cấp GPLX</summary>
        public string GPLXPlace { get; set; }

        /// <summary>Ngày cấp hộ chiếu</summary>
        public long? PassportDate { get; set; }

        /// <summary>Nơi cấp hộ chiếu</summary>
        public string PassportPlace { get; set; }

        /// <summary>Ngày cấp CMND</summary>
        public long? CMNDDate { get; set; }

        /// <summary>Nơi cấp CMND</summary>
        public string CMNDPlace { get; set; }
        /// <summary>Ngày cấp giấy tờ khác</summary>
        public long? OtherIDDate { get; set; }
        /// <summary>Nơi cấp giấy tờ khác</summary>
        public string OtherIDPlace { get; set; }

        /// <summary>Lĩnh vực công tác</summary>
        public string JobType { get; set; }

        /// <summary>Là khách hàng không uy tín</summary>
        public Nullable<sbyte> IsBlackList { get; set; }

        /// <summary>Thời gian hoạt động cuối cùng</summary>
        public long? LastActive { get; set; }

        /// <summary>Danh sách thiết bị di động</summary>
        public string MobileDeviceIds { get; set; }

        /// <summary>Số điện thoại</summary>
        public string Phone { get; set; }

        /// <summary>Số CMND</summary>
        public string CMND { get; set; }

        /// <summary>Địa chỉ</summary>
        public string Address { get; set; }

        /// <summary>Tóm tắt keyword</summary>
        public string CustomerINDX { get; set; }
        /// <summary>Số hộ chiếu</summary>
        public string Passport { get; set; }
        /// <summary>Số CCCD</summary>
        public string IDNumber { get; set; }

        /// <summary>Số giấy phép lái xe</summary>
        public string GPLX { get; set; }
        /// <summary>Số giấy tờ khác</summary>
        public string OtherId { get; set; }
        /// <summary>ID mã quận/ huyện</summary>
        public string RegionID { get; set; }
        /// <summary>ID mã tỉnh/thành phố</summary>
        public string ParentID { get; set; }
        /// <summary>ID phường/ xã</summary>
        public string WardID { get; set; }

        /// <summary>Thu nhập</summary>
        public string Income { get; set; }

        /// <summary>Tình trạng hôn nhân</summary>
        public string Married { get; set; }
        /// <summary>Số con</summary>
        public string Child { get; set; }
        /// <summary>ID phòng giao dịch</summary>
        public string ShopCode { get; set; }
        /// <summary>ID Tỉnh/thành phố nơi ở thường trú</summary>
        public string HouseholdParentID { get; set; }
        /// <summary>ID quận/huyện nơi ở thường trú</summary>
        public string HouseholdRegionID { get; set; }
        /// <summary>Nơi ở thường trú</summary>
        public string HouseholdAddress { get; set; }
        /// <summary>ID  quận/huyện nơi ở hiện tại</summary>
        public string CurrentAddressRegionID { get; set; }
        /// <summary>ID  Tỉnh/thành nơi ở hiện tại</summary>
        public string CurrentAddressParentID { get; set; }

        /// <summary>Nơ ở hiện tại</summary>
        public string CurrentAddress { get; set; }

        public string Facebook { get; set; }
        public string Zalo { get; set; }
        /// <summary>Tình trạng nhà ở: Ở nhà riêng hay thuê trọ</summary>
        public string StayType { get; set; }
        public Nullable<int> StayShared { get; set; }
        public Nullable<int> StayTimeType { get; set; }
        /// <summary>Thời gian cư trú tại nơi ở hiện tại</summary>
        public string StayTime { get; set; }

        /// <summary>Loại hình công việc: Làm việc công ty hay Lao động tự do</summary>
        public string WorkType { get; set; }

        /// <summary>Tên công ty đang làm</summary>
        public string WorkCompanyName { get; set; }
        /// <summary>Số điện thoại công ty đang làm</summary>
        public string WorkCompanyPhone { get; set; }
        /// <summary>Mức lương</summary>
        public Nullable<decimal> Salary { get; set; }
        /// <summary>Loại lương</summary>
        public string SalaryType { get; set; }

        /// <summary>Sos điện thoại vợ/chồng</summary>
        public string MarriedPhone { get; set; }
        /// <summary>Nơ làm việc của vợ/chồng</summary>
        public string MarriedWork { get; set; }
        /// <summary>Tên người thân 1</summary>
        public string RelativesName1 { get; set; }
        /// <summary>Số điện thoại người thân</summary>
        public string RelativesPhone1 { get; set; }
        /// <summary>Tên người thân 2</summary>
        public string RelativesName2 { get; set; }
        /// <summary>Số điện thoại người thân 2</summary>
        public string RelativesPhone2 { get; set; }
        /// <summary>Tên hàng xóm 1</summary>
        public string NeighborName1 { get; set; }
        /// <summary>Tên hàng xóm 2</summary>
        public string NeighborName2 { get; set; }
        /// <summary>Tên bạn thân 1</summary>
        public string FriendName { get; set; }
        /// <summary>Số điện thoại bạn thân</summary>
        public string FriendPhone { get; set; }
        /// <summary>Nơi làm việc</summary>
        public string WorkCompanyAddress { get; set; }
        /// <summary>Số thời gian làm việc</summary>
        public string WorkTimeAtCompany { get; set; }
        /// <summary>Ví trí công tác</summary>
        public string Position { get; set; }
        /// <summary>Số giấy tờ người liên quan (vợ hoặc chồng)</summary>
        public string RelativesIdentityID { get; set; }
        /// <summary>Ngày cấp giấy tờ người liên quan</summary>
        public long? RelativesIdentityDate { get; set; }
        /// <summary>Nơi cấp giấy tờ người liên quan</summary>
        public string RelativesIdentityPlace { get; set; }
        /// <summary>Ngày sinh người liên quan</summary>
        public Nullable<System.DateTime> RelativesDoB { get; set; }
        /// <summary>Nơi ở thường trú người liên quan</summary>
        public string RelativesHouseHoldAddress { get; set; }
        /// <summary>Nơi ở hiện tại người liên quan</summary>
        public string RelativesCurrentAddress { get; set; }
        /// <summary>Tên người liên quan (vợ hoặc chồng)</summary>
        public string RelativesName { get; set; }
        /// <summary>Tên công ty của liên quan (vợ hoặc chồng)</summary>
        public string RelativesCompanyName { get; set; }
        /// <summary>Số điện thoại công ty của liên quan (vợ hoặc chồng)</summary>
        public string RelativesCompanyPhone { get; set; }
        /// <summary>Địa chỉ công ty của liên quan (vợ hoặc chồng)</summary>
        public string RelativesCompanyAddress { get; set; }
        /// <summary>Chức vụ của liên quan (vợ hoặc chồng)</summary>
        public string RelativesPosition { get; set; }
        /// <summary>Thời gian làm việc ở công ty của liên quan (vợ hoặc chồng)</summary>
        public Nullable<int> RelativesWorkTimeAtCompany { get; set; }
        /// <summary>Lương hàng tháng của liên quan (vợ hoặc chồng)</summary>
        public Nullable<decimal> RelativesSalary { get; set; }
        /// <summary>Nhận lương qua tiền mặt hay chuyển khoản của liên quan (vợ hoặc chồng)</summary>
        public string RelativesSalaryType { get; set; }
        /// <summary>Loại hồ sơ: KT1, KT2, KT3,...</summary>
        public string PaperType { get; set; }
        /// <summary>Ghi chú Loại hồ sơ</summary>
        public string PaperTypeNote { get; set; }
        /// <summary>Nghề nghiệp (Mục thông tin nghề nghiệp)</summary>
        public string WorkName { get; set; }
        /// <summary>Loại quan hệ của người thân 1</summary>
        public string RelativesType1 { get; set; }
        /// <summary>Loại quan hệ của người thân 2</summary>
        public string RelativesType2 { get; set; }
        /// <summary>Ghi chú Loại quan hệ của người thân 1</summary>
        public string RelativesTypeNote1 { get; set; }
        /// <summary>Ghi chú Loại quan hệ của người thân 1</summary>
        public string RelativesTypeNote2 { get; set; }
        /// <summary>Địa chỉ thường chú của thân nhân</summary>
        public string HouseholdWardID { get; set; }
        /// <summary>Địa chỉ hiện tại của thân nhân</summary>
        public string CurrentAddressWardID { get; set; }
        public string POR { get; set; }
        /// <summary>Ngày trả lương</summary>
        public Nullable<int> PayrollDate { get; set; }
        /// <summary>Ngày sao kê</summary>
        public Nullable<int> SettlementDate { get; set; }
        /// <summary>Kỳ ân hạn</summary>
        public Nullable<int> GracePeriod { get; set; }
        /// <summary>Điểm tín dụng</summary>
        public string Customer_Score { get; set; }
        /// <summary>ID tỉnh /thành phố công ty</summary>
        public string CompanyParentID { get; set; }
        /// <summary>ID quận/huyện công ty</summary>
        public string CompanyRegionID { get; set; }
        /// <summary>ID phường/xã công ty</summary>
        public string CompanyWardID { get; set; }
        /// <summary>Giấy tờ cấp phép/ chứng thực</summary>
        public string DocumentVerification { get; set; }
        /// <summary>Thông tin ngành nghề (Mục thông tin nghề nghiệp)</summary>
        public string CareerType { get; set; }
        /// <summary>Kinh độ/Vĩ độ nơi ở</summary>
        public string LongLat { get; set; }
        /// <summary>Khoảng cách so với PGD</summary>
        public string Range { get; set; }
        /// <summary>Lý do không hoàn thành</summary>
        public string Reason { get; set; }
        /// <summary>Loại lý do</summary>
        public string FailType { get; set; }
        /// <summary>Mô tả lý do</summary>
        public string Note { get; set; }
        /// <summary>Mô tả chi tiết lý do</summary>
        public string ReasonNote { get; set; }
        /// <summary>Mã CIF</summary>
        public string CIFCODE { get; set; }
        /// <summary>ID công ty</summary>
        public Nullable<int> CompanyID { get; set; }
        /// <summary>Loại khách hàng: 1:Cá nhân/2:Doanh nghiệp/3:Đầu tư</summary>
        public string ClientType { get; set; }
        /// <summary>Loại khách hàng mới: Khách hàng của công ty (01) hay khách hàng tự khai thác (02)</summary>
        public string TypeNew { get; set; }
        /// <summary>Chưa sử dụng</summary>
        public string CIFCODE2 { get; set; }
        /// <summary>Số đăng ký kinh doanh</summary>
        public List<Company> Companies { get; set; }
        public List<IdentifierInfor> IdentifierInfors { get; set; }
        public bool? isLending { get; set; }
    }
    public class IdentifierInfor
    {
        public string IdNumber { get; set; }
        public long? IdDate { get; set; }
        public string IdType { get; set; }
        public string IdPlace { get; set; }
        public List<CustomerFileInforModel> CustomerFileInfors { get; set; }
    }
    public partial class CustomerFileInforModel
    {
        public string? FolderCode { get; set; }
        public string? Name { get; set; }
        /// <summary>Đường dẫn 1</summary>
        public string Path { get; set; }
        /// <summary>Đường dẫn 2</summary>
        public string Path2 { get; set; }
        /// <summary>Mô tả</summary>
        public string Description { get; set; }
    }
    public class Gender
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
