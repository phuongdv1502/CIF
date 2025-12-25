using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CIFService.Common.Utils
{
    public static class EnumHelper
    {
        #region Public Method

        // This extension method is broken out so you can use a similar pattern with 
        // other MetaData elements in the future. This is your base method for each.
        //In short this is generic method to get any type of attribute.
        public static T GetAttribute<T>(this Enum value) where T : Attribute
        {
            var type = value.GetType();
            var memberInfo = type.GetMember(value.ToString());
            if(memberInfo.Length > 0)
            {
                var attributes = memberInfo[0].GetCustomAttributes(typeof(T), false);
                return attributes.Length > 0 ? (T)attributes[0] : null;
            }
            return null;
        }

        // This method creates a specific call to the above method, requesting the
        // Display MetaData attribute.
        //e.g. [Display(Name = "Sunday")]
        public static string ToDisplayName(this Enum value)
        {
            var attribute = value.GetAttribute<DisplayAttribute>();
            return attribute == null ? value.ToString() : attribute.Name;
        }

        // This method creates a specific call to the above method, requesting the
        // Description MetaData attribute.
        //e.g. [Description("Day of week. Sunday")]
        public static string ToDescription(this Enum value)
        {
            var attribute = value.GetAttribute<DescriptionAttribute>();
            return attribute == null ? value.ToString() : attribute.Description;
        }

        #endregion
        public enum EStatus
        {
            /// <summary>
            /// Tất cả
            /// </summary>
            All = -2,

            /// <summary>
            /// Xóa
            /// </summary>
            Deleted = -1,

            /// <summary>
            /// Ngừng hoạt động
            /// </summary>
            Deactivated = 0,

            /// <summary>
            /// Hoạt động
            /// </summary>
            ///
            Activated = 1,
        }

        public enum EFolderPawnImage
        {
            [Description(Code = "15", Description = "Ảnh chân dung khách hàng")]
            Selfie = 15,
            [Description(Code = "16", Description = "CMND")]
            CardID = 16,
            [Description(Code = "17", Description = "CCCD")]
            CitizenID = 17,

            [Description(Code = "166", Description = "CMND nhân thân mặt trước")]
            FrontCardID_Business = 18,
            [Description(Code = "167", Description = "CMND nhân thân mặt sau")]
            BacksideCardID_Business = 19,
            [Description(Code = "168", Description = "CCCD nhân thân mặt trước")]
            FrontCitizenID_Business = 20,
            [Description(Code = "169", Description = "CCCD nhân thân mặt sau")]
            BacksideCitizenID_Business = 21,

            [Description(Code = "170", Description = "CMND Người đại diện mặt trước")]
            FrontCardID_Representative = 22,
            [Description(Code = "171", Description = "CMND Người đại diện mặt sau")]
            BacksideCardID_Representative = 23,
            [Description(Code = "172", Description = "CCCD Người đại diện mặt sau")]
            FrontCitizenID_Representative = 24,
            [Description(Code = "173", Description = "CCCD Người đại diện mặt sau")]
            BacksideCitizenID_Representative = 25,

            [Description(Code = "174", Description = "CMND mặt trước")]
            FrontCardID = 26,
            [Description(Code = "175", Description = "CMND mặt sau")]
            BacksideCardID = 27,
            [Description(Code = "176", Description = "CCCD mặt sau")]
            FrontCitizenID = 28,
            [Description(Code = "177", Description = "CCCD mặt sau")]
            BacksideCitizenID = 29,

            [Description(Code = "178", Description = "CMND mặt trước")]
            FrontCardID_CitizenID = 30,
            [Description(Code = "179", Description = "CMND mặt sau")]
            BacksideCardID_CitizenID = 31,

            [Description(Code = "05", Description = "Nhân thân khác")]
            OtherID = 32,

            [Description(Code = "22", Description = "Hộ chiếu - KHCN")]
            Passport_KHCN = 33,

            [Description(Code = "122", Description = "Hộ chiếu - KHDN")]
            Passport_KHDN = 34,

            [Description(Code = "23", Description = "GPLX - KHCN")]
            GPLX_KHCN = 35,

            [Description(Code = "123", Description = "GPLX - KHDN")]
            GPLX_KHDN = 36,
        }
        public enum EIDType
        {
            [Description(Code = "CMND", Description = "CMND")]
            CMND = 1,

            [Description(Code = "CCCD", Description = "CCCD")]
            CCCD = 2,

            [Description(Code = "GPLX", Description = "GPLX")]
            GPLX = 3,

            [Description(Code = "PASSPORT", Description = "PASSPORT")]
            PASSPORT = 4,

            [Description(Code = "DKKD", Description = "DKKD")]
            DKKD = 5,

            [Description(Code = "OTHERS", Description = "OTHERS")]
            OTHERS = 6,
        }
        public enum ECustomerType
        {
            [Description(Code = "01", Description = "Cá nhân")]
            Personal = 1,

            [Description(Code = "02", Description = "Doanh nghiệp")]
            Business = 2,
        }
        public enum ERequestSystem
        {
            [Description(Code = "LOS", Description = "Hệ thống LOS")]
            Los = 1,

            [Description(Code = "BH", Description = "Hệ thống bảo hiểm")]
            Insurrance = 2,

            [Description(Code = "UI-CIF", Description = "UI của CIF")]
            UICif = 3,
        }
    }
}
