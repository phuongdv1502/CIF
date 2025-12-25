namespace CIFService.Common.Response
{
    //These message will be used to match the language used in angularjs translate.
    public static class ConstantResponseMessage
    {
        public static readonly string SUCCESS = "SUCCESS";
        public static readonly string RECORD_ADDED = "RECORD_ADDED";
        public static readonly string RECORD_ADDED_FAIL = "RECORD_ADDED_FAIL";
        public static readonly string RECORD_UPDATED = "RECORD_UPDATED";
        public static readonly string RECORD_UPDATED_FAIL = "RECORD_UPDATED_FAIL";
        public static readonly string RECORD_CANCELLED = "RECORD_CANCELLED";
        public static readonly string RECORD_REMOVED = "RECORD_REMOVED";
        public static readonly string RECORD_REMOVED_FAIL = "RECORD_REMOVED_FAIL";
        public static readonly string RECORD_COPY_TO = "RECORD_COPY_TO";
        public static readonly string RECORD_COPY_TO_FAIL = "RECORD_COPY_TO_FAIL";
        public static readonly string RECORD_APPROVED = "RECORD_APPROVED";
        public static readonly string RECORD_APPROVED_FAIL = "RECORD_APPROVER_FAIL";
        public static readonly string RECORD_REJECTED = "RECORD_REJECTED";

        public static readonly string EMAIL_NOT_EXISTING_DOMAIN = "EMAIL_NOT_EXISTING_DOMAIN";
        public static readonly string RECORD_NOT_ALLOW_REMOVE = "RECORD_NOT_ALLOW_REMOVE"; //has constraign record
        public static readonly string MSG_ACTIVE_DEACTIVE_FAIL = "MSG_ACTIVE_DEACTIVE_FAIL";
        public static readonly string MSG_CHANGE_STATUS_FAIL = "MSG_CHANGE_STATUS_FAIL";

        public static readonly string INTERNAL_SERVER_ERROR = "INTERNAL_SERVER_ERROR";
        public static readonly string DUPLICATED_RECORD = "DUPLICATED_RECORD";
        public static readonly string INVALID_INPUT = "INVALID_INPUT";
        public static readonly string RECORD_NOT_FOUND = "MSG_RECORD_NOT_FOUND";
        public static readonly string RECORD_ALREADY_EXISTS = "RECORD_ALREADY_EXISTS";
        public static readonly string NOT_PERMISSION = "NOT_PERMISSION";
        public static readonly string NOT_OBJECT_NO = "NOT_OBJECT_NO";


        public static readonly string MSG_INVALID_INPUT = "There are some field not input correctly!";
        public static readonly string MSG_RECORD_ADDED = "Record added successfully!";
        public static readonly string MSG_RECORD_ADDED_FAIL = "Record added fail!";
        public static readonly string MSG_RECORD_UPLOAD_FAIL = "Record upload fail!";
        public static readonly string MSG_RECORD_UPLOADED = "Record upload successfully!";
        public static readonly string MSG_RECORD_UPDATED = "Record updated successfully!";
        public static readonly string MSG_RECORD_UPDATED_FAIL = "Record updated fail!";
        public static readonly string MSG_DUPLICATED_RECORD = "Ops, Record exists!";
        public static readonly string MSG_RECORD_NOT_ALLOW_REMOVE = "Record unable to delete, please try another record.";
        public static readonly string MSG_RECORD_REMOVED = "Record removed successfully.";
        public static readonly string MSG_RECORD_REMOVED_FAIL = "There is a error when delete, Please try again or confirm with Admin.";

        public static readonly string MSG_INDIVIDUAL = "Thông tin Khách Hàng đang thừa công ty nên không thể cập nhật vào hệ thống. Vui lòng kiểm tra lại!!!";
        public static readonly string MSG_COMPANY = "Thông tin Khách Hàng đang thiếu thông tin về Doanh Nghiệp nên không thể cập nhật vào hệ thống. Vui lòng kiểm tra lại!!!";
        public static readonly string MSG_COMPANY_INVALID = "Không tồn tại công ty. Vui lòng kiểm tra lại!!!";
        public static readonly string MSG_COMPANY_INVALID_2 = "Đã tồn tại công ty. Vui lòng kiểm tra lại!!!";
        public static readonly string MSG_EXIST_BANK = "Tài khoản VPB định danh này đã tồn tại!";
        public static readonly string MSG_EXIST_IDENTIFY = "Mã định danh này đã tồn tại!";
        public static readonly string MSG_DUPLICATE_PHONE = "Danh sách số điện thoại khách hàng không được trùng nhau. Vui lòng kiểm tra lại!";
        public const string MSG_PROFILE_NOTFOUND = "Thiếu thông tin khách hàng. Vui lòng kiểm tra lại";
        public static readonly string MSG_CIFCODE_NOTFOUND = "Thiếu thông tin mã khách hàng CIFCODE";
        public static readonly string MSG_INPUT_NOTFOUND = "Thiếu thông tin đầu vào!";
        public static readonly string MSG_SOURCE_INVALID = "Không được phép tạo/cập nhật CIF từ nguồn này!";
    }

    //TODO
    public static class ConstantResponseCode
    {
        public const int SUCCESS = 200;

        public static readonly int INTERNAL_SERVER_ERROR = 500;
        public static readonly int NOT_PERMISSION = 401;

        public static readonly int DUPLICATED_RECORD = 900;
        public static readonly int INVALID_INPUT = 901;
        public static readonly int RECORD_NOT_FOUND = 902;
        public static readonly int RECORD_ALREADY_EXISTS = 903;
        public static readonly int NOT_OBJECT_NO = 904;
        public static readonly int RECORD_ADDED_FAIL = 905;
        public static readonly int RECORD_UPDATED_FAIL = 906;
        public static readonly int RECORD_REMOVED_FAIL = 907;
        public static readonly int RECORD_COPY_TO_FAIL = 908;
        public static readonly int RECORD_APPROVED_FAIL = 909;
        public static readonly int ACTIVE_DEACTIVE_FAIL = 910;
        public static readonly int CHANGE_STATUS_FAIL = 911;
        public static readonly int RECORD_NOT_ALLOW_REMOVE = 912; //has constraign record
        public static readonly int SOURCE_INVALID = 913;

    }

}
