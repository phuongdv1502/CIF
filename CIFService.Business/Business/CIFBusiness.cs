using CIFService.Business.IBusiness;
using CIFService.Entities;
using CIFService.Entities.Models;
using CIFService.Entities.Models.Request;
using CIFService.Entities.Models.Response;
using CIFService.Repositories.Repository;
using CIFService.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using CIFService.Common.Utils;
using CIFService.Common.Response;
using System.Threading.Tasks;
using static CIFService.Common.Utils.EnumHelper;
using System.Text.RegularExpressions;
using System.Data.Entity;
using Newtonsoft.Json;
using System.Globalization;
using AutoMapper;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.SqlServer;

namespace CIFService.Business.Business
{
    public class CIFBusiness : ICIFBusiness
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILOSBusiness _lOSBusiness;
        private readonly CIFServiceDbContext _context;
        private readonly IMapper _mapper;
        public CIFBusiness(IUnitOfWork unitOfWork, ILOSBusiness lOSBusiness, CIFServiceDbContext context, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _lOSBusiness = lOSBusiness;
            _context = context;
            _mapper = mapper;
        }

        public CustomerProfileUpdateOrCreateResponse Add(CIFRequest item)
        {
            if (item == null || item.profile == null)
            {
                throw new HttpStatusException(ConstantResponseMessage.MSG_PROFILE_NOTFOUND, ConstantResponseCode.INVALID_INPUT);
            }
            // Validate input data
            ValidateInputData(item);
            var updateOrCreateResponse = new CustomerProfileUpdateOrCreateResponse();
            string cifCode = string.Empty;
            string clientType = string.Empty;
            int companyId = 0;
            updateOrCreateResponse.CompanyId = companyId;
            // Validate format data
            var isvalid = false;
            var mess = ValidateInputUpdateOrCreate(ref isvalid, item);
            if (isvalid)
            {
                throw new HttpStatusException(mess, ConstantResponseCode.INVALID_INPUT);
            }
            // Validate Cmnd
            if (!string.IsNullOrEmpty(item.profile.CMND))
            {
                ValidateIdentifier(null, item.profile.CMND, null, item.profile.ClientType);
            }
            // Validate CCCD
            if (!string.IsNullOrEmpty(item.profile.IDNumber))
            {
                ValidateIdentifier(null, item.profile.IDNumber, null, item.profile.ClientType);
            }
            // Validate Passport
            if (!string.IsNullOrEmpty(item.profile.Passport))
            {
                ValidateIdentifier(null, item.profile.Passport, null, item.profile.ClientType);
            }
            // Validate GPLX
            if (!string.IsNullOrEmpty(item.profile.GPLX))
            {
                ValidateIdentifier(null, item.profile.GPLX, null, item.profile.ClientType);
            }
            // Validate Other
            if (!string.IsNullOrEmpty(item.profile.OtherId))
            {
                ValidateIdentifier(null, item.profile.OtherId, null, item.profile.ClientType);
            }

            // Validate phone
            if (!string.IsNullOrEmpty(item.profile.PrimaryPhone))
            {
                ValidatePhone(item.profile.PrimaryPhone, item.profile.SubPhone, null, item.profile.ClientType, item.profile.MarriedPhone);
            }
            // Insert
            using (var transaction = _unitOfWork.BeginTransaction())
            {
                try
                {
                    if (item != null)
                    {
                        int customerId = 0;
                        //Customer Company add
                        if (item.companies != null && item.companies.Count > 0)
                        {
                            Company company = item.companies[0];
                            var isCompany = _unitOfWork.GetRepository<Company>()
                                            .Query(c => c.Name == company.Name && c.IdentityCode == company.IdentityCode)
                                            .FirstOrDefault();
                            if (isCompany == null)
                            {
                                company.ID = 0;
                                company.Created = DateTime.Now;
                                company.CreatedUser = item.CashierCode;
                                var ret = _unitOfWork.GetRepository<Company>().Add(company);
                                _unitOfWork.Complete();
                                companyId = ret.ID;
                            }
                            else
                            {
                                throw new HttpStatusException(ConstantResponseMessage.MSG_COMPANY_INVALID_2, ConstantResponseCode.INVALID_INPUT);
                            }
                        }

                        //Customer info  add
                        if (item.profile != null)
                        {
                            var profile = item.profile;
                            if (companyId > 0)
                            {
                                profile.CompanyID = companyId;
                                profile.ClientType = ECustomerType.Business.GetCode();//Doanh nghiệp
                            }
                            else
                            {
                                profile.ClientType = ECustomerType.Personal.GetCode();//Cá nhân
                            }
                            profile.CIFCODE = Utils.GenCifCode(profile.Created?.Year + "");
                            profile.Created = DateTime.Now;
                            cifCode = profile.CIFCODE;
                            profile.Status = (int)EStatus.Activated;
                            profile.Created = DateTime.Now;
                            //profile.CreatedBy = item.CashierCode;
                            var entityProfile = _mapper.Map<CustomerProfile>(profile);
                            entityProfile.Phone = (!string.IsNullOrEmpty(profile.PrimaryPhone) ? profile.PrimaryPhone.Trim() : "") + ";" + (!string.IsNullOrEmpty(profile.SubPhone) ? profile.SubPhone.Trim() : "");
                            var ret = _unitOfWork.GetRepository<CustomerProfile>().Add(entityProfile);
                            _unitOfWork.Complete();

                            // Thực hiện insert data vào bảng giấy tờ định danh
                            var customerIdentifier = new CustomerIdentifier();
                            if (profile.ClientType == ECustomerType.Personal.GetCode())
                            {
                                // CCCD
                                if (!string.IsNullOrEmpty(profile.IDNumber))
                                {
                                    InsertCustomerIdentifier(item, EIDType.CCCD.GetCode(), profile.IDNumber, ret.ID);
                                }
                                // CMND
                                if (!string.IsNullOrEmpty(profile.CMND))
                                {
                                    InsertCustomerIdentifier(item, EIDType.CMND.GetCode(), profile.CMND, ret.ID);
                                }
                                // GPLX
                                if (!string.IsNullOrEmpty(profile.GPLX))
                                {
                                    InsertCustomerIdentifier(item, EIDType.GPLX.GetCode(), profile.GPLX, ret.ID);
                                }
                                // PASSPORT
                                if (!string.IsNullOrEmpty(profile.Passport))
                                {
                                    InsertCustomerIdentifier(item, EIDType.PASSPORT.GetCode(), profile.Passport, ret.ID);
                                }
                                // OTHERS
                                if (!string.IsNullOrEmpty(profile.OtherId))
                                {
                                    InsertCustomerIdentifier(item, EIDType.OTHERS.GetCode(), profile.OtherId, ret.ID);
                                }

                                // Thêm data bảng CustomerPhone
                                if (!string.IsNullOrEmpty(item.profile.PrimaryPhone))
                                {
                                    // thêm số chính
                                    var customerPhonePrimary = new CustomerPhone()
                                    {
                                        CustomerID = ret.ID,
                                        CreatedUser = item.CashierCode,
                                        Created = DateTime.Now,
                                        Status = (int)EStatus.Activated,
                                        PhoneNumber = item.profile.PrimaryPhone,
                                        IsPrimary = 1
                                    };
                                    _unitOfWork.GetRepository<CustomerPhone>().Add(customerPhonePrimary);
                                    _unitOfWork.Complete();
                                }
                                if (!string.IsNullOrEmpty(item.profile.SubPhone))
                                {
                                    // Thêm số phụ
                                    var phoneSubArrReq = item.profile.SubPhone.Split(';').Where(c => c != null && c != "").ToArray();
                                    var lstPhoneAdd = new List<string>();
                                    for (int i = 0; i < phoneSubArrReq.Length; i++)
                                    {
                                        if (!string.IsNullOrEmpty(phoneSubArrReq[i]))
                                        {
                                            var exist = lstPhoneAdd.Any(x => x == phoneSubArrReq[i]);
                                            if (!exist)
                                            {
                                                var customerPhonePrimary = new CustomerPhone()
                                                {
                                                    CustomerID = ret.ID,
                                                    CreatedUser = item.CashierCode,
                                                    Created = DateTime.Now,
                                                    Status = (int)EStatus.Activated,
                                                    PhoneNumber = phoneSubArrReq[i],
                                                    IsPrimary = 0
                                                };
                                                _unitOfWork.GetRepository<CustomerPhone>().Add(customerPhonePrimary);
                                                _unitOfWork.Complete();

                                                lstPhoneAdd.Add(phoneSubArrReq[i]);
                                            }

                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (item.companies != null && item.companies.Count > 0)
                                {
                                    if (!string.IsNullOrEmpty(item.companies[0].IdentityCode))
                                    {
                                        InsertCustomerIdentifier(item, EIDType.DKKD.GetCode(), item.companies[0].IdentityCode, ret.ID);
                                    }
                                }
                            }
                            _unitOfWork.Complete();
                            customerId = ret.ID;
                            clientType = profile.ClientType;

                        }

                        //Customer banks add
                        if (item.banks != null && item.banks.Count > 0)
                        {
                            foreach (var bank in item.banks)
                            {
                                bank.CustomerID = customerId;
                                bank.Created = DateTime.Now;
                                bank.CreatedUser = item.CashierCode;
                                var ret = _unitOfWork.GetRepository<CustomerBank>().Add(bank);
                            }
                            _unitOfWork.Complete();
                        }

                        //Customer files add
                        if (item.files != null && item.files.Count > 0)
                        {
                            foreach (var file in item.files)
                            {
                                file.CustomerID = customerId;
                                file.Created = DateTime.Now;
                                file.CreatedUser = item.CashierCode;
                                var ret = _unitOfWork.GetRepository<CustomerFile>().Add(file);
                            }
                            _unitOfWork.Complete();
                        }
                        updateOrCreateResponse.CIFCODE = cifCode;
                        updateOrCreateResponse.CompanyId = companyId;
                        updateOrCreateResponse.Action = "INSERT";
                        transaction.Commit();
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw ex;
                }
            }
            return updateOrCreateResponse;
        }

        public CustomerProfileUpdateOrCreateResponse Update(CIFRequest item)
        {
            if (item == null || item.profile == null)
            {
                throw new HttpStatusException(ConstantResponseMessage.MSG_PROFILE_NOTFOUND, ConstantResponseCode.INVALID_INPUT);
            }
            // Validate input data
            ValidateInputData(item);
            var updateOrCreateResponse = new CustomerProfileUpdateOrCreateResponse();
            string clientType = string.Empty;
            int companyId = 0;
            updateOrCreateResponse.CompanyId = companyId;
            if (!string.IsNullOrEmpty(item.profile.CIFCODE))
            {
                var customerProfile = _unitOfWork.GetRepository<CustomerProfile>().Query(x => x.CIFCODE == item.profile.CIFCODE && x.Status == (int)EStatus.Activated && x.ClientType == item.profile.ClientType).FirstOrDefault();
                // Validate CifCode
                if (customerProfile == null)
                {
                    throw new HttpStatusException("Không tồn tại khách hàng này trên hệ thống CIF. Vui lòng kiểm tra lại !", ConstantResponseCode.RECORD_NOT_FOUND);
                }

                // Chỉ cho phép Update key định danh (Họ tên + ngày sinh, ID + Type, Primary Phone) từ UI CIF
                if (item.profile.RequestSystem != ERequestSystem.UICif.GetCode())
                {
                    if ((!string.IsNullOrEmpty(customerProfile.Name) && !string.IsNullOrEmpty(item.profile.Name) && item.profile.Name.Trim().ToLower() != customerProfile.Name.Trim().ToLower())
                            || (item.profile.Birthday != null && customerProfile.Birthday != null && item.profile.Birthday != customerProfile.Birthday))
                    {
                        var jsonObject = new ResultBase()
                        {
                            CifCode = new List<string>(),
                            Message = "Không cho phép cập nhật Họ tên và ngày sinh. Vui lòng kiểm tra lại",
                            Code = ConstantResponseCode.INVALID_INPUT
                        };
                        jsonObject.CifCode.Add(item.profile.CIFCODE);

                        throw new HttpStatusException(JsonConvert.SerializeObject(jsonObject), ConstantResponseCode.INVALID_INPUT);
                    }
                    if ((!string.IsNullOrEmpty(item.profile.CMND) && !string.IsNullOrEmpty(customerProfile.CMND)
                        && item.profile.CMND.Trim().ToLower() != customerProfile.CMND.Trim().ToLower() && customerProfile.CMND.Trim().Length == item.profile.CMND.Trim().Length)
                        || (!string.IsNullOrEmpty(item.profile.IDNumber) && !string.IsNullOrEmpty(customerProfile.IDNumber)
                        && item.profile.IDNumber.Trim().ToLower() != customerProfile.IDNumber.Trim().ToLower() && customerProfile.IDNumber.Trim().Length == item.profile.IDNumber.Trim().Length)
                        || (!string.IsNullOrEmpty(item.profile.Passport) && !string.IsNullOrEmpty(customerProfile.Passport)
                        && item.profile.Passport.Trim().ToLower() != customerProfile.Passport.Trim().ToLower() && customerProfile.Passport.Trim().Length == item.profile.Passport.Trim().Length)
                        || (!string.IsNullOrEmpty(item.profile.GPLX) && !string.IsNullOrEmpty(customerProfile.GPLX)
                        && item.profile.GPLX.Trim().ToLower() != customerProfile.GPLX.Trim().ToLower() && customerProfile.GPLX.Trim().Length == item.profile.GPLX.Trim().Length)
                        || (!string.IsNullOrEmpty(item.profile.OtherId) && !string.IsNullOrEmpty(customerProfile.OtherId)
                        && item.profile.OtherId.Trim().ToLower() != customerProfile.OtherId.ToLower() && customerProfile.OtherId.Trim().Length == item.profile.OtherId.Trim().Length))
                    {
                        var jsonObject = new ResultBase()
                        {
                            CifCode = new List<string>(),
                            Message = "Không cho phép cập nhật số giấy tờ định danh. Vui lòng kiểm tra lại",
                            Code = ConstantResponseCode.INVALID_INPUT
                        };
                        jsonObject.CifCode.Add(item.profile.CIFCODE);

                        throw new HttpStatusException(JsonConvert.SerializeObject(jsonObject), ConstantResponseCode.INVALID_INPUT);
                    }
                    if (!string.IsNullOrEmpty(item.profile.PrimaryPhone) && !string.IsNullOrEmpty(customerProfile.Phone))
                    {
                        string[] splitPhone = customerProfile.Phone.Trim().Split(";");
                        if (splitPhone.Any() && !string.IsNullOrEmpty(splitPhone[0].Trim()) && item.profile.PrimaryPhone.Trim() != splitPhone[0].Trim())
                        {
                            var jsonObject = new ResultBase()
                            {
                                Code = ConstantResponseCode.INVALID_INPUT,
                                Message = "Không cho phép cập nhật số điện thoại chính của KH. Vui lòng kiểm tra lại",
                                CifCode = new List<string>()
                            };
                            jsonObject.CifCode.Add(item.profile.CIFCODE);

                            throw new HttpStatusException(JsonConvert.SerializeObject(jsonObject), ConstantResponseCode.INVALID_INPUT);
                        }
                    }
                    if (string.IsNullOrEmpty(item.profile.PrimaryPhone) && !string.IsNullOrEmpty(customerProfile.Phone))
                    {
                        string[] splitPhone = customerProfile.Phone.Trim().Split(";");
                        if (splitPhone.Any() && !string.IsNullOrEmpty(splitPhone[0]))
                        {
                            var jsonObject = new ResultBase()
                            {
                                Code = ConstantResponseCode.INVALID_INPUT,
                                Message = "Không cho phép cập nhật số điện thoại chính của KH. Vui lòng kiểm tra lại",
                                CifCode = new List<string>()
                            };
                            jsonObject.CifCode.Add(customerProfile.CIFCODE);

                            throw new HttpStatusException(JsonConvert.SerializeObject(jsonObject), ConstantResponseCode.INVALID_INPUT);
                        }

                    }
                }

                // Validate Cmnd
                if (!string.IsNullOrEmpty(item.profile.CMND))
                {
                    ValidateIdentifier(EIDType.CMND.GetCode(), item.profile.CMND, customerProfile.ID, item.profile.ClientType);
                }
                // Validate CCCD
                if (!string.IsNullOrEmpty(item.profile.IDNumber))
                {
                    ValidateIdentifier(EIDType.CCCD.GetCode(), item.profile.IDNumber, customerProfile.ID, item.profile.ClientType);
                }
                // Validate Passport
                if (!string.IsNullOrEmpty(item.profile.Passport))
                {
                    ValidateIdentifier(EIDType.PASSPORT.GetCode(), item.profile.Passport, customerProfile.ID, item.profile.ClientType);
                }
                // Validate GPLX
                if (!string.IsNullOrEmpty(item.profile.GPLX))
                {
                    ValidateIdentifier(EIDType.GPLX.GetCode(), item.profile.GPLX, customerProfile.ID, item.profile.ClientType);
                }
                // Validate Other
                if (!string.IsNullOrEmpty(item.profile.OtherId))
                {
                    ValidateIdentifier(EIDType.OTHERS.GetCode(), item.profile.OtherId, customerProfile.ID, item.profile.ClientType);
                }

                // Validate phone
                if (!string.IsNullOrEmpty(item.profile.PrimaryPhone) && item.profile.RequestSystem != ERequestSystem.Insurrance.GetCode())
                {
                    ValidatePhone(item.profile.PrimaryPhone, item.profile.SubPhone, customerProfile.ID, item.profile.ClientType, item.profile.MarriedPhone);
                }
                using (var transaction = _unitOfWork.BeginTransaction())
                {
                    try
                    {
                        // Update CIF
                        int customerId = 0;
                        //Customer Company UpdateOrCreate
                        if (item.companies != null && item.companies.Count > 0 && item.profile.ClientType == ECustomerType.Business.GetCode())
                        {
                            Company company = item.companies[0];
                            // Validate DKKD
                            if (!string.IsNullOrEmpty(company.IdentityCode))
                            {
                                var idType = EIDType.DKKD.GetCode();
                                var isCustomerIdentifier = _unitOfWork.GetRepository<CustomerIdentifier>().Query(c => (c.IDNumber == company.IdentityCode.Trim())
                                                                                                                            && c.Status == (int)EStatus.Activated
                                                                                                                            && c.IDType == idType
                                                                                                                            && c.CustomerID != customerProfile.ID).FirstOrDefault();
                                if (isCustomerIdentifier != null)
                                {
                                    var isProfileCccd = _unitOfWork.GetRepository<CustomerProfile>().Query(c => c.ID == isCustomerIdentifier.CustomerID).FirstOrDefault();

                                    string message = "Số đăng ký kinh doanh: " + company.IdentityCode + " bị trùng với Khách Hàng: " + isProfileCccd.Name + ", Mã Khách Hàng: " + isProfileCccd.CIFCODE + ". Vui lòng kiểm tra lại!!!";
                                    throw new HttpStatusException(message, ConstantResponseCode.INVALID_INPUT);
                                }
                            }
                            var isCompany = _unitOfWork.GetRepository<Company>()
                                            .Query(c => c.Name.Trim() == company.Name.Trim() && c.IdentityCode.Trim() == company.IdentityCode.Trim())
                                            .FirstOrDefault();
                            if (isCompany != null)
                            {
                                company.ID = isCompany.ID;
                                company.Updated = DateTime.Now;
                                company.UpdatedUser = item.CashierCode;
                                var ret = _unitOfWork.GetRepository<Company>().Update(company);
                                companyId = ret.ID;
                            }
                            else
                            {
                                throw new HttpStatusException(ConstantResponseMessage.MSG_COMPANY_INVALID, ConstantResponseCode.INVALID_INPUT);
                            }
                        }

                        //Customer Profile  Update
                        var profileReq = item.profile;

                        profileReq.ID = customerProfile.ID;
                        customerId = customerProfile.ID;
                        profileReq.Status = (int)EStatus.Activated;
                        var customerProfileUpdate = MapperUpdateCustomerProfile(profileReq, customerProfile);
                        // Số chính
                        customerProfileUpdate.Phone = !string.IsNullOrEmpty(profileReq.PrimaryPhone) ? profileReq.PrimaryPhone.Trim() : string.Empty;
                        // Số phụ
                        customerProfileUpdate.Phone = !string.IsNullOrEmpty(profileReq.SubPhone) ? customerProfileUpdate.Phone + ";" + profileReq.SubPhone : customerProfileUpdate.Phone;
                        customerProfileUpdate.Updated = DateTime.Now;
                        customerProfileUpdate.UpdatedUser = item.CashierCode;

                        _unitOfWork.GetRepository<CustomerProfile>().Update(customerProfileUpdate);
                        _unitOfWork.Complete();
                        clientType = item.profile.ClientType;

                        var phonePrimaryOld = _unitOfWork.GetRepository<CustomerPhone>().Query(x => x.IsPrimary == 1 && x.Status == (int)EStatus.Activated && x.CustomerID == customerProfile.ID).FirstOrDefault();

                        // Thực hiện update các bảng liên quan (CustomerIdentifier + CustomerPhone)
                        if (customerProfile.ClientType == ECustomerType.Personal.GetCode())
                        {
                            // CCCD
                            if (!string.IsNullOrEmpty(profileReq.IDNumber))
                            {
                                UpdateCustomerIdentifier(item, EIDType.CCCD.GetCode(), profileReq.IDNumber, customerProfile.ID);
                            }
                            // CMND
                            if (!string.IsNullOrEmpty(profileReq.CMND))
                            {
                                UpdateCustomerIdentifier(item, EIDType.CMND.GetCode(), profileReq.CMND, customerProfile.ID);
                            }
                            // GPLX
                            if (!string.IsNullOrEmpty(profileReq.GPLX))
                            {
                                UpdateCustomerIdentifier(item, EIDType.GPLX.GetCode(), profileReq.GPLX, customerProfile.ID);
                            }
                            // PASSPORT
                            if (!string.IsNullOrEmpty(profileReq.Passport))
                            {
                                UpdateCustomerIdentifier(item, EIDType.PASSPORT.GetCode(), profileReq.Passport, customerProfile.ID);
                            }
                            // OTHERS
                            if (!string.IsNullOrEmpty(profileReq.OtherId))
                            {
                                UpdateCustomerIdentifier(item, EIDType.OTHERS.GetCode(), profileReq.OtherId, customerProfile.ID);
                            }
                            //---------------------------------------------------CustomerPhone
                            var phoneString = item.profile.PrimaryPhone + ";" + item.profile.SubPhone;
                            var phoneArrReq = phoneString.Split(';').Where(c => c != null && c != "").ToArray();
                            var phoneOlds = _unitOfWork.GetRepository<CustomerPhone>().Query(x => x.CustomerID == customerProfile.ID).ToList();

                            // + Thực hiện Inactive số cũ ko có trong danh sách số mới
                            var phoneOldDifs = phoneOlds.Select(x => x.PhoneNumber).ToList().Except(phoneArrReq);
                            foreach (var dif in phoneOldDifs)
                            {
                                var subPhoneOld = _unitOfWork.GetRepository<CustomerPhone>().Query(x => x.PhoneNumber == dif).FirstOrDefault();
                                // Thực hiện deactive số phụ cũ đi
                                subPhoneOld.Updated = DateTime.Now;
                                subPhoneOld.UpdatedUser = item.CashierCode;
                                subPhoneOld.Status = (int)EStatus.Deactivated;
                                _unitOfWork.GetRepository<CustomerPhone>().Update(subPhoneOld);
                                _unitOfWork.Complete();
                            }

                            // + Cập nhật (IsPrimary) số dựa theo ds số mới
                            for (int i = 0; i < phoneArrReq.Length; i++)
                            {
                                var phone = phoneArrReq[i];
                                var phoneNew = _unitOfWork.GetRepository<CustomerPhone>().Query(x => x.PhoneNumber == phone && x.CustomerID == customerProfile.ID).FirstOrDefault();
                                if (phoneNew != null)
                                {
                                    if (i == 0 && (phoneNew.IsPrimary == 0 || phoneNew.Status == (int)EStatus.Deactivated) && !string.IsNullOrEmpty(item.profile.PrimaryPhone))
                                    {
                                        // Update 
                                        phoneNew.IsPrimary = 1;
                                        phoneNew.Status = (int)EStatus.Activated;
                                        phoneNew.UpdatedUser = item.CashierCode;
                                        _unitOfWork.GetRepository<CustomerPhone>().Update(phoneNew);
                                        _unitOfWork.Complete();
                                    }
                                    else if (i == 0 && (phoneNew.IsPrimary == 0 || phoneNew.Status == (int)EStatus.Deactivated) && string.IsNullOrEmpty(item.profile.PrimaryPhone))
                                    {
                                        // Update 
                                        phoneNew.IsPrimary = 0;
                                        phoneNew.Status = (int)EStatus.Activated;
                                        phoneNew.UpdatedUser = item.CashierCode;
                                        _unitOfWork.GetRepository<CustomerPhone>().Update(phoneNew);
                                        _unitOfWork.Complete();
                                    }
                                    else if (i != 0 && (phoneNew.IsPrimary == 1 || phoneNew.Status == (int)EStatus.Deactivated) && phoneNew.PhoneNumber != phoneArrReq[0])
                                    {
                                        phoneNew.IsPrimary = 0;
                                        phoneNew.Status = (int)EStatus.Activated;
                                        phoneNew.UpdatedUser = item.CashierCode;
                                        _unitOfWork.GetRepository<CustomerPhone>().Update(phoneNew);
                                        _unitOfWork.Complete();
                                    }
                                }
                            }

                            // Insert số mới không có trong DB
                            var phoneNewDifs = phoneArrReq.Except(phoneOlds.Select(x => x.PhoneNumber).ToList()).ToList();
                            var lstPhoneAdd = new List<string>();
                            for (int j = 0; j < phoneNewDifs.Count(); j++)
                            {
                                var exist = lstPhoneAdd.Any(x => x == phoneNewDifs[j]);
                                if (!exist)
                                {
                                    var phonePrimaryNew = new CustomerPhone()
                                    {
                                        CustomerID = customerProfile.ID,
                                        CreatedUser = item.CashierCode,
                                        Created = DateTime.Now,
                                        Status = (int)EStatus.Activated,
                                        PhoneNumber = phoneNewDifs[j],
                                        IsPrimary = phoneNewDifs[j] == phoneArrReq[0] ? 1 : 0
                                    };
                                    _unitOfWork.GetRepository<CustomerPhone>().Add(phonePrimaryNew);
                                    _unitOfWork.Complete();
                                    lstPhoneAdd.Add(phoneNewDifs[j]);
                                }
                            }
                        }
                        else if (customerProfile.ClientType == ECustomerType.Business.GetCode())
                        {
                            if (item.companies != null && item.companies.Count > 0)
                            {
                                // Đăng ký kinh doanh
                                if (!string.IsNullOrEmpty(item.companies[0].IdentityCode))
                                {
                                    UpdateCustomerIdentifier(item, EIDType.DKKD.GetCode(), item.companies[0].IdentityCode, customerProfile.ID);
                                }
                            }
                        }
                        //Customer Bank Update or Create
                        if (item.banks != null && item.banks.Count > 0 && customerId > 0)
                        {
                            foreach (var bank in item.banks)
                            {
                                var isBank = _unitOfWork.GetRepository<CustomerBank>()
                                            .Query(c => c.CustomerID == customerId && c.Account == bank.Account && c.BankCode == bank.BankCode)
                                            .FirstOrDefault();
                                if (isBank != null)
                                {
                                    bank.ID = isBank.ID;
                                    bank.CustomerID = customerId;
                                    bank.Updated = DateTime.Now;
                                    bank.UpdatedUser = item.CashierCode;
                                    _unitOfWork.GetRepository<CustomerBank>().Update(bank);
                                }
                                else
                                {
                                    bank.CustomerID = customerId;
                                    bank.Created = DateTime.Now;
                                    //bank.CreatedBy = item.CashierCode;
                                    _unitOfWork.GetRepository<CustomerBank>().Add(bank);
                                }
                            }
                        }

                        //Customer Files Update or Create
                        if (customerId > 0 && item.files != null && item.files.Count > 0)
                        {
                            foreach (var file in item.files)
                            {
                                var isFile = _unitOfWork.GetRepository<CustomerFile>()
                                    .Query(c => c.CustomerID == customerId && c.Name == file.Name && c.Path == file.Path)
                                    .FirstOrDefault();
                                if (isFile == null)
                                {
                                    file.CustomerID = customerId;
                                    file.Created = DateTime.Now;
                                    file.CreatedUser = item.CashierCode;
                                    _unitOfWork.GetRepository<CustomerFile>().Add(file);
                                    _unitOfWork.Complete();
                                }
                            }
                        }
                        updateOrCreateResponse.Action = "UPDATE";
                        updateOrCreateResponse.CIFCODE = customerProfile.CIFCODE;
                        updateOrCreateResponse.CompanyId = companyId;
                        _unitOfWork.Complete();

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
            }
            else
            {
                throw new HttpStatusException("Thiếu thông tin mã khách hàng. Vui lòng kiểm tra lại !", ConstantResponseCode.INVALID_INPUT);
            }
            return updateOrCreateResponse;
        }

        public CustomerProfileUpdateOrCreateResponse UpdateOrCreate(CIFRequest item)
        {
            // Validate input data
            ValidateInputData(item);
            var updateOrCreateResponse = new CustomerProfileUpdateOrCreateResponse();
            string cifCode = string.Empty;
            string clientType = string.Empty;
            int companyId = 0;
            updateOrCreateResponse.CompanyId = companyId;
            if (!string.IsNullOrEmpty(item.profile.CIFCODE))
            {
                var customerProfile = _unitOfWork.GetRepository<CustomerProfile>().Query(x => x.CIFCODE == item.profile.CIFCODE && x.Status == (int)EStatus.Activated && x.ClientType == item.profile.ClientType).FirstOrDefault();
                // Validate CifCode
                if (customerProfile == null)
                {
                    throw new HttpStatusException("Không tồn tại khách hàng này trên hệ thống CIF. Vui lòng kiểm tra lại !", ConstantResponseCode.RECORD_NOT_FOUND);
                }

                // Validate Cmnd
                if (!string.IsNullOrEmpty(item.profile.CMND))
                {
                    ValidateIdentifier(EIDType.CMND.GetCode(), item.profile.CMND, customerProfile.ID, item.profile.ClientType);
                }
                // Validate CCCD
                if (!string.IsNullOrEmpty(item.profile.IDNumber))
                {
                    ValidateIdentifier(EIDType.CCCD.GetCode(), item.profile.IDNumber, customerProfile.ID, item.profile.ClientType);
                }
                // Validate Passport
                if (!string.IsNullOrEmpty(item.profile.Passport))
                {
                    ValidateIdentifier(EIDType.PASSPORT.GetCode(), item.profile.Passport, customerProfile.ID, item.profile.ClientType);
                }
                // Validate GPLX
                if (!string.IsNullOrEmpty(item.profile.GPLX))
                {
                    ValidateIdentifier(EIDType.GPLX.GetCode(), item.profile.GPLX, customerProfile.ID, item.profile.ClientType);
                }
                // Validate Other
                if (!string.IsNullOrEmpty(item.profile.OtherId))
                {
                    ValidateIdentifier(EIDType.OTHERS.GetCode(), item.profile.OtherId, customerProfile.ID, item.profile.ClientType);
                }

                // Validate phone
                if (!string.IsNullOrEmpty(item.profile.PrimaryPhone))
                {
                    ValidatePhone(item.profile.PrimaryPhone, item.profile.SubPhone, customerProfile.ID, item.profile.ClientType, item.profile.MarriedPhone);
                }
                using (var transaction = _unitOfWork.BeginTransaction())
                {
                    try
                    {
                        // Update CIF
                        int customerId = 0;
                        //Customer Company UpdateOrCreate
                        if (item.companies != null && item.companies.Count > 0)
                        {

                            Company company = item.companies[0];
                            // Validate DKKD
                            if (!string.IsNullOrEmpty(company.IdentityCode))
                            {
                                var idType = EIDType.DKKD.GetCode();
                                var isCustomerIdentifier = _unitOfWork.GetRepository<CustomerIdentifier>().Query(c => (c.IDNumber == company.IdentityCode)
                                                                                                                            && c.Status == (int)EStatus.Activated
                                                                                                                            && c.IDType == idType
                                                                                                                            && c.CustomerID != customerProfile.ID).FirstOrDefault();
                                if (isCustomerIdentifier != null)
                                {
                                    var isProfileCccd = _unitOfWork.GetRepository<CustomerProfile>().Query(c => c.ID == isCustomerIdentifier.CustomerID).FirstOrDefault();

                                    string message = "Số đăng ký kinh doanh: " + company.IdentityCode + " bị trùng với Khách Hàng: " + isProfileCccd.Name + ", Mã Khách Hàng: " + isProfileCccd.CIFCODE + ". Vui lòng kiểm tra lại!!!";
                                    throw new HttpStatusException(message, ConstantResponseCode.INVALID_INPUT);
                                }
                            }

                            var isCompany = _unitOfWork.GetRepository<Company>()
                                            .Query(c => c.Name == company.Name && c.IdentityCode == company.IdentityCode)
                                            .FirstOrDefault();
                            if (isCompany != null)
                            {
                                company.ID = isCompany.ID;
                                company.Updated = DateTime.Now;
                                company.UpdatedUser = item.CashierCode;
                                var ret = _unitOfWork.GetRepository<Company>().Update(company);
                                companyId = ret.ID;
                            }
                            else
                            {
                                throw new HttpStatusException(ConstantResponseMessage.MSG_COMPANY_INVALID, ConstantResponseCode.INVALID_INPUT);
                            }
                        }

                        //Customer Profile  Update
                        var profileReq = item.profile;

                        profileReq.ID = customerProfile.ID;
                        customerId = customerProfile.ID;
                        profileReq.Status = (int)EStatus.Activated;
                        var customerProfileUpdate = MapperUpdateCustomerProfile(profileReq, customerProfile);
                        customerProfileUpdate.Updated = DateTime.Now;
                        customerProfileUpdate.UpdatedUser = item.CashierCode;
                        _unitOfWork.GetRepository<CustomerProfile>().Update(customerProfileUpdate);
                        _unitOfWork.Complete();
                        clientType = item.profile.ClientType;

                        // Thực hiện update các bảng liên quan (CustomerIdentifier + CustomerPhone)
                        if (customerProfile.ClientType == ECustomerType.Personal.GetCode())
                        {
                            // CCCD
                            if (!string.IsNullOrEmpty(profileReq.IDNumber))
                            {
                                UpdateCustomerIdentifier(item, EIDType.CCCD.GetCode(), profileReq.IDNumber, customerProfile.ID);
                            }
                            // CMND
                            if (!string.IsNullOrEmpty(profileReq.CMND))
                            {
                                UpdateCustomerIdentifier(item, EIDType.CMND.GetCode(), profileReq.CMND, customerProfile.ID);
                            }
                            // GPLX
                            if (!string.IsNullOrEmpty(profileReq.GPLX))
                            {
                                UpdateCustomerIdentifier(item, EIDType.GPLX.GetCode(), profileReq.GPLX, customerProfile.ID);
                            }
                            // PASSPORT
                            if (!string.IsNullOrEmpty(profileReq.Passport))
                            {
                                UpdateCustomerIdentifier(item, EIDType.PASSPORT.GetCode(), profileReq.Passport, customerProfile.ID);
                            }
                            // OTHERS
                            if (!string.IsNullOrEmpty(profileReq.OtherId))
                            {
                                UpdateCustomerIdentifier(item, EIDType.OTHERS.GetCode(), profileReq.OtherId, customerProfile.ID);
                            }

                            //---------------------------------------------------CustomerPhone
                            // Thực hiện update số chính
                            var phonePrimaryOld = _unitOfWork.GetRepository<CustomerPhone>().Query(x => x.IsPrimary == 1 && x.CustomerID == customerProfile.ID).FirstOrDefault();
                            if (phonePrimaryOld.PhoneNumber != profileReq.PrimaryPhone)
                            {
                                // Thực hiện deactive số chính cũ đi
                                phonePrimaryOld.Updated = DateTime.Now;
                                phonePrimaryOld.UpdatedUser = item.CashierCode;
                                phonePrimaryOld.Status = (int)EStatus.Deactivated;
                                _unitOfWork.GetRepository<CustomerPhone>().Update(phonePrimaryOld);
                                _unitOfWork.Complete();

                                if (!string.IsNullOrEmpty(profileReq.PrimaryPhone))
                                {
                                    // Thực hiện insert số chính mới vào
                                    var phonePrimaryNew = new CustomerPhone()
                                    {
                                        CustomerID = customerProfile.ID,
                                        CreatedUser = item.CashierCode,
                                        Created = DateTime.Now,
                                        Status = (int)EStatus.Activated,
                                        PhoneNumber = profileReq.PrimaryPhone,
                                        IsPrimary = 1
                                    };
                                    _unitOfWork.GetRepository<CustomerPhone>().Add(phonePrimaryNew);
                                    _unitOfWork.Complete();
                                }
                            }

                            // Thực hiện update số phụ
                            var phoneSubArrReq = item.profile.SubPhone.Split(';').Where(c => c != null && c != "").ToArray();
                            var phoneSubOlds = _unitOfWork.GetRepository<CustomerPhone>().Query(x => x.CustomerID == customerProfile.ID && x.IsPrimary == 0).ToList();

                            // + Thực hiện Inactive số phụ cũ ko có trong danh sách số phụ mới
                            var phoneOldDifs = phoneSubOlds.Select(x => x.PhoneNumber).ToList().Except(phoneSubArrReq);
                            foreach (var dif in phoneOldDifs)
                            {
                                var subPhoneOld = _unitOfWork.GetRepository<CustomerPhone>().Query(x => x.PhoneNumber == dif).FirstOrDefault();
                                // Thực hiện deactive số phụ cũ đi
                                subPhoneOld.Updated = DateTime.Now;
                                subPhoneOld.UpdatedUser = item.CashierCode;
                                subPhoneOld.Status = (int)EStatus.Deactivated;
                                _unitOfWork.GetRepository<CustomerPhone>().Update(subPhoneOld);
                                _unitOfWork.Complete();
                            }
                            // Insert số phụ mới không có trong DB
                            var phoneNewDifs = phoneSubArrReq.Except(phoneSubOlds.Select(x => x.PhoneNumber).ToList()).ToList();
                            var lstPhoneAdd = new List<string>();
                            for (int j = 0; j < phoneNewDifs.Count(); j++)
                            {
                                var exist = lstPhoneAdd.Any(x => x == phoneNewDifs[j]);
                                if (!exist)
                                {
                                    var phonePrimaryNew = new CustomerPhone()
                                    {
                                        CustomerID = customerProfile.ID,
                                        CreatedUser = item.CashierCode,
                                        Created = DateTime.Now,
                                        Status = (int)EStatus.Activated,
                                        PhoneNumber = phoneNewDifs[j],
                                        IsPrimary = 0
                                    };
                                    _unitOfWork.GetRepository<CustomerPhone>().Add(phonePrimaryNew);
                                    _unitOfWork.Complete();
                                    lstPhoneAdd.Add(phoneNewDifs[j]);
                                }
                            }
                        }
                        else if (customerProfile.ClientType == ECustomerType.Business.GetCode())
                        {
                            if (item.companies != null && item.companies.Count > 0)
                            {
                                // Đăng ký kinh doanh
                                if (!string.IsNullOrEmpty(item.companies[0].IdentityCode))
                                {
                                    UpdateCustomerIdentifier(item, EIDType.DKKD.GetCode(), item.companies[0].IdentityCode, customerProfile.ID);
                                }
                            }
                        }
                        //Customer Bank Update or Create
                        if (item.banks != null && item.banks.Count > 0 && customerId > 0)
                        {
                            foreach (var bank in item.banks)
                            {
                                var isBank = _unitOfWork.GetRepository<CustomerBank>()
                                            .Query(c => c.CustomerID == customerId && c.Account == bank.Account && c.BankCode == bank.BankCode)
                                            .FirstOrDefault();
                                if (isBank != null)
                                {
                                    bank.ID = isBank.ID;
                                    bank.CustomerID = customerId;
                                    _unitOfWork.GetRepository<CustomerBank>().Update(bank);
                                }
                                else
                                {
                                    bank.CustomerID = customerId;
                                    _unitOfWork.GetRepository<CustomerBank>().Add(bank);
                                }
                            }
                        }

                        //Customer Files Update or Create
                        if (customerId > 0 && item.files != null && item.files.Count > 0)
                        {
                            foreach (var file in item.files)
                            {
                                var isFile = _unitOfWork.GetRepository<CustomerFile>()
                                    .Query(c => c.CustomerID == customerId && c.Name == file.Name && c.Path == file.Path)
                                    .FirstOrDefault();
                                if (isFile == null)
                                {
                                    file.CustomerID = customerId;
                                    _unitOfWork.GetRepository<CustomerFile>().Add(file);
                                    _unitOfWork.Complete();
                                }
                            }
                        }
                        updateOrCreateResponse.Action = "UPDATE";
                        updateOrCreateResponse.CIFCODE = customerProfile.CIFCODE;
                        updateOrCreateResponse.CompanyId = companyId;
                        _unitOfWork.Complete();
                        // End update CIF
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
            }
            else
            {
                // Validate format data
                var isvalid = false;
                var mess = ValidateInputUpdateOrCreate(ref isvalid, item);
                if (isvalid)
                {
                    throw new HttpStatusException(mess, ConstantResponseCode.INVALID_INPUT);
                }
                // Validate Cmnd
                if (!string.IsNullOrEmpty(item.profile.CMND))
                {
                    ValidateIdentifier(null, item.profile.CMND, null, item.profile.ClientType);
                }
                // Validate CCCD
                if (!string.IsNullOrEmpty(item.profile.IDNumber))
                {
                    ValidateIdentifier(null, item.profile.IDNumber, null, item.profile.ClientType);
                }
                // Validate Passport
                if (!string.IsNullOrEmpty(item.profile.Passport))
                {
                    ValidateIdentifier(null, item.profile.Passport, null, item.profile.ClientType);
                }
                // Validate GPLX
                if (!string.IsNullOrEmpty(item.profile.GPLX))
                {
                    ValidateIdentifier(null, item.profile.GPLX, null, item.profile.ClientType);
                }
                // Validate Other
                if (!string.IsNullOrEmpty(item.profile.OtherId))
                {
                    ValidateIdentifier(null, item.profile.OtherId, null, item.profile.ClientType);
                }

                // Validate phone
                if (!string.IsNullOrEmpty(item.profile.PrimaryPhone))
                {
                    ValidatePhone(item.profile.PrimaryPhone, item.profile.SubPhone, null, item.profile.ClientType, item.profile.MarriedPhone);
                }
                // Insert
                using (var transaction = _unitOfWork.BeginTransaction())
                {
                    try
                    {
                        if (item != null)
                        {
                            int customerId = 0;
                            //Customer Company add
                            if (item.companies != null && item.companies.Count > 0)
                            {
                                Company company = item.companies[0];
                                var isCompany = _unitOfWork.GetRepository<Company>()
                                                .Query(c => c.Name == company.Name && c.IdentityCode == company.IdentityCode)
                                                .FirstOrDefault();
                                if (isCompany == null)
                                {
                                    company.ID = 0;
                                    var ret = _unitOfWork.GetRepository<Company>().Add(company);
                                    _unitOfWork.Complete();
                                    companyId = ret.ID;
                                }
                                else
                                {
                                    throw new HttpStatusException(ConstantResponseMessage.MSG_COMPANY_INVALID_2, ConstantResponseCode.INVALID_INPUT);
                                }
                            }

                            //Customer info  add
                            if (item.profile != null)
                            {
                                var profile = item.profile;
                                if (companyId > 0)
                                {
                                    profile.CompanyID = companyId;
                                    profile.ClientType = ECustomerType.Business.GetCode();//Doanh nghiệp
                                }
                                else
                                {
                                    profile.ClientType = ECustomerType.Personal.GetCode();//Cá nhân
                                }
                                profile.CIFCODE = Utils.GenCifCode(profile.Created?.Year + "");
                                profile.Created = DateTime.Now;
                                profile.CreatedUser = item.CashierCode;
                                cifCode = profile.CIFCODE;
                                profile.Status = (int)EStatus.Activated;

                                var entityProfile = _mapper.Map<CustomerProfile>(profile);
                                if (profile.RequestSystem == ERequestSystem.Insurrance.GetCode())
                                {
                                    entityProfile.Phone = string.Empty;
                                }
                                var ret = _unitOfWork.GetRepository<CustomerProfile>().Add(entityProfile);
                                _unitOfWork.Complete();

                                // Thực hiện insert data vào bảng giấy tờ định danh
                                var customerIdentifier = new CustomerIdentifier();
                                if (profile.ClientType == ECustomerType.Personal.GetCode())
                                {
                                    // CCCD
                                    if (!string.IsNullOrEmpty(profile.IDNumber))
                                    {
                                        InsertCustomerIdentifier(item, EIDType.CCCD.GetCode(), profile.IDNumber, ret.ID);
                                    }
                                    // CMND
                                    if (!string.IsNullOrEmpty(profile.CMND))
                                    {
                                        InsertCustomerIdentifier(item, EIDType.CMND.GetCode(), profile.CMND, ret.ID);
                                    }
                                    // GPLX
                                    if (!string.IsNullOrEmpty(profile.GPLX))
                                    {
                                        InsertCustomerIdentifier(item, EIDType.GPLX.GetCode(), profile.GPLX, ret.ID);
                                    }
                                    // PASSPORT
                                    if (!string.IsNullOrEmpty(profile.Passport))
                                    {
                                        InsertCustomerIdentifier(item, EIDType.PASSPORT.GetCode(), profile.Passport, ret.ID);
                                    }
                                    // OTHERS
                                    if (!string.IsNullOrEmpty(profile.OtherId))
                                    {
                                        InsertCustomerIdentifier(item, EIDType.OTHERS.GetCode(), profile.OtherId, ret.ID);
                                    }

                                    // Thêm data bảng CustomerPhone
                                    if (!string.IsNullOrEmpty(item.profile.PrimaryPhone))
                                    {
                                        // thêm số chính
                                        var customerPhonePrimary = new CustomerPhone()
                                        {
                                            CustomerID = ret.ID,
                                            CreatedUser = item.CashierCode,
                                            Created = DateTime.Now,
                                            Status = (int)EStatus.Activated,
                                            PhoneNumber = item.profile.PrimaryPhone,
                                            IsPrimary = 1
                                        };
                                        _unitOfWork.GetRepository<CustomerPhone>().Add(customerPhonePrimary);
                                        _unitOfWork.Complete();
                                    }
                                    if (!string.IsNullOrEmpty(item.profile.SubPhone))
                                    {
                                        // Thêm số phụ
                                        var phoneSubArrReq = item.profile.SubPhone.Split(';').Where(c => c != null && c != "").ToArray();
                                        var lstPhoneAdd = new List<string>();
                                        for (int i = 0; i < phoneSubArrReq.Length; i++)
                                        {
                                            if (!string.IsNullOrEmpty(phoneSubArrReq[i]))
                                            {
                                                var exist = lstPhoneAdd.Any(x => x == phoneSubArrReq[i]);
                                                if (!exist)
                                                {
                                                    var customerPhonePrimary = new CustomerPhone()
                                                    {
                                                        CustomerID = ret.ID,
                                                        CreatedUser = item.CashierCode,
                                                        Created = DateTime.Now,
                                                        Status = (int)EStatus.Activated,
                                                        PhoneNumber = phoneSubArrReq[i],
                                                        IsPrimary = 0
                                                    };
                                                    _unitOfWork.GetRepository<CustomerPhone>().Add(customerPhonePrimary);
                                                    _unitOfWork.Complete();

                                                    lstPhoneAdd.Add(phoneSubArrReq[i]);
                                                }

                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if (item.companies != null && item.companies.Count > 0)
                                    {
                                        if (!string.IsNullOrEmpty(item.companies[0].IdentityCode))
                                        {
                                            InsertCustomerIdentifier(item, EIDType.DKKD.GetCode(), item.companies[0].IdentityCode, ret.ID);
                                        }
                                    }
                                }
                                _unitOfWork.Complete();
                                customerId = ret.ID;
                                clientType = profile.ClientType;

                            }

                            //Customer banks add
                            if (item.banks != null && item.banks.Count > 0)
                            {
                                foreach (var bank in item.banks)
                                {
                                    bank.CustomerID = customerId;
                                    var ret = _unitOfWork.GetRepository<CustomerBank>().Add(bank);
                                }
                                _unitOfWork.Complete();
                            }

                            //Customer files add
                            if (item.files != null && item.files.Count > 0)
                            {
                                foreach (var file in item.files)
                                {
                                    file.CustomerID = customerId;
                                    var ret = _unitOfWork.GetRepository<CustomerFile>().Add(file);
                                }
                                _unitOfWork.Complete();
                            }
                            updateOrCreateResponse.CIFCODE = cifCode;
                            updateOrCreateResponse.CompanyId = companyId;
                            updateOrCreateResponse.Action = "INSERT";
                            transaction.Commit();
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
                // End insert CIF
            }
            return updateOrCreateResponse;
        }

        public CIFResponse GetByCifCode(string cifCode)
        {
            CIFResponse cifResponse = new CIFResponse();
            List<CustomerBank> banks = new List<CustomerBank>();
            List<CustomerFile> files = new List<CustomerFile>();
            List<CustomerContact> contacts = new List<CustomerContact>();
            List<Company> companies = new List<Company>();
            List<CustomerIdentify> identifies = new List<CustomerIdentify>();
            var profile = _unitOfWork.GetRepository<CustomerProfile>().Query(c => c.CIFCODE == cifCode && c.Status == 1).FirstOrDefault();
            if (profile != null)
            {
                banks = _unitOfWork.GetRepository<CustomerBank>().Query(c => c.CustomerID == profile.ID && c.Status != 0).ToList();

                //// Using join table
                //var items = _unitOfWork.GetRepository<CustomerBank>().GetAll().Join(_unitOfWork.GetRepository<MasterData>().GetAll(),
                //        s => s.BankCode,
                //        sa => sa.Code,
                //        (s, sa) => new { s, sa }).Where(x=> x.s.CustomerID == profile.ID && x.sa.TBL == "BANK" && x.sa.Status == 1).
                //        Select(x =>
                //            new 
                //            {
                //                Account = x.s.Account,
                //                AccountName = x.s.AccountName,
                //                AccountType = x.s.AccountType,
                //                BankBranch = x.s.BankBranch,
                //                BankCode = x.s.BankCode,
                //                BankID = x.s.BankID,
                //                BankSMLID = x.s.BankSMLID,
                //                Created = x.s.Created,
                //                CreatedBy = x.s.CreatedBy,
                //                CustomerID = x.s.CustomerID,
                //                Description = x.s.Description,
                //                ID = x.s.ID,
                //                IsDefault = x.s.IsDefault,
                //                Status = x.s.Status,
                //                Updated = x.s.Updated,
                //                UpdatedBy = x.s.UpdatedBy,
                //                BankName = x.sa.Value
                //            }).ToList();

                foreach (var item in banks)
                {
                    item.BankName = _unitOfWork.GetRepository<MasterData>().Query(x => x.Code == item.BankCode && x.TBL == "BANK" && x.Status == 1).Select(c => c.Value).FirstOrDefault();
                }

                files = _unitOfWork.GetRepository<CustomerFile>().Query(c => c.CustomerID == profile.ID).ToList();
                contacts = _unitOfWork.GetRepository<CustomerContact>().Query(c => c.CustomerID == profile.ID).ToList();
                companies = _unitOfWork.GetRepository<Company>().Query(c => c.ID == profile.CompanyID).ToList();
                identifies = _unitOfWork.GetRepository<CustomerIdentify>().Query(c => c.CustomerID == profile.ID).ToList();
                cifResponse.profile = profile;
                cifResponse.files = files;
                cifResponse.banks = banks;
                cifResponse.contacts = contacts;
                cifResponse.companies = companies;
                cifResponse.identifies = identifies;
            }
            return cifResponse;
        }

        public CIFResponse Filter(string cifCode, string identifyCode, string identifyType, string customerName, string birthday)
        {
            CIFResponse cifResponse = new CIFResponse();
            List<CustomerBank> banks = new List<CustomerBank>();
            List<CustomerFile> files = new List<CustomerFile>();
            List<CustomerContact> contacts = new List<CustomerContact>();
            List<Company> companies = new List<Company>();
            List<CustomerIdentify> identifies = new List<CustomerIdentify>();

            var profile = _unitOfWork.GetRepository<CustomerProfile>().Filter(cifCode, identifyCode, identifyType, customerName, birthday);
            //var profile = _unitOfWork.GetRepository<CustomerProfile>().Query(c => c.CIFCODE == cifCode).FirstOrDefault();

            if (profile != null)
            {
                banks = _unitOfWork.GetRepository<CustomerBank>().Query(c => c.CustomerID == profile.ID && c.Status != 0).ToList();
                foreach (var item in banks)
                {
                    item.BankName = _unitOfWork.GetRepository<MasterData>().Query(x => x.Code == item.BankCode && x.TBL == "BANK" && x.Status == 1).Select(c => c.Value).FirstOrDefault();
                }

                files = _unitOfWork.GetRepository<CustomerFile>().Query(c => c.CustomerID == profile.ID).ToList();
                contacts = _unitOfWork.GetRepository<CustomerContact>().Query(c => c.CustomerID == profile.ID).ToList();
                companies = _unitOfWork.GetRepository<Company>().Query(c => c.ID == profile.CompanyID).ToList();
                identifies = _unitOfWork.GetRepository<CustomerIdentify>().Query(c => c.CustomerID == profile.ID).ToList();
                cifResponse.profile = profile;
                cifResponse.files = files;
                cifResponse.banks = banks;
                cifResponse.contacts = contacts;
                cifResponse.companies = companies;
                cifResponse.identifies = identifies;
            }
            return cifResponse;
        }
        public IEnumerable<CIFHistoryResponse> History(string cifCode)
        {
            List<CIFHistoryResponse> datas = new List<CIFHistoryResponse> { };
            List<CustomerProfileLog> profiles = _unitOfWork.GetRepository<CustomerProfileLog>().Query(c => c.CIFCODE == cifCode).OrderByDescending(c => c.Updated).ToList();
            foreach (var profile in profiles)
            {
                CIFHistoryResponse cifHistoryResponse = new CIFHistoryResponse();
                List<CustomerBankLog> banks = new List<CustomerBankLog>();
                List<CustomerFileLog> files = new List<CustomerFileLog>();
                List<CustomerContactLog> contacts = new List<CustomerContactLog>();
                List<CompanyLog> companies = new List<CompanyLog>();
                if (profile != null)
                {
                    banks = _unitOfWork.GetRepository<CustomerBankLog>().Query(c => c.CustomerID == profile.ID).ToList();
                    //files = _unitOfWork.GetRepository<CustomerFileLog>().Query(c => c.CustomerID == profile.ID).ToList();
                    //contacts = _unitOfWork.GetRepository<CustomerContactLog>().Query(c => c.CustomerID == profile.ID).ToList();
                    companies = _unitOfWork.GetRepository<CompanyLog>().Query(c => c.ID == profile.CompanyID).ToList();
                    cifHistoryResponse.profile = profile;
                    //cifHistoryResponse.files = files;
                    cifHistoryResponse.banks = banks;
                    //cifHistoryResponse.contacts = contacts;
                    cifHistoryResponse.companies = companies;
                }
                datas.Add(cifHistoryResponse);
            }
            return datas;
        }

        public async Task<List<SearchCustomerResponseModel>> SearchCustomerMultiKey(SearchCustomerRequestModel request)
        {
            var lst = new List<SearchCustomerResponseModel>();
            var lst2 = new List<SearchCustomerResponseModel>();
            var lst3 = new List<SearchCustomerResponseModel>();
            var resultCustomer = (from a in _context.CustomerProfiles
                          join b in _context.CustomerBanks on a.ID equals b.CustomerID into bank
                          join c in _context.CustomerPhone on a.ID equals c.CustomerID into phone
                          from d in phone.DefaultIfEmpty()
                          from x in bank.DefaultIfEmpty()
                          select new
                          {
                              Id = a.ID,
                              IDNumber = a.IDNumber,
                              CMND = a.CMND,
                              GPLX = a.GPLX,
                              Passport = a.Passport,
                              OtherId = a.OtherId,
                              Account = x.Account,
                              CifCode = a.CIFCODE,
                              BankCode = x.BankCode,
                              Name = a.Name,
                              Phone = d.PhoneNumber,
                              TypeCMND = string.IsNullOrEmpty(a.CMND) ? "0" : "01",
                              Status = a.Status
                          })
                          .Where(x => (x.IDNumber == request.keyWord 
                                        || x.CMND == request.keyWord
                                        || x.GPLX == request.keyWord 
                                        || x.OtherId == request.keyWord 
                                        || x.Name == request.keyWord 
                                        || x.CifCode == request.keyWord) && x.Status == 1
                          ).ToList();

            lst = resultCustomer.Select(x => new SearchCustomerResponseModel()
            {
                CifCode = x.CifCode,
                CustomerName = x.Name,
                BankCode = x.BankCode,
                CustomerPhone = x.Phone,
                IdentifierNo = !string.IsNullOrEmpty(x.IDNumber) ? x.IDNumber : !string.IsNullOrEmpty(x.CMND) ? x.CMND : !string.IsNullOrEmpty(x.GPLX) ? x.GPLX : !string.IsNullOrEmpty(x.Passport) ? x.Passport : x.OtherId,
                IdentifierType = !string.IsNullOrEmpty(x.IDNumber) ? "CCCD" : !string.IsNullOrEmpty(x.CMND) ? "CMND" : !string.IsNullOrEmpty(x.GPLX) ? "GPLX (chỉ dùng cho vay bằng tài sản)" : !string.IsNullOrEmpty(x.Passport) ? "Hộ chiếu" : "Chứng minh công an/quân đội",
                VirtualBankAccount = x.Account
            }).ToList();


            var resultBank = (from a in _context.CustomerProfiles
                              join b in _context.CustomerBanks on a.ID equals b.CustomerID into bank
                              join c in _context.CustomerPhone on a.ID equals c.CustomerID into phone
                              from x in bank.DefaultIfEmpty()
                              from z in phone.DefaultIfEmpty()
                              select new
                          {
                              Id = a.ID,
                              IDNumber = a.IDNumber,
                              CMND = a.CMND,
                              GPLX = a.GPLX,
                              Passport = a.Passport,
                              OtherId = a.OtherId,
                              Account = x.Account,
                              CifCode = a.CIFCODE,
                              BankCode = x.BankCode,
                              Phone = z.PhoneNumber,
                              Name = a.Name,
                              TypeCMND = string.IsNullOrEmpty(a.CMND) ? "0" : "01",
                              Status = a.Status
                          })
                          .Where(x => x.Account == request.keyWord && x.Status == 1
                          ).ToList();

            lst2 = resultBank.Select(x => new SearchCustomerResponseModel()
            {
                CifCode = x.CifCode,
                CustomerName = x.Name,
                BankCode = x.BankCode,
                CustomerPhone = x.Phone,
                IdentifierNo = !string.IsNullOrEmpty(x.IDNumber) ? x.IDNumber : !string.IsNullOrEmpty(x.CMND) ? x.CMND : !string.IsNullOrEmpty(x.GPLX) ? x.GPLX : !string.IsNullOrEmpty(x.Passport) ? x.Passport : x.OtherId,
                IdentifierType = !string.IsNullOrEmpty(x.IDNumber) ? "CCCD" : !string.IsNullOrEmpty(x.CMND) ? "CMND" : !string.IsNullOrEmpty(x.GPLX) ? "GPLX (chỉ dùng cho vay bằng tài sản)" : !string.IsNullOrEmpty(x.Passport) ? "Hộ chiếu" : "Chứng minh công an/quân đội",
                VirtualBankAccount = x.Account
            }).ToList();

            var resultPhone = (from a in _context.CustomerProfiles
                               join c in _context.CustomerPhone on a.ID equals c.CustomerID into phone
                               join b in _context.CustomerBanks on a.ID equals b.CustomerID into bank
                               from d in phone.DefaultIfEmpty()
                               from e in bank.DefaultIfEmpty()
                               select new
                              {
                                  Id = a.ID,
                                  IDNumber = a.IDNumber,
                                  CMND = a.CMND,
                                  GPLX = a.GPLX,
                                  Passport = a.Passport,
                                  OtherId = a.OtherId,
                                  Phone = d.PhoneNumber,
                                  CifCode = a.CIFCODE,
                                  Account = e.Account,
                                  BankCode = e.BankCode,
                                  Name = a.Name,
                                  TypeCMND = string.IsNullOrEmpty(a.CMND) ? "0" : "01",
                                  Status = a.Status
                              })
                         .Where(x => x.Phone == request.keyWord && x.Status == 1
                         ).ToList();

            lst3 = resultPhone.Select(x => new SearchCustomerResponseModel()
            {
                CifCode = x.CifCode,
                CustomerName = x.Name,
                BankCode = x.BankCode,
                VirtualBankAccount = x.Account,
                CustomerPhone = x.Phone,
                IdentifierNo = !string.IsNullOrEmpty(x.IDNumber) ? x.IDNumber : !string.IsNullOrEmpty(x.CMND) ? x.CMND : !string.IsNullOrEmpty(x.GPLX) ? x.GPLX : !string.IsNullOrEmpty(x.Passport) ? x.Passport : x.OtherId,
                IdentifierType = !string.IsNullOrEmpty(x.IDNumber) ? "CCCD" : !string.IsNullOrEmpty(x.CMND) ? "CMND" : !string.IsNullOrEmpty(x.GPLX) ? "GPLX (chỉ dùng cho vay bằng tài sản)" : !string.IsNullOrEmpty(x.Passport) ? "Hộ chiếu" : "Chứng minh công an/quân đội",
            }).ToList();

            var result = lst.Concat(lst2).Concat(lst3).ToList();

            return result;
        }

        public CustomerIdentifier GetCustomerIdentifierByIdType(string idType, int customerId)
        {
            return _unitOfWork.GetRepository<CustomerIdentifier>().Query(x => x.IDType == idType && x.Status == (int)EStatus.Activated && x.CustomerID == customerId)?.FirstOrDefault();
        }
        public string ValidateInputUpdateOrCreate(ref bool isvalid, CIFRequest item)
        {
            string pattern = string.Empty;
            string mess = string.Empty;

            if (item.profile == null)
            {
                mess = "Thiếu thông tin khách hàng";
                isvalid = true;
            }
            // validate ngày sinh
            if (item.profile.Birthday == null)
            {
                mess += !string.IsNullOrEmpty(mess) ? "; Ngày sinh không được để trống" : "Ngày sinh không được để trống";
                isvalid = true;
            }
            else
            {
                if (item.profile.Birthday > DateTime.Now)
                {
                    mess += !string.IsNullOrEmpty(mess) ? "; Ngày sinh phải nhỏ hơn ngày hiện tại" : "Ngày sinh phải nhỏ hơn ngày hiện tại";
                    isvalid = true;
                }
                var today = DateTime.Today;
                var age = today.Year - item.profile.Birthday.Value.Year;
                if (age < 16)
                {
                    mess += !string.IsNullOrEmpty(mess) ? "; Tuổi KH không được nhỏ hơn 16 tuổi" : "Tuổi KH không được nhỏ hơn 16 tuổi";
                    isvalid = true;
                }
            }
            // validate giấy tờ tùy thân
            if (string.IsNullOrEmpty(item.profile.IDNumber) && string.IsNullOrEmpty(item.profile.CMND) && string.IsNullOrEmpty(item.profile.Passport)
                && string.IsNullOrEmpty(item.profile.GPLX) && string.IsNullOrEmpty(item.profile.OtherId))
            {
                mess += !string.IsNullOrEmpty(mess) ? "; Số giấy tờ tùy thân không được để trống" : "Số giấy tờ tùy thân không được để trống";
                isvalid = true;
            }
            else
            {
                if (!string.IsNullOrEmpty(item.profile.IDNumber))
                {
                    pattern = @"^[0-9]{12}";
                    Regex rg = new Regex(pattern);
                    if (!rg.IsMatch(item.profile.IDNumber.Trim()) || item.profile.IDNumber.Trim().Length != 12)
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Sai định dạng số CCCD" : "Sai định dạng số CCCD";
                        isvalid = true;
                    }
                    if (item.profile.IDDate == null)
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp CCCD không được để trống" : "Ngày cấp CCCD không được để trống";
                        isvalid = true;
                    }
                    else
                    {
                        if (item.profile.IDDate > DateTime.Now)
                        {
                            mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp CCCD không được lớn hơn ngày hiện tại" : "Ngày cấp CCCD không được lớn hơn ngày hiện tại";
                            isvalid = true;
                        }
                        else if (item.profile.Birthday != null && item.profile.IDDate.Value.Year - item.profile.Birthday.Value.Year <= 13.5)
                        {
                            mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp CCCD - Ngày sinh phải lớn hơn 13.5 tuổi (162 tháng)" : "Ngày cấp CCCD - Ngày sinh phải lớn hơn 13.5 tuổi (162 tháng)";
                            isvalid = true;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(item.profile.CMND))
                {
                    pattern = @"^[0-9]*$";
                    Regex rg = new Regex(pattern);
                    if (!rg.IsMatch(item.profile.CMND.Trim()) || (item.profile.CMND.Trim().Length != 9 && item.profile.CMND.Trim().Length != 12))
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Sai định dạng số CMND" : "Sai định dạng số CMND";
                        isvalid = true;
                    }
                    if (item.profile.CMNDDate == null)
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp CMND không được để trống" : "Ngày cấp CMND không được để trống";
                        isvalid = true;
                    }
                    else
                    {
                        if (item.profile.CMNDDate > DateTime.Now)
                        {
                            mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp CMND không được lớn hơn ngày hiện tại" : "Ngày cấp CMND không được lớn hơn ngày hiện tại";
                            isvalid = true;
                        }
                        else if (item.profile.Birthday != null && item.profile.CMNDDate.Value.Year - item.profile.Birthday.Value.Year <= 13.5)
                        {
                            mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp CMND - Ngày sinh phải lớn hơn 13.5 tuổi (162 tháng)" : "Ngày cấp CMND - Ngày sinh phải lớn hơn 13.5 tuổi (162 tháng)";
                            isvalid = true;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(item.profile.Passport))
                {
                    pattern = @"^[a-zA-Z]{1}[0-9]{7}";
                    Regex rg = new Regex(pattern);
                    if (!rg.IsMatch(item.profile.Passport.Trim()) || item.profile.Passport.Trim().Length != 8)
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Sai định dạng số Passport" : "Sai định dạng số Passport";
                        isvalid = true;
                    }
                    if (item.profile.PassportDate == null)
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp Hộ chiếu không được để trống" : "Ngày cấp hộ chiếu không được để trống";
                        isvalid = true;
                    }
                }
                if (!string.IsNullOrEmpty(item.profile.GPLX))
                {
                    if (item.profile.GPLX.Trim().Length < 8 || item.profile.GPLX.Trim().Length > 12)
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Sai định dạng số GPLX" : "Sai định dạng số GPLX";
                        isvalid = true;
                    }
                    if (item.profile.GPLXDate == null)
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp GPLX không được để trống" : "Ngày cấp GPLX không được để trống";
                        isvalid = true;
                    }
                }
            }

            // Validate số điện thoại
            if (!string.IsNullOrEmpty(item.profile.PrimaryPhone))
            {
                if (!string.IsNullOrEmpty(item.profile.SubPhone))
                {
                    var subphones = item.profile.SubPhone.Split(";");
                    if (subphones.Any())
                    {
                        var match = subphones.FirstOrDefault(x => x.Contains(item.profile.PrimaryPhone));
                        if (match != null)
                        {
                            mess = "Số chính và số phụ không được trùng nhau";
                            isvalid = true;
                        }

                    }
                }
                if (item.profile.PrimaryPhone.Trim().Length == 10)
                {
                    pattern = @"^(0[3|5|7|8|9])+([0-9]{8})";
                }
                else if (item.profile.PrimaryPhone.Trim().Length == 11)
                {
                    pattern = @"^(0[2])+([0-9]{9})";
                }

                Regex rg = new Regex(pattern);
                if (!rg.IsMatch(item.profile.PrimaryPhone.Trim()))
                {
                    mess += !string.IsNullOrEmpty(mess) ? "; Số điện thoại chính sai định dạng" : "Số điện thoại chính sai định dạng";
                    isvalid = true;
                }
            }
            if (!string.IsNullOrEmpty(item.profile.SubPhone))
            {
                var phoneArrReq = item.profile.SubPhone.Trim().Split(';').Where(c => c != null && c != "").ToArray();
                if (phoneArrReq.Count() > 0)
                {
                    for (int i = 0; i < phoneArrReq.Length; i++)
                    {
                        if (phoneArrReq[i].Trim().Length == 10)
                        {
                            pattern = @"^(0[3|5|7|8|9])+([0-9]{8})";
                        }
                        else if (phoneArrReq[i].Trim().Length == 11)
                        {
                            pattern = @"^(0[2])+([0-9]{9})";
                        }

                        Regex rg = new Regex(pattern);
                        if (!rg.IsMatch(phoneArrReq[i].Trim()))
                        {
                            mess += !string.IsNullOrEmpty(mess) ? "; Số điện thoại phụ sai định dạng" : "Số điện thoại phụ sai định dạng";
                            isvalid = true;
                        }
                    }
                }
            }
            if (item.profile.ClientType == ECustomerType.Business.GetCode() && item.companies != null && item.companies.Count > 0)
            {
                if (string.IsNullOrEmpty(item.companies[0].IdentityCode))
                {
                    mess += !string.IsNullOrEmpty(mess) ? "; Số ĐKKD không được để trống" : "Số ĐKKD không được để trống";
                    isvalid = true;
                }
            }
            return mess;
        }
        public string VerifyInputUpdateOrCreate(ref bool isvalid, VerifyModel item)
        {
            string pattern = string.Empty;
            string mess = string.Empty;

            if (item.profile == null)
            {
                mess = "Thiếu thông tin khách hàng";
                isvalid = true;
            }
            // validate ngày sinh
            if (item.profile.Birthday == null)
            {
                mess += !string.IsNullOrEmpty(mess) ? "; Ngày sinh không được để trống" : "Ngày sinh không được để trống";
                isvalid = true;
            }
            else
            {
                if (item.profile.Birthday > DateTime.Now)
                {
                    mess += !string.IsNullOrEmpty(mess) ? "; Ngày sinh phải nhỏ hơn ngày hiện tại" : "Ngày sinh phải nhỏ hơn ngày hiện tại";
                    isvalid = true;
                }
                var today = DateTime.Today;
                var age = today.Year - item.profile.Birthday.Value.Year;
                if (age < 16)
                {
                    mess += !string.IsNullOrEmpty(mess) ? "; Tuổi KH không được nhỏ hơn 16 tuổi" : "Tuổi KH không được nhỏ hơn 16 tuổi";
                    isvalid = true;
                }
            }
            // validate giấy tờ tùy thân
            if (string.IsNullOrEmpty(item.profile.IDNumber) && string.IsNullOrEmpty(item.profile.CMND) && string.IsNullOrEmpty(item.profile.Passport)
                && string.IsNullOrEmpty(item.profile.GPLX) && string.IsNullOrEmpty(item.profile.OtherId))
            {
                mess += !string.IsNullOrEmpty(mess) ? "; Số giấy tờ tùy thân không được để trống" : "Số giấy tờ tùy thân không được để trống";
                isvalid = true;
            }
            else
            {
                if (!string.IsNullOrEmpty(item.profile.IDNumber))
                {
                    pattern = @"^[0-9]{12}";
                    Regex rg = new Regex(pattern);
                    if (!rg.IsMatch(item.profile.IDNumber.Trim()) || item.profile.IDNumber.Trim().Length != 12)
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Sai định dạng số CCCD" : "Sai định dạng số CCCD";
                        isvalid = true;
                    }
                    if (item.profile.IDDate == null)
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp CCCD không được để trống" : "Ngày cấp CCCD không được để trống";
                        isvalid = true;
                    }
                    else
                    {
                        if (item.profile.IDDate > DateTime.Now)
                        {
                            mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp CCCD không được lớn hơn ngày hiện tại" : "Ngày cấp CCCD không được lớn hơn ngày hiện tại";
                            isvalid = true;
                        }
                        else if (item.profile.Birthday != null && item.profile.IDDate.Value.Year - item.profile.Birthday.Value.Year <= 13.5)
                        {
                            mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp CCCD - Ngày sinh phải lớn hơn 13.5 tuổi (162 tháng)" : "Ngày cấp CCCD - Ngày sinh phải lớn hơn 13.5 tuổi (162 tháng)";
                            isvalid = true;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(item.profile.CMND))
                {
                    pattern = @"^[0-9]*$";
                    Regex rg = new Regex(pattern);
                    if (!rg.IsMatch(item.profile.CMND.Trim()) || (item.profile.CMND.Trim().Length != 9 && item.profile.CMND.Trim().Length != 12))
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Sai định dạng số CMND" : "Sai định dạng số CMND";
                        isvalid = true;
                    }
                    if (item.profile.CMNDDate == null)
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp CMND không được để trống" : "Ngày cấp CMND không được để trống";
                        isvalid = true;
                    }
                    else
                    {
                        if (item.profile.CMNDDate > DateTime.Now)
                        {
                            mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp CMND không được lớn hơn ngày hiện tại" : "Ngày cấp CMND không được lớn hơn ngày hiện tại";
                            isvalid = true;
                        }
                        else if (item.profile.Birthday != null && item.profile.CMNDDate.Value.Year - item.profile.Birthday.Value.Year <= 13.5)
                        {
                            mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp CMND - Ngày sinh phải lớn hơn 13.5 tuổi (162 tháng)" : "Ngày cấp CMND - Ngày sinh phải lớn hơn 13.5 tuổi (162 tháng)";
                            isvalid = true;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(item.profile.Passport))
                {
                    pattern = @"^[a-zA-Z]{1}[0-9]{7}";
                    Regex rg = new Regex(pattern);
                    if (!rg.IsMatch(item.profile.Passport.Trim()) || item.profile.Passport.Trim().Length != 8)
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Sai định dạng số Passport" : "Sai định dạng số Passport";
                        isvalid = true;
                    }
                    if (item.profile.PassportDate == null)
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp Hộ chiếu không được để trống" : "Ngày cấp hộ chiếu không được để trống";
                        isvalid = true;
                    }
                }
                if (!string.IsNullOrEmpty(item.profile.GPLX))
                {
                    if (item.profile.GPLX.Trim().Length < 8 || item.profile.GPLX.Trim().Length > 12)
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Sai định dạng số GPLX" : "Sai định dạng số GPLX";
                        isvalid = true;
                    }
                    if (item.profile.GPLXDate == null)
                    {
                        mess += !string.IsNullOrEmpty(mess) ? "; Ngày cấp GPLX không được để trống" : "Ngày cấp GPLX không được để trống";
                        isvalid = true;
                    }
                }
            }

            // Validate số điện thoại
            if (!string.IsNullOrEmpty(item.profile.PrimaryPhone))
            {
                if (!string.IsNullOrEmpty(item.profile.SubPhone))
                {
                    var subphones = item.profile.SubPhone.Split(";");
                    if (subphones.Any())
                    {
                        var match = subphones.FirstOrDefault(x => x.Contains(item.profile.PrimaryPhone.Trim()));
                        if (match != null)
                        {
                            mess = "Số chính và số phụ không được trùng nhau";
                            isvalid = true;
                        }
                    }
                }

                if (item.profile.PrimaryPhone.Trim().Length == 10)
                {
                    pattern = @"^(0[3|5|7|8|9])+([0-9]{8})";
                }
                else if (item.profile.PrimaryPhone.Trim().Length == 11)
                {
                    pattern = @"^(0[2])+([0-9]{9})";
                }

                Regex rg = new Regex(pattern);
                if (!rg.IsMatch(item.profile.PrimaryPhone.Trim()))
                {
                    mess += !string.IsNullOrEmpty(mess) ? "; Số điện thoại chính sai định dạng" : "Số điện thoại chính sai định dạng";
                    isvalid = true;
                }
            }
            if (!string.IsNullOrEmpty(item.profile.SubPhone))
            {
                var phoneArrReq = item.profile.SubPhone.Trim().Split(';').Where(c => c != null && c != "").ToArray();
                if (phoneArrReq.Count() > 0)
                {
                    for (int i = 0; i < phoneArrReq.Length; i++)
                    {
                        if (phoneArrReq[i].Trim().Length == 10)
                        {
                            pattern = @"^(0[3|5|7|8|9])+([0-9]{8})";
                        }
                        else if (phoneArrReq[i].Trim().Length == 11)
                        {
                            pattern = @"^(0[2])+([0-9]{9})";
                        }

                        Regex rg = new Regex(pattern);
                        if (!rg.IsMatch(phoneArrReq[i].Trim()))
                        {
                            mess += !string.IsNullOrEmpty(mess) ? "; Số điện thoại phụ sai định dạng" : "Số điện thoại phụ sai định dạng";
                            isvalid = true;
                        }
                    }
                }
            }
            if (item.profile.ClientType == ECustomerType.Business.GetCode() && item.companies != null && item.companies.Count > 0)
            {
                if (string.IsNullOrEmpty(item.companies[0].IdentityCode))
                {
                    mess += !string.IsNullOrEmpty(mess) ? "; Số ĐKKD không được để trống" : "Số ĐKKD không được để trống";
                    isvalid = true;
                }
            }
            return mess;
        }
        private void UpdateCustomerIdentifier(CIFRequest item, string idType, string idNumber, int customerId)
        {
            if (item.profile == null || string.IsNullOrEmpty(idType) || customerId == 0)
                throw new HttpStatusException("UpdateCustomerIdentifier. Tham số đầu vào thiếu thông tin", ConstantResponseCode.INVALID_INPUT);

            var customerIdentifierIdnumber = GetCustomerIdentifierByIdType(idType, customerId);
            if (customerIdentifierIdnumber != null && customerIdentifierIdnumber.IDNumber != idNumber)
            {
                // Nếu căn cước công dân mới khác với số trên hệ thống, thì thực hiên inactive số cũ và thêm số mới
                // Thực hiện deactive số định danh cũ đi
                customerIdentifierIdnumber.Updated = DateTime.Now;
                customerIdentifierIdnumber.UpdatedUser = item.CashierCode;
                customerIdentifierIdnumber.Status = (int)EStatus.Deactivated;
                _unitOfWork.GetRepository<CustomerIdentifier>().Update(customerIdentifierIdnumber);
                _unitOfWork.Complete();
            }
            if (customerIdentifierIdnumber == null || customerIdentifierIdnumber.IDNumber != idNumber)
            {
                // Kiểm tra số định danh đã tồn tại dưới DB chưa
                var customerIdentifierExist = _unitOfWork.GetRepository<CustomerIdentifier>().Query(x => x.IDNumber == idNumber && x.IDType == idType).FirstOrDefault();
                if (customerIdentifierExist == null)
                {
                    // Thực hiện insert số định danh mới vào
                    AddCustomerIdentifier(item, idType, idNumber, customerId);
                }
            }
        }
        private void InsertCustomerIdentifier(CIFRequest item, string idType, string idNumber, int customerId)
        {
            if (string.IsNullOrEmpty(idNumber))
                return;

            if (item.profile == null || string.IsNullOrEmpty(idType) || customerId == null || customerId == 0)
                throw new HttpStatusException("UpdateCustomerIdentifier. Tham số đầu vào thiếu thông tin", ConstantResponseCode.INVALID_INPUT);

            AddCustomerIdentifier(item, idType, idNumber, customerId);
        }
        private void AddCustomerIdentifier(CIFRequest item, string idType, string idNumber, int customerId)
        {
            // Thực hiện insert số định danh mới vào
            var customerIdentifier = new CustomerIdentifier()
            {
                CustomerID = customerId,
                Address = item.profile.Address,
                CreatedUser = item.CashierCode,
                Created = DateTime.Now,
                Province = item.profile.ParentID,
                District = item.profile.RegionID,
                Ward = item.profile.WardID,
                Status = (int)EStatus.Activated,
                IDType = idType
            };
            if (idType == EIDType.CCCD.GetCode())
            {
                customerIdentifier.IDNumber = idNumber;
                customerIdentifier.IssueDate = item.profile.IDDate.Value;
                customerIdentifier.IssueOrganization = item.profile.IDPlace;
                customerIdentifier.IssuePlace = item.profile.IDPlace;
            }
            else if (idType == EIDType.CMND.GetCode())
            {
                customerIdentifier.IDNumber = idNumber;
                customerIdentifier.IssueDate = item.profile.CMNDDate.Value;
                customerIdentifier.IssueOrganization = item.profile.CMNDPlace;
                customerIdentifier.IssuePlace = item.profile.CMNDPlace;
            }
            else if (idType == EIDType.GPLX.GetCode())
            {
                customerIdentifier.IDNumber = idNumber;
                customerIdentifier.IssueDate = item.profile.GPLXDate.Value;
                customerIdentifier.IssueOrganization = item.profile.GPLXPlace;
                customerIdentifier.IssuePlace = item.profile.GPLXPlace;
            }
            else if (idType == EIDType.PASSPORT.GetCode())
            {
                customerIdentifier.IDNumber = idNumber;
                customerIdentifier.IssueDate = item.profile.PassportDate.Value;
                customerIdentifier.IssueOrganization = item.profile.PassportPlace;
                customerIdentifier.IssuePlace = item.profile.PassportPlace;
            }
            else if (idType == EIDType.OTHERS.GetCode())
            {
                customerIdentifier.IDNumber = idNumber;
                customerIdentifier.IssueDate = item.profile.OtherIDDate.Value;
                customerIdentifier.IssueOrganization = item.profile.OtherIDPlace;
                customerIdentifier.IssuePlace = item.profile.OtherIDPlace;
            }
            else if (idType == EIDType.DKKD.GetCode())
            {
                customerIdentifier.IDNumber = idNumber;
                customerIdentifier.IssueDate = item.companies[0].IdentityDate.Value;
                customerIdentifier.IssueOrganization = item.companies[0].IdentityPlace;
                customerIdentifier.IssuePlace = item.companies[0].IdentityPlace;
            }
            _unitOfWork.GetRepository<CustomerIdentifier>().Add(customerIdentifier);
            _unitOfWork.Complete();
        }
        private CustomerProfile MapperUpdateCustomerProfile(CustomerProfileRequestModel profileReq, CustomerProfile profile)
        {
            var newProfile = new CustomerProfile();
            newProfile.ID = profile.ID;
            newProfile.CustomerID = profileReq.CustomerID > 0 ? profileReq.CustomerID : profile.CustomerID;
            newProfile.SourceID = !string.IsNullOrEmpty(profileReq.SourceID) ? profileReq.SourceID : profile.SourceID;
            newProfile.IDDate = profileReq.IDDate != null ? profileReq.IDDate : profile.IDDate;
            newProfile.IDPlace = !string.IsNullOrEmpty(profileReq.IDPlace) ? profileReq.IDPlace : profile.IDPlace;
            newProfile.IDImg = !string.IsNullOrEmpty(profileReq.IDImg) ? profileReq.IDImg : profile.IDImg;
            newProfile.OtherNote = !string.IsNullOrEmpty(profileReq.OtherNote) ? profileReq.OtherNote : profile.OtherNote;
            newProfile.Rate = profileReq.Rate > 0 ? profileReq.Rate : profile.Rate;
            newProfile.Name = !string.IsNullOrEmpty(profileReq.Name) ? profileReq.Name : profile.Name;
            newProfile.Birthday = profileReq.Birthday != null ? profileReq.Birthday : profile.Birthday;
            newProfile.Gender = !string.IsNullOrEmpty(profileReq.Gender) ? profileReq.Gender : profile.Gender;
            newProfile.Job = !string.IsNullOrEmpty(profileReq.Job) ? profileReq.Job : profile.Job;
            newProfile.Email = !string.IsNullOrEmpty(profileReq.Email) ? profileReq.Email : profile.Email;
            newProfile.CompanyName = !string.IsNullOrEmpty(profileReq.CompanyName) ? profileReq.CompanyName : profile.CompanyName;
            newProfile.CompanyPhone = !string.IsNullOrEmpty(profileReq.CompanyPhone) ? profileReq.CompanyPhone : profile.CompanyPhone;
            newProfile.CompanyAddress = !string.IsNullOrEmpty(profileReq.CompanyAddress) ? profileReq.CompanyAddress : profile.CompanyAddress;
            newProfile.Status = profileReq.Status != null ? profileReq.Status : profile.Status;
            newProfile.Created = profileReq.Created != null ? profileReq.Created : profile.Created;
            newProfile.CreatedBy = profileReq.CreatedBy != null ? profileReq.CreatedBy : profile.CreatedBy;
            newProfile.Updated = profileReq.Updated != null ? profileReq.Updated : profile.Updated;
            newProfile.UpdatedBy = profileReq.UpdatedBy != null ? profileReq.UpdatedBy : profile.UpdatedBy;
            newProfile.GPLXDate = profileReq.GPLXDate != null ? profileReq.GPLXDate : profile.GPLXDate;
            newProfile.GPLXPlace = !string.IsNullOrEmpty(profileReq.GPLXPlace) ? profileReq.GPLXPlace : profile.GPLXPlace;
            newProfile.PassportDate = profileReq.PassportDate != null ? profileReq.PassportDate : profile.PassportDate;
            newProfile.PassportPlace = !string.IsNullOrEmpty(profileReq.PassportPlace) ? profileReq.PassportPlace : profile.PassportPlace;
            newProfile.CMNDDate = profileReq.CMNDDate != null ? profileReq.CMNDDate : profile.CMNDDate;
            newProfile.CMNDPlace = !string.IsNullOrEmpty(profileReq.CMNDPlace) ? profileReq.CMNDPlace : profile.CMNDPlace;
            newProfile.OtherIDDate = profileReq.OtherIDDate != null ? profileReq.OtherIDDate : profile.OtherIDDate;
            newProfile.OtherIDPlace = !string.IsNullOrEmpty(profileReq.OtherIDPlace) ? profileReq.OtherIDPlace : profile.OtherIDPlace;
            newProfile.JobType = !string.IsNullOrEmpty(profileReq.JobType) ? profileReq.JobType : profile.JobType;
            newProfile.IsBlackList = profileReq.IsBlackList != null ? profileReq.IsBlackList : profile.IsBlackList;
            newProfile.LastActive = profileReq.LastActive != null ? profileReq.LastActive : profile.LastActive;
            newProfile.MobileDeviceIds = !string.IsNullOrEmpty(profileReq.MobileDeviceIds) ? profileReq.MobileDeviceIds : profile.MobileDeviceIds;
            newProfile.Phone = profile.Phone;
            newProfile.CMND = !string.IsNullOrEmpty(profileReq.CMND) ? profileReq.CMND : profile.CMND;
            newProfile.Address = !string.IsNullOrEmpty(profileReq.Address) ? profileReq.Address : profile.Address;
            newProfile.CustomerINDX = !string.IsNullOrEmpty(profileReq.CustomerINDX) ? profileReq.CustomerINDX : profile.CustomerINDX;
            newProfile.Passport = !string.IsNullOrEmpty(profileReq.Passport) ? profileReq.Passport : profile.Passport;
            newProfile.IDNumber = !string.IsNullOrEmpty(profileReq.IDNumber) ? profileReq.IDNumber : profile.IDNumber;
            newProfile.GPLX = !string.IsNullOrEmpty(profileReq.GPLX) ? profileReq.GPLX : profile.GPLX;
            newProfile.OtherId = !string.IsNullOrEmpty(profileReq.OtherId) ? profileReq.OtherId : profile.OtherId;
            newProfile.RegionID = !string.IsNullOrEmpty(profileReq.RegionID) ? profileReq.RegionID : profile.RegionID;
            newProfile.ParentID = !string.IsNullOrEmpty(profileReq.ParentID) ? profileReq.ParentID : profile.ParentID;
            newProfile.WardID = !string.IsNullOrEmpty(profileReq.WardID) ? profileReq.WardID : profile.WardID;
            newProfile.Income = !string.IsNullOrEmpty(profileReq.Income) ? profileReq.Income : profile.Income;
            newProfile.Married = !string.IsNullOrEmpty(profileReq.Married) ? profileReq.Married : profile.Married;
            newProfile.Child = !string.IsNullOrEmpty(profileReq.Child) ? profileReq.Child : profile.Child;
            newProfile.ShopCode = !string.IsNullOrEmpty(profileReq.ShopCode) ? profileReq.ShopCode : profile.ShopCode;
            newProfile.HouseholdParentID = !string.IsNullOrEmpty(profileReq.HouseholdParentID) ? profileReq.HouseholdParentID : profile.HouseholdParentID;
            newProfile.HouseholdRegionID = !string.IsNullOrEmpty(profileReq.HouseholdRegionID) ? profileReq.HouseholdRegionID : profile.HouseholdRegionID;
            newProfile.HouseholdAddress = !string.IsNullOrEmpty(profileReq.HouseholdAddress) ? profileReq.HouseholdAddress : profile.HouseholdAddress;
            newProfile.CurrentAddressRegionID = !string.IsNullOrEmpty(profileReq.CurrentAddressRegionID) ? profileReq.CurrentAddressRegionID : profile.CurrentAddressRegionID;
            newProfile.CurrentAddressParentID = !string.IsNullOrEmpty(profileReq.CurrentAddressParentID) ? profileReq.CurrentAddressParentID : profile.CurrentAddressParentID;
            newProfile.CurrentAddress = !string.IsNullOrEmpty(profileReq.CurrentAddress) ? profileReq.CurrentAddress : profile.CurrentAddress;
            newProfile.Facebook = !string.IsNullOrEmpty(profileReq.Facebook) ? profileReq.Facebook : profile.Facebook;
            newProfile.Zalo = !string.IsNullOrEmpty(profileReq.Zalo) ? profileReq.Zalo : profile.Zalo;
            newProfile.StayType = !string.IsNullOrEmpty(profileReq.StayType) ? profileReq.StayType : profile.StayType;
            newProfile.StayShared = profileReq.StayShared > 0 ? profileReq.StayShared : profile.StayShared;
            newProfile.StayTimeType = profileReq.StayTimeType > 0 ? profileReq.StayTimeType : profile.StayTimeType;
            newProfile.StayTime = !string.IsNullOrEmpty(profileReq.StayTime) ? profileReq.StayTime : profile.StayTime;
            newProfile.WorkCompanyName = !string.IsNullOrEmpty(profileReq.WorkCompanyName) ? profileReq.WorkCompanyName : profile.WorkCompanyName;
            newProfile.WorkCompanyPhone = !string.IsNullOrEmpty(profileReq.WorkCompanyPhone) ? profileReq.WorkCompanyPhone : profile.WorkCompanyPhone;
            newProfile.Salary = profileReq.Salary != null ? profileReq.Salary : profile.Salary;
            newProfile.SalaryType = !string.IsNullOrEmpty(profileReq.SalaryType) ? profileReq.SalaryType : profile.SalaryType;
            newProfile.MarriedPhone = !string.IsNullOrEmpty(profileReq.MarriedPhone) ? profileReq.MarriedPhone : profile.MarriedPhone;
            newProfile.MarriedWork = !string.IsNullOrEmpty(profileReq.MarriedWork) ? profileReq.MarriedWork : profile.MarriedWork;
            newProfile.RelativesName1 = !string.IsNullOrEmpty(profileReq.RelativesName1) ? profileReq.RelativesName1 : profile.RelativesName1;
            newProfile.RelativesPhone1 = !string.IsNullOrEmpty(profileReq.RelativesPhone1) ? profileReq.RelativesPhone1 : profile.RelativesPhone1;
            newProfile.RelativesName2 = !string.IsNullOrEmpty(profileReq.RelativesName2) ? profileReq.RelativesName2 : profile.RelativesName2;
            newProfile.RelativesPhone2 = !string.IsNullOrEmpty(profileReq.RelativesPhone2) ? profileReq.RelativesPhone2 : profile.RelativesPhone2;
            newProfile.NeighborName1 = !string.IsNullOrEmpty(profileReq.NeighborName1) ? profileReq.NeighborName1 : profile.NeighborName1;
            newProfile.NeighborName2 = !string.IsNullOrEmpty(profileReq.NeighborName2) ? profileReq.NeighborName2 : profile.NeighborName2;
            newProfile.FriendName = !string.IsNullOrEmpty(profileReq.FriendName) ? profileReq.FriendName : profile.FriendName;
            newProfile.FriendPhone = !string.IsNullOrEmpty(profileReq.FriendPhone) ? profileReq.FriendPhone : profile.FriendPhone;
            newProfile.WorkCompanyAddress = !string.IsNullOrEmpty(profileReq.WorkCompanyAddress) ? profileReq.WorkCompanyAddress : profile.WorkCompanyAddress;
            newProfile.WorkTimeAtCompany = !string.IsNullOrEmpty(profileReq.WorkTimeAtCompany) ? profileReq.WorkTimeAtCompany : profile.WorkTimeAtCompany;
            newProfile.Position = !string.IsNullOrEmpty(profileReq.Position) ? profileReq.Position : profile.Position;
            newProfile.RelativesIdentityID = !string.IsNullOrEmpty(profileReq.RelativesIdentityID) ? profileReq.RelativesIdentityID : profile.RelativesIdentityID;
            newProfile.RelativesIdentityDate = profileReq.RelativesIdentityDate != null ? profileReq.RelativesIdentityDate : profile.RelativesIdentityDate;
            newProfile.RelativesIdentityPlace = !string.IsNullOrEmpty(profileReq.RelativesIdentityPlace) ? profileReq.RelativesIdentityPlace : profile.RelativesIdentityPlace;
            newProfile.RelativesDoB = profileReq.RelativesDoB != null ? profileReq.RelativesDoB : profile.RelativesDoB;
            newProfile.RelativesHouseHoldAddress = !string.IsNullOrEmpty(profileReq.RelativesHouseHoldAddress) ? profileReq.RelativesHouseHoldAddress : profile.RelativesHouseHoldAddress;
            newProfile.RelativesCurrentAddress = !string.IsNullOrEmpty(profileReq.RelativesCurrentAddress) ? profileReq.RelativesCurrentAddress : profile.RelativesCurrentAddress;
            newProfile.RelativesName = !string.IsNullOrEmpty(profileReq.RelativesName) ? profileReq.RelativesName : profile.RelativesName;
            newProfile.RelativesCompanyName = !string.IsNullOrEmpty(profileReq.RelativesCompanyName) ? profileReq.RelativesCompanyName : profile.RelativesCompanyName;
            newProfile.RelativesCompanyPhone = !string.IsNullOrEmpty(profileReq.RelativesCompanyPhone) ? profileReq.RelativesCompanyPhone : profile.RelativesCompanyPhone;
            newProfile.RelativesCompanyAddress = !string.IsNullOrEmpty(profileReq.RelativesCompanyAddress) ? profileReq.RelativesCompanyAddress : profile.RelativesCompanyAddress;
            newProfile.RelativesPosition = !string.IsNullOrEmpty(profileReq.RelativesPosition) ? profileReq.RelativesPosition : profile.RelativesPosition;
            newProfile.RelativesWorkTimeAtCompany = profileReq.RelativesWorkTimeAtCompany > 0 ? profileReq.RelativesWorkTimeAtCompany : profile.RelativesWorkTimeAtCompany;
            newProfile.RelativesSalary = profileReq.RelativesSalary != null ? profileReq.RelativesSalary : profile.RelativesSalary;
            newProfile.RelativesSalaryType = !string.IsNullOrEmpty(profileReq.RelativesSalaryType) ? profileReq.RelativesSalaryType : profile.RelativesSalaryType;
            newProfile.PaperType = !string.IsNullOrEmpty(profileReq.PaperType) ? profileReq.PaperType : profile.PaperType;
            newProfile.PaperTypeNote = !string.IsNullOrEmpty(profileReq.PaperTypeNote) ? profileReq.PaperTypeNote : profile.PaperTypeNote;
            newProfile.WorkName = !string.IsNullOrEmpty(profileReq.WorkName) ? profileReq.WorkName : profile.WorkName;
            newProfile.RelativesType1 = !string.IsNullOrEmpty(profileReq.RelativesType1) ? profileReq.RelativesType1 : profile.RelativesType1;
            newProfile.RelativesType2 = !string.IsNullOrEmpty(profileReq.RelativesType2) ? profileReq.RelativesType2 : profile.RelativesType2;
            newProfile.RelativesTypeNote1 = !string.IsNullOrEmpty(profileReq.RelativesTypeNote1) ? profileReq.RelativesTypeNote1 : profile.RelativesTypeNote1;
            newProfile.RelativesTypeNote2 = !string.IsNullOrEmpty(profileReq.RelativesTypeNote2) ? profileReq.RelativesTypeNote2 : profile.RelativesTypeNote2;
            newProfile.HouseholdWardID = !string.IsNullOrEmpty(profileReq.HouseholdWardID) ? profileReq.HouseholdWardID : profile.HouseholdWardID;
            newProfile.CurrentAddressWardID = !string.IsNullOrEmpty(profileReq.CurrentAddressWardID) ? profileReq.CurrentAddressWardID : profile.CurrentAddressWardID;
            newProfile.POR = !string.IsNullOrEmpty(profileReq.POR) ? profileReq.POR : profile.POR;
            newProfile.PayrollDate = profileReq.PayrollDate > 0 ? profileReq.PayrollDate : profile.PayrollDate;
            newProfile.SettlementDate = profileReq.SettlementDate > 0 ? profileReq.SettlementDate : profile.SettlementDate;
            newProfile.GracePeriod = profileReq.GracePeriod > 0 ? profileReq.GracePeriod : profile.GracePeriod;
            newProfile.Customer_Score = !string.IsNullOrEmpty(profileReq.Customer_Score) ? profileReq.Customer_Score : profile.Customer_Score;
            newProfile.CompanyParentID = !string.IsNullOrEmpty(profileReq.CompanyParentID) ? profileReq.CompanyParentID : profile.CompanyParentID;
            newProfile.CompanyRegionID = !string.IsNullOrEmpty(profileReq.CompanyRegionID) ? profileReq.CompanyRegionID : profile.CompanyRegionID;
            newProfile.CompanyWardID = !string.IsNullOrEmpty(profileReq.CompanyWardID) ? profileReq.CompanyWardID : profile.CompanyWardID;
            newProfile.DocumentVerification = !string.IsNullOrEmpty(profileReq.DocumentVerification) ? profileReq.DocumentVerification : profile.DocumentVerification;
            newProfile.CareerType = !string.IsNullOrEmpty(profileReq.CareerType) ? profileReq.CareerType : profile.CareerType;
            newProfile.LongLat = !string.IsNullOrEmpty(profileReq.LongLat) ? profileReq.LongLat : profile.LongLat;
            newProfile.Range = !string.IsNullOrEmpty(profileReq.Range) ? profileReq.Range : profile.Range;
            newProfile.Reason = !string.IsNullOrEmpty(profileReq.Reason) ? profileReq.Reason : profile.Reason;
            newProfile.FailType = !string.IsNullOrEmpty(profileReq.FailType) ? profileReq.FailType : profile.FailType;
            newProfile.Note = !string.IsNullOrEmpty(profileReq.Note) ? profileReq.Note : profile.Note;
            newProfile.ReasonNote = !string.IsNullOrEmpty(profileReq.ReasonNote) ? profileReq.ReasonNote : profile.ReasonNote;
            newProfile.CIFCODE = profile.CIFCODE;
            newProfile.CompanyID = profileReq.CompanyID > 0 ? profileReq.CompanyID : profile.CompanyID;
            newProfile.ClientType = !string.IsNullOrEmpty(profileReq.ClientType) ? profileReq.ClientType : profile.ClientType;
            newProfile.TypeNew = !string.IsNullOrEmpty(profileReq.TypeNew) ? profileReq.TypeNew : profile.TypeNew;
            newProfile.CIFCODE2 = profile.CIFCODE2;
            newProfile.RequestSystem = profile.RequestSystem;
            return newProfile;
        }
        private void ValidateIdentifier(string idType, string idNumber, int? customerId, string clientType)
        {
            if (clientType == ECustomerType.Personal.GetCode())
            {
                var isCustomerIdentifier = _unitOfWork.GetRepository<CustomerIdentifier>().Query(c => (c.IDNumber == idNumber)
                                                                                                                && c.Status == (int)EStatus.Activated
                                                                                                                && (string.IsNullOrEmpty(idType) || c.IDType == idType)
                                                                                                                && (customerId == null || c.CustomerID != customerId)).FirstOrDefault();
                if (isCustomerIdentifier != null)
                {
                    string phoneStr1 = "";
                    var phone = _unitOfWork.GetRepository<CustomerPhone>().Query(x => x.CustomerID == isCustomerIdentifier.CustomerID && x.Status == (int)EStatus.Activated && x.IsPrimary == 1).FirstOrDefault();

                    var isProfileCmnd = _unitOfWork.GetRepository<CustomerProfile>().Query(c => c.ID == isCustomerIdentifier.CustomerID).FirstOrDefault();
                    if (isProfileCmnd != null && isProfileCmnd.Phone != null && isProfileCmnd.Phone != "")
                    {
                        var phoneArr = isProfileCmnd.Phone.Split(',').Where(c => c != null && c != "").ToArray();
                        phoneStr1 = phone != null ? phone.PhoneNumber : phoneArr[0];
                    }
                    string message = "Thông tin Mã định danh: " + idNumber + " bị trùng với Khách Hàng: " + isProfileCmnd.Name + ", Số điện thoại: " + phoneStr1 + ", Mã Khách Hàng: " + isProfileCmnd.CIFCODE + ". Vui lòng kiểm tra lại!!!";
                    //int statusCode = ConstantResponseCode.DUPLICATED_RECORD;
                    var jsonObject = new ResultBase()
                    {
                        CifCode = new List<string>(),
                        Message = message,
                        Code = ConstantResponseCode.DUPLICATED_RECORD
                    };
                    jsonObject.CifCode.Add(isProfileCmnd.CIFCODE);

                    throw new HttpStatusException(JsonConvert.SerializeObject(jsonObject), ConstantResponseCode.DUPLICATED_RECORD);
                }
                else
                {
                    var isCustomerProfile = _unitOfWork.GetRepository<CustomerProfile>().Query(c => (c.CMND == idNumber || c.IDNumber == idNumber || c.Passport == idNumber || c.GPLX == idNumber || c.OtherId == idNumber) && c.Status == (int)EStatus.Activated && (clientType == null || c.ClientType == clientType) && (customerId == null || c.ID != customerId)).FirstOrDefault();

                    if (isCustomerProfile != null)
                    {
                        string phoneStr1 = "";
                        if (isCustomerProfile.Phone != null && isCustomerProfile.Phone != "")
                        {
                            var phoneArr = isCustomerProfile.Phone.Split(';').Where(c => c != null && c != "").ToArray();
                            phoneStr1 = phoneArr[0];
                        }

                        string message = "Thông tin Mã định danh: " + idNumber + " bị trùng với Khách Hàng: " + isCustomerProfile.Name + ", Số điện thoại: " + phoneStr1 + ", Mã Khách Hàng: " + isCustomerProfile.CIFCODE + ". Vui lòng kiểm tra lại!!!";
                        var jsonObject = new ResultBase()
                        {
                            CifCode = new List<string>(),
                            Message = message,
                            Code = ConstantResponseCode.DUPLICATED_RECORD
                        };
                        jsonObject.CifCode.Add(isCustomerProfile.CIFCODE);

                        throw new HttpStatusException(JsonConvert.SerializeObject(jsonObject), ConstantResponseCode.DUPLICATED_RECORD);
                    }
                }
            }
        }
        private void ValidatePhone(string primaryPhone, string subPhones, int? customerId, string clientType, string marriedPhone)
        {
            if (!string.IsNullOrEmpty(primaryPhone))
            {
                primaryPhone = primaryPhone.Trim();
                if (clientType == ECustomerType.Personal.GetCode())
                {
                    // Check trùng số điện thoại chính
                    var isPhoneCustomerProfile = _unitOfWork
                                        .GetRepository<CustomerProfile>()
                                        .Query(
                                            c => c.Phone.StartsWith(primaryPhone) && c.Status == (int)EStatus.Activated && c.ClientType == clientType && (customerId == null || c.ID != customerId)
                                        ).FirstOrDefault();
                    if (isPhoneCustomerProfile != null)
                    {
                        string message = "Số điện thoại chính: " + primaryPhone + " bị trùng với Khách Hàng: " + isPhoneCustomerProfile.Name + ", Mã Khách Hàng: " + isPhoneCustomerProfile.CIFCODE + ". Vui lòng kiểm tra lại!!!";
                        var jsonObject = new ResultBase()
                        {
                            CifCode = new List<string>(),
                            Message = message,
                            Code = ConstantResponseCode.DUPLICATED_RECORD
                        };
                        jsonObject.CifCode.Add(isPhoneCustomerProfile.CIFCODE);

                        throw new HttpStatusException(JsonConvert.SerializeObject(jsonObject), ConstantResponseCode.DUPLICATED_RECORD);

                    }
                }
            }
        }
        public CIFVerifyResponse CifVerifyUpdateOrCreate(VerifyModel request)
        {
            if (request == null || request.profile == null)
            {
                return new CIFVerifyResponse()
                {
                    StatusCode = ConstantResponseCode.INVALID_INPUT,
                    Message = "Thiếu thông tin khách hàng. Vui lòng kiểm tra lại"
                };
            }
            // Validate format data
            var isvalid = false;
            var mess = VerifyInputUpdateOrCreate(ref isvalid, request);
            if (isvalid)
            {
                return new CIFVerifyResponse()
                {
                    StatusCode = ConstantResponseCode.INVALID_INPUT,
                    Message = mess
                };
            }

            if ((request.profile.ClientType == ECustomerType.Personal.GetCode() && request.companies != null && request.companies.Any())
                || (request.profile.ClientType == ECustomerType.Business.GetCode() && !request.companies.Any()))
            {
                return new CIFVerifyResponse()
                {
                    StatusCode = ConstantResponseCode.INVALID_INPUT,
                    Message = request.profile.ClientType == ECustomerType.Personal.GetCode() ? ConstantResponseMessage.MSG_INDIVIDUAL : ConstantResponseMessage.MSG_COMPANY
                };
            }
            var customerProfile = new CustomerProfile();
            customerProfile = null;
            if (!string.IsNullOrEmpty(request.profile.CIFCODE))
            {
                customerProfile = _unitOfWork.GetRepository<CustomerProfile>().Query(x => x.CIFCODE == request.profile.CIFCODE && x.Status == (int)EStatus.Activated && x.ClientType == request.profile.ClientType).FirstOrDefault();
                if (customerProfile == null)
                {
                    return new CIFVerifyResponse()
                    {
                        StatusCode = ConstantResponseCode.RECORD_NOT_FOUND,
                        Message = "Không tồn tại khách hàng này trên hệ thống CIF. Vui lòng kiểm tra lại !",
                        CifCode = request.profile.CIFCODE,
                    };
                }

                // Validate Họ tên + ngày sinh, ID + Type, Primary Phone
                if (request.profile.RequestSystem != ERequestSystem.UICif.GetCode())
                {
                    if (!string.IsNullOrEmpty(customerProfile.Name) && !string.IsNullOrEmpty(request.profile.Name) && request.profile.Name.Trim().ToLower() != customerProfile.Name.Trim().ToLower())
                    {
                        return new CIFVerifyResponse()
                        {
                            StatusCode = ConstantResponseCode.INVALID_INPUT,
                            Message = "Không cho phép cập nhật Họ tên khách hàng. Vui lòng kiểm tra lại",
                            CifCode = request.profile.CIFCODE,
                        };
                    }
                    if (request.profile.Birthday != null && customerProfile.Birthday != null && customerProfile.Birthday.Value.Date != request.profile.Birthday.Value.Date)
                    {
                        return new CIFVerifyResponse()
                        {
                            StatusCode = ConstantResponseCode.INVALID_INPUT,
                            Message = "Không cho phép cập nhật ngày sinh của khách hàng. Vui lòng kiểm tra lại",
                            CifCode = request.profile.CIFCODE,
                        };
                    }
                    if ((!string.IsNullOrEmpty(request.profile.CMND) && !string.IsNullOrEmpty(customerProfile.CMND)
                        && request.profile.CMND.Trim().ToLower() != customerProfile.CMND.Trim().ToLower() && customerProfile.CMND.Trim().Length == request.profile.CMND.Trim().Length)
                        || (!string.IsNullOrEmpty(request.profile.IDNumber) && !string.IsNullOrEmpty(customerProfile.IDNumber)
                        && request.profile.IDNumber.Trim().ToLower() != customerProfile.IDNumber.Trim().ToLower() && customerProfile.IDNumber.Trim().Length == request.profile.IDNumber.Trim().Length)
                        || (!string.IsNullOrEmpty(request.profile.Passport) && !string.IsNullOrEmpty(customerProfile.Passport)
                        && request.profile.Passport.Trim().ToLower() != customerProfile.Passport.Trim().ToLower() && customerProfile.Passport.Trim().Length == request.profile.Passport.Trim().Length)
                        || (!string.IsNullOrEmpty(request.profile.GPLX) && !string.IsNullOrEmpty(customerProfile.GPLX)
                        && request.profile.GPLX.Trim().ToLower() != customerProfile.GPLX.Trim().ToLower() && customerProfile.GPLX.Trim().Length == request.profile.GPLX.Trim().Length)
                        || (!string.IsNullOrEmpty(request.profile.OtherId) && !string.IsNullOrEmpty(customerProfile.OtherId)
                        && request.profile.OtherId.ToLower() != customerProfile.OtherId.ToLower() && customerProfile.OtherId.Trim().Length == request.profile.OtherId.Trim().Length))
                    {
                        return new CIFVerifyResponse()
                        {
                            StatusCode = ConstantResponseCode.INVALID_INPUT,
                            Message = "Không cho phép cập nhật số giấy tờ định danh. Vui lòng kiểm tra lại",
                            CifCode = request.profile.CIFCODE,
                        };
                    }
                    if (!string.IsNullOrEmpty(request.profile.PrimaryPhone) && !string.IsNullOrEmpty(customerProfile.Phone))
                    {
                        string[] splitPhone = customerProfile.Phone.Trim().Split(";");
                        if (splitPhone.Any() && !string.IsNullOrEmpty(splitPhone[0].Trim()) && request.profile.PrimaryPhone.Trim() != splitPhone[0].Trim())
                        {
                            return new CIFVerifyResponse()
                            {
                                StatusCode = ConstantResponseCode.INVALID_INPUT,
                                Message = "Không cho phép cập nhật số điện thoại chính của KH. Vui lòng kiểm tra lại",
                                CifCode = request.profile.CIFCODE,
                            };
                        }
                    }
                }

                // Validate CMND
                if (!string.IsNullOrEmpty(request.profile.CMND))
                {
                    var valid = VerifyIdentifier(EIDType.CMND.GetCode(), request.profile.CMND, customerProfile.ID, request.profile.ClientType, request.profile.CIFCODE);
                    if (valid != null)
                    {
                        return valid;
                    }
                }
                // Validate CCCD
                if (!string.IsNullOrEmpty(request.profile.IDNumber))
                {
                    var valid = VerifyIdentifier(EIDType.CCCD.GetCode(), request.profile.IDNumber, customerProfile.ID, request.profile.ClientType, request.profile.CIFCODE);
                    if (valid != null)
                    {
                        return valid;
                    }
                }

                // Validate Passport
                if (!string.IsNullOrEmpty(request.profile.Passport))
                {
                    var valid = VerifyIdentifier(EIDType.PASSPORT.GetCode(), request.profile.Passport, customerProfile.ID, request.profile.ClientType, request.profile.CIFCODE);
                    if (valid != null)
                    {
                        return valid;
                    }
                }

                // Validate GPLX
                if (!string.IsNullOrEmpty(request.profile.GPLX))
                {
                    var valid = VerifyIdentifier(EIDType.GPLX.GetCode(), request.profile.GPLX, customerProfile.ID, request.profile.ClientType, request.profile.CIFCODE);
                    if (valid != null)
                    {
                        return valid;
                    }
                }

                // Validate OTHER
                if (!string.IsNullOrEmpty(request.profile.OtherId))
                {
                    var valid = VerifyIdentifier(EIDType.OTHERS.GetCode(), request.profile.OtherId, customerProfile.ID, request.profile.ClientType, request.profile.CIFCODE);
                    if (valid != null)
                    {
                        return valid;
                    }
                }

                // Validate phone
                if (!string.IsNullOrEmpty(request.profile.PrimaryPhone))
                {
                    var valid = VerifyPhone(request.profile.PrimaryPhone, customerProfile.ID, request.profile.ClientType, request.profile.CIFCODE);
                    if (valid != null)
                    {
                        return valid;
                    }
                }
                if (request.companies != null && request.companies.Count > 0)
                {
                    var company = request.companies[0];
                    var isCompany = _unitOfWork.GetRepository<Company>()
                                    .Query(c => c.Name.Trim() == company.Name.Trim() && c.IdentityCode.Trim() == company.IdentityCode.Trim())
                                    .FirstOrDefault();
                    if (isCompany == null)
                    {
                        return new CIFVerifyResponse()
                        {
                            StatusCode = ConstantResponseCode.RECORD_NOT_FOUND,
                            Message = ConstantResponseMessage.MSG_COMPANY_INVALID,
                            CifCode = request.profile.CIFCODE,
                        };
                    }

                    // Validate DKKD
                    if (!string.IsNullOrEmpty(company.IdentityCode))
                    {
                        var idType = EIDType.DKKD.GetCode();
                        var isCustomerIdentifier = _unitOfWork.GetRepository<CustomerIdentifier>().Query(c => (c.IDNumber == company.IdentityCode.Trim())
                                                                                                                    && c.Status == (int)EStatus.Activated
                                                                                                                    && c.IDType == idType
                                                                                                                    && c.CustomerID != customerProfile.ID).FirstOrDefault();
                        if (isCustomerIdentifier != null)
                        {
                            var isProfileCccd = _unitOfWork.GetRepository<CustomerProfile>().Query(c => c.ID == isCustomerIdentifier.CustomerID).FirstOrDefault();

                            string message = "Số đăng ký kinh doanh: " + company.IdentityCode + " bị trùng với Khách Hàng: " + isProfileCccd.Name + ", Mã Khách Hàng: " + isProfileCccd.CIFCODE + ". Vui lòng kiểm tra lại!!!";
                            return new CIFVerifyResponse()
                            {
                                StatusCode = ConstantResponseCode.DUPLICATED_RECORD,
                                Message = message,
                                CifCode = request.profile.CIFCODE,
                            };
                        }
                    }
                }
            }
            else
            {

                // Validate CMND
                if (!string.IsNullOrEmpty(request.profile.CMND))
                {
                    var valid = VerifyIdentifier(null, request.profile.CMND, null, request.profile.ClientType, null);
                    if (valid != null)
                    {
                        return valid;
                    }
                }
                // Validate CCCD
                if (!string.IsNullOrEmpty(request.profile.IDNumber))
                {
                    var valid = VerifyIdentifier(null, request.profile.IDNumber, null, request.profile.ClientType, null);
                    if (valid != null)
                    {
                        return valid;
                    }
                }

                // Validate Passport
                if (!string.IsNullOrEmpty(request.profile.Passport))
                {
                    var valid = VerifyIdentifier(null, request.profile.Passport, null, request.profile.ClientType, null);
                    if (valid != null)
                    {
                        return valid;
                    }
                }

                // Validate GPLX
                if (!string.IsNullOrEmpty(request.profile.GPLX))
                {
                    var valid = VerifyIdentifier(null, request.profile.GPLX, null, request.profile.ClientType, null);
                    if (valid != null)
                    {
                        return valid;
                    }
                }

                // Validate OTHER
                if (!string.IsNullOrEmpty(request.profile.OtherId))
                {
                    var valid = VerifyIdentifier(null, request.profile.OtherId, null, request.profile.ClientType, null);
                    if (valid != null)
                    {
                        return valid;
                    }
                }

                // Validate phone
                if (!string.IsNullOrEmpty(request.profile.PrimaryPhone))
                {
                    var valid = VerifyPhone(request.profile.PrimaryPhone, null, request.profile.ClientType, null);
                    if (valid != null)
                    {
                        return valid;
                    }
                }

                if (request.companies != null && request.companies.Count > 0)
                {
                    var company = request.companies[0];
                    var isCompany = _unitOfWork.GetRepository<Company>()
                                    .Query(c => c.Name.Trim() == company.Name.Trim() && c.IdentityCode.Trim() == company.IdentityCode.Trim())
                                    .FirstOrDefault();
                    if (isCompany != null)
                    {
                        return new CIFVerifyResponse()
                        {
                            StatusCode = ConstantResponseCode.RECORD_ALREADY_EXISTS,
                            Message = ConstantResponseMessage.MSG_COMPANY_INVALID_2
                        };
                    }
                }
            }
            return new CIFVerifyResponse()
            {
                StatusCode = ConstantResponseCode.SUCCESS,
                CifCode = request.profile.CIFCODE
            };
        }
        private CIFVerifyResponse VerifyIdentifier(string idType, string idNumber, int? customerId, string clientType, string cifCode)
        {
            if (clientType == ECustomerType.Personal.GetCode())
            {
                var isCustomerIdentifier = _unitOfWork.GetRepository<CustomerIdentifier>().Query(c => (c.IDNumber == idNumber)
                                                                                                                && c.Status == (int)EStatus.Activated
                                                                                                                && (string.IsNullOrEmpty(idType) || c.IDType == idType)
                                                                                                                && (customerId == null || c.CustomerID != customerId)).FirstOrDefault();
                if (isCustomerIdentifier != null)
                {
                    string phoneStr1 = "";
                    var phone = _unitOfWork.GetRepository<CustomerPhone>().Query(x => x.CustomerID == isCustomerIdentifier.CustomerID && x.Status == (int)EStatus.Activated && x.IsPrimary == 1).FirstOrDefault();
                    var isProfileCmnd = _unitOfWork.GetRepository<CustomerProfile>().Query(c => c.ID == isCustomerIdentifier.CustomerID).FirstOrDefault();
                    if (isProfileCmnd != null && isProfileCmnd.Phone != null && isProfileCmnd.Phone != "")
                    {
                        var phoneArr = isProfileCmnd.Phone.Split(',').Where(c => c != null && c != "").ToArray();
                        phoneStr1 = phone != null ? phone.PhoneNumber : phoneArr[0];
                    }
                    string message = "Thông tin Mã định danh: " + idNumber + " bị trùng với Khách Hàng: " + isProfileCmnd.Name + ", Số điện thoại: " + phoneStr1 + ", Mã Khách Hàng: " + isProfileCmnd.CIFCODE + ". Vui lòng kiểm tra lại!!!";
                    return new CIFVerifyResponse()
                    {
                        StatusCode = ConstantResponseCode.DUPLICATED_RECORD,
                        Message = message,
                        CifCode = cifCode,
                    };
                }
                else
                {
                    var isCustomerProfile = _unitOfWork.GetRepository<CustomerProfile>().Query(c => (c.CMND == idNumber || c.IDNumber == idNumber || c.Passport == idNumber || c.GPLX == idNumber || c.OtherId == idNumber) && c.Status == (int)EStatus.Activated && (clientType == null || c.ClientType == clientType) && (customerId == null || c.ID != customerId)).FirstOrDefault();

                    if (isCustomerProfile != null)
                    {
                        string phoneStr1 = "";
                        if (isCustomerProfile.Phone != null && isCustomerProfile.Phone != "")
                        {
                            var phoneArr = isCustomerProfile.Phone.Split(',').Where(c => c != null && c != "").ToArray();
                            phoneStr1 = phoneArr[0];
                        }

                        string message = "Thông tin Mã định danh: " + idNumber + " bị trùng với Khách Hàng: " + isCustomerProfile.Name + ", Số điện thoại: " + phoneStr1 + ", Mã Khách Hàng: " + isCustomerProfile.CIFCODE + ". Vui lòng kiểm tra lại!!!";
                        return new CIFVerifyResponse()
                        {
                            StatusCode = ConstantResponseCode.DUPLICATED_RECORD,
                            Message = message,
                            CifCode = cifCode,
                        };
                    }
                }
            }
            return null;
        }
        private CIFVerifyResponse VerifyPhone(string primaryPhone, int? customerId, string clientType, string cifCode)
        {
            string isProfileName = "";
            string isProfileCifCode = "";
            bool phoneVerify = false;

            if (clientType == ECustomerType.Personal.GetCode())
            {
                var isPhoneCustomerProfiles = _unitOfWork
                                    .GetRepository<CustomerProfile>()
                                    .Query(
                                        c => c.Phone.StartsWith(primaryPhone.Trim()) && c.Status == (int)EStatus.Activated && c.ClientType == clientType && c.ID != customerId
                                    ).ToList();
                if (isPhoneCustomerProfiles != null)
                {
                    foreach (var phone in isPhoneCustomerProfiles)
                    {
                        if (phone.Phone != null && phone.Phone != "")
                        {
                            var phoneArrRes = phone.Phone.Split(',').Where(c => c != null && c != "").ToArray();
                            var phoneRes = phoneArrRes[0];
                            if (primaryPhone == phoneRes)
                            {
                                isProfileName = phone.Name;
                                isProfileCifCode = phone.CIFCODE;
                                phoneVerify = true;
                                break;
                            }
                        }
                    }
                }
                if (phoneVerify == true)
                {
                    string message = "Số điện thoại chính: " + primaryPhone + " bị trùng với Khách Hàng: " + isProfileName + ", Mã Khách Hàng: " + isProfileCifCode + ". Vui lòng kiểm tra lại!!!";
                    return new CIFVerifyResponse()
                    {
                        StatusCode = ConstantResponseCode.DUPLICATED_RECORD,
                        Message = message,
                        CifCode = cifCode,
                    };
                }
            }
            return null;

        }
        public GetByTokenCifCodeResponseModel GetByTokenCifCode(string cifCode)
        {
            var profile = _unitOfWork.GetRepository<CustomerProfile>().Query(c => c.CIFCODE == cifCode && c.Status == (int)EStatus.Activated).FirstOrDefault();
            if (profile != null)
            {
                var result = MapperCustomerProfileToModel(profile);
                result.IdentifierInfors = new List<IdentifierInfor>();
                // Lấy tất cả file ảnh của khách hàng
                var files = _unitOfWork.GetRepository<CustomerFile>().Query(c => c.CustomerID == profile.ID && c.Status == (int)EStatus.Activated).ToList();
                // Lấy thông tin số định danh + đường dẫn ảnh
                // CCCD
                if (!string.IsNullOrEmpty(result.IDNumber))
                {
                    var cccdInfo = new IdentifierInfor()
                    {
                        IdNumber = result.IDNumber,
                        IdDate = result.IDDate,
                        IdType = EIDType.CCCD.GetCode(),
                        IdPlace = result.IDPlace,
                    };
                    // Lấy tất cả ảnh theo loại CCCD
                    var fileCCCDs = files.Where(x => x.FolderCode == EFolderPawnImage.CitizenID.GetCode() || x.FolderCode == EFolderPawnImage.FrontCitizenID.GetCode()
                                                    || x.FolderCode == EFolderPawnImage.BacksideCitizenID.GetCode()
                                                    || x.FolderCode == EFolderPawnImage.BacksideCitizenID_Business.GetCode()
                                                    || x.FolderCode == EFolderPawnImage.FrontCitizenID_Business.GetCode()
                                                    || x.FolderCode == EFolderPawnImage.BacksideCitizenID_Representative.GetCode()
                                                    || x.FolderCode == EFolderPawnImage.FrontCitizenID_Representative.GetCode()).OrderByDescending(x => x.Created);
                    cccdInfo.CustomerFileInfors = new List<CustomerFileInforModel>();
                    foreach (var file in fileCCCDs)
                    {
                        cccdInfo.CustomerFileInfors.Add(MapperCustomerFileToModel(file));
                    }
                    result.IdentifierInfors.Add(cccdInfo);
                }

                // CMND
                if (!string.IsNullOrEmpty(result.CMND))
                {
                    var cmndInfo = new IdentifierInfor()
                    {
                        IdNumber = result.CMND,
                        IdDate = result.CMNDDate,
                        IdType = EIDType.CMND.GetCode(),
                        IdPlace = result.CMNDPlace,
                    };
                    // Lấy tất cả ảnh theo loại CMND
                    var fileCMNDs = files.Where(x => x.FolderCode == EFolderPawnImage.CardID.GetCode() || x.FolderCode == EFolderPawnImage.FrontCardID.GetCode()
                                                    || x.FolderCode == EFolderPawnImage.BacksideCardID.GetCode()
                                                    || x.FolderCode == EFolderPawnImage.FrontCardID_Business.GetCode()
                                                    || x.FolderCode == EFolderPawnImage.BacksideCardID_Business.GetCode()
                                                    || x.FolderCode == EFolderPawnImage.BacksideCardID_Representative.GetCode()
                                                    || x.FolderCode == EFolderPawnImage.FrontCardID_Representative.GetCode()).OrderByDescending(x => x.Created);
                    cmndInfo.CustomerFileInfors = new List<CustomerFileInforModel>();
                    foreach (var file in fileCMNDs)
                    {
                        cmndInfo.CustomerFileInfors.Add(MapperCustomerFileToModel(file));
                    }
                    result.IdentifierInfors.Add(cmndInfo);
                }
                // Passport
                if (!string.IsNullOrEmpty(result.Passport))
                {
                    var passportInfo = new IdentifierInfor()
                    {
                        IdNumber = result.Passport,
                        IdDate = result.PassportDate,
                        IdType = EIDType.PASSPORT.GetCode(),
                        IdPlace = result.PassportPlace,
                    };
                    // Lấy tất cả ảnh theo loại Passport
                    var filePPs = files.Where(x => x.FolderCode == EFolderPawnImage.Passport_KHCN.GetCode()
                                                                    || x.FolderCode == EFolderPawnImage.Passport_KHDN.GetCode()).OrderByDescending(x => x.Created);
                    passportInfo.CustomerFileInfors = new List<CustomerFileInforModel>();
                    foreach (var file in filePPs)
                    {
                        passportInfo.CustomerFileInfors.Add(MapperCustomerFileToModel(file));
                    }
                    result.IdentifierInfors.Add(passportInfo);
                }
                // GPLX
                if (!string.IsNullOrEmpty(result.GPLX))
                {
                    var gplxInfo = new IdentifierInfor()
                    {
                        IdNumber = result.GPLX,
                        IdDate = result.GPLXDate,
                        IdType = EIDType.GPLX.GetCode(),
                        IdPlace = result.GPLXPlace,
                    };
                    // Lấy tất cả ảnh theo loại Passport
                    var filePPs = files.Where(x => x.FolderCode == EFolderPawnImage.GPLX_KHCN.GetCode()
                                                                    || x.FolderCode == EFolderPawnImage.GPLX_KHDN.GetCode()).OrderByDescending(x => x.Created);
                    gplxInfo.CustomerFileInfors = new List<CustomerFileInforModel>();
                    foreach (var file in filePPs)
                    {
                        gplxInfo.CustomerFileInfors.Add(MapperCustomerFileToModel(file));
                    }
                    result.IdentifierInfors.Add(gplxInfo);
                }
                // Other
                if (!string.IsNullOrEmpty(result.OtherId))
                {
                    var gplxInfo = new IdentifierInfor()
                    {
                        IdNumber = result.OtherId,
                        IdDate = result.OtherIDDate,
                        IdType = EIDType.OTHERS.GetCode(),
                        IdPlace = result.OtherIDPlace,
                    };
                    // Lấy tất cả ảnh theo loại Passport
                    var filePPs = files.Where(x => x.FolderCode == EFolderPawnImage.GPLX_KHCN.GetCode()
                                                                    || x.FolderCode == EFolderPawnImage.GPLX_KHDN.GetCode()).OrderByDescending(x => x.Created);
                    gplxInfo.CustomerFileInfors = new List<CustomerFileInforModel>();
                    foreach (var file in filePPs)
                    {
                        gplxInfo.CustomerFileInfors.Add(MapperCustomerFileToModel(file));
                    }
                    result.IdentifierInfors.Add(gplxInfo);
                }
                return result;
            }
            return null;
        }
        private GetByTokenCifCodeResponseModel MapperCustomerProfileToModel(CustomerProfile profile)
        {
            var newProfile = new GetByTokenCifCodeResponseModel();
            newProfile.ID = profile.ID;
            newProfile.CustomerID = profile.CustomerID;
            newProfile.SourceID = profile.SourceID;
            newProfile.IDDate = Utils.ConvertToUnixTimeStamp(profile.IDDate);
            newProfile.IDPlace = profile.IDPlace;
            newProfile.IDImg = profile.IDImg;
            newProfile.OtherNote = profile.OtherNote;
            newProfile.Rate = profile.Rate;
            newProfile.Name = profile.Name;
            newProfile.Gender = new Gender()
            {
                Code = profile.Gender,
                Name = profile.Gender == "01" ? "Nam" : "Nữ"
            };
            newProfile.Birthday = Utils.ConvertDateToUnixTimeStamp(profile.Birthday);
            newProfile.Job = profile.Job;
            newProfile.Email = profile.Email;
            newProfile.CompanyName = profile.CompanyName;
            newProfile.CompanyPhone = profile.CompanyPhone;
            newProfile.CompanyAddress = profile.CompanyAddress;
            newProfile.Status = profile.Status;
            newProfile.Created = Utils.ConvertToUnixTimeStamp(profile.Created);
            newProfile.CreatedBy = profile.CreatedBy;
            newProfile.Updated = Utils.ConvertToUnixTimeStamp(profile.Updated);
            newProfile.UpdatedBy = profile.UpdatedBy;
            newProfile.GPLXDate = Utils.ConvertToUnixTimeStamp(profile.GPLXDate);
            newProfile.GPLXPlace = profile.GPLXPlace;
            newProfile.PassportDate = Utils.ConvertToUnixTimeStamp(profile.PassportDate);
            newProfile.PassportPlace = profile.PassportPlace;
            newProfile.CMNDDate = Utils.ConvertToUnixTimeStamp(profile.CMNDDate);
            newProfile.CMNDPlace = profile.CMNDPlace;
            newProfile.OtherIDDate = Utils.ConvertToUnixTimeStamp(profile.OtherIDDate);
            newProfile.OtherIDPlace = profile.OtherIDPlace;
            newProfile.JobType = profile.JobType;
            newProfile.IsBlackList = profile.IsBlackList;
            newProfile.LastActive = Utils.ConvertToUnixTimeStamp(profile.LastActive);
            newProfile.MobileDeviceIds = profile.MobileDeviceIds;
            newProfile.Phone = profile.Phone;
            newProfile.CMND = profile.CMND;
            newProfile.Address = profile.Address;
            newProfile.CustomerINDX = profile.CustomerINDX;
            newProfile.Passport = profile.Passport;
            newProfile.IDNumber = profile.IDNumber;
            newProfile.GPLX = profile.GPLX;
            newProfile.OtherId = profile.OtherId;
            newProfile.RegionID = profile.RegionID;
            newProfile.ParentID = profile.ParentID;
            newProfile.WardID = profile.WardID;
            newProfile.Income = profile.Income;
            newProfile.Married = profile.Married;
            newProfile.Child = profile.Child;
            newProfile.ShopCode = profile.ShopCode;
            newProfile.HouseholdParentID = profile.HouseholdParentID;
            newProfile.HouseholdRegionID = profile.HouseholdRegionID;
            newProfile.HouseholdAddress = profile.HouseholdAddress;
            newProfile.CurrentAddressRegionID = profile.CurrentAddressRegionID;
            newProfile.CurrentAddressParentID = profile.CurrentAddressParentID;
            newProfile.CurrentAddress = profile.CurrentAddress;
            newProfile.Facebook = profile.Facebook;
            newProfile.Zalo = profile.Zalo;
            newProfile.StayType = profile.StayType;
            newProfile.WorkCompanyName = profile.WorkCompanyName;
            newProfile.WorkCompanyPhone = profile.WorkCompanyPhone;
            newProfile.MarriedPhone = profile.MarriedPhone;
            newProfile.MarriedWork = profile.MarriedWork;
            newProfile.RelativesName1 = profile.RelativesName1;
            newProfile.RelativesPhone1 = profile.RelativesPhone1;
            newProfile.RelativesName2 = profile.RelativesName2;
            newProfile.RelativesPhone2 = profile.RelativesPhone2;
            newProfile.NeighborName1 = profile.NeighborName1;
            newProfile.NeighborName2 = profile.NeighborName2;
            newProfile.FriendName = profile.FriendName;
            newProfile.FriendPhone = profile.FriendPhone;
            newProfile.WorkCompanyAddress = profile.WorkCompanyAddress;
            newProfile.WorkTimeAtCompany = profile.WorkTimeAtCompany;
            newProfile.Position = profile.Position;
            newProfile.RelativesIdentityID = profile.RelativesIdentityID;
            newProfile.RelativesIdentityDate = Utils.ConvertToUnixTimeStamp(profile.RelativesIdentityDate);
            newProfile.RelativesIdentityPlace = profile.RelativesIdentityPlace;
            newProfile.RelativesDoB = profile.RelativesDoB;
            newProfile.RelativesHouseHoldAddress = profile.RelativesHouseHoldAddress;
            newProfile.RelativesCurrentAddress = profile.RelativesCurrentAddress;
            newProfile.RelativesName = profile.RelativesName;
            newProfile.RelativesCompanyName = profile.RelativesCompanyName;
            newProfile.RelativesCompanyPhone = profile.RelativesCompanyPhone;
            newProfile.RelativesCompanyAddress = profile.RelativesCompanyAddress;
            newProfile.RelativesPosition = profile.RelativesPosition;
            newProfile.RelativesWorkTimeAtCompany = profile.RelativesWorkTimeAtCompany;
            newProfile.RelativesSalary = profile.RelativesSalary;
            newProfile.RelativesSalaryType = profile.RelativesSalaryType;
            newProfile.PaperType = profile.PaperType;
            newProfile.PaperTypeNote = profile.PaperTypeNote;
            newProfile.WorkName = profile.WorkName;
            newProfile.RelativesType1 = profile.RelativesType1;
            newProfile.RelativesType2 = profile.RelativesType2;
            newProfile.RelativesTypeNote1 = profile.RelativesTypeNote1;
            newProfile.RelativesTypeNote2 = profile.RelativesTypeNote2;
            newProfile.HouseholdWardID = profile.HouseholdWardID;
            newProfile.CurrentAddressWardID = profile.CurrentAddressWardID;
            newProfile.Customer_Score = profile.Customer_Score;
            newProfile.CompanyParentID = profile.CompanyParentID;
            newProfile.CompanyRegionID = profile.CompanyRegionID;
            newProfile.CompanyWardID = profile.CompanyWardID;
            newProfile.DocumentVerification = profile.DocumentVerification;
            newProfile.CareerType = profile.CareerType;
            newProfile.LongLat = profile.LongLat;
            newProfile.Range = profile.Range;
            newProfile.Reason = profile.Reason;
            newProfile.FailType = profile.FailType;
            newProfile.Note = profile.Note;
            newProfile.ReasonNote = profile.ReasonNote;
            newProfile.CIFCODE = profile.CIFCODE;
            newProfile.CompanyID = profile.CompanyID;
            newProfile.ClientType = profile.ClientType;
            newProfile.TypeNew = profile.TypeNew;
            return newProfile;
        }
        private CustomerFileInforModel MapperCustomerFileToModel(CustomerFile customerFile)
        {
            return new CustomerFileInforModel()
            {
                FolderCode = customerFile.FolderCode,
                Description = customerFile.Description,
                Name = customerFile.Name,
                Path = customerFile.Path,
                Path2 = customerFile.Path2,
            };
        }
        public async Task<IEnumerable<SearchCustomerMobileItem>> SearchCustomerMobile(SearchCustomerMobileRequest request)
        {
            var data = await _unitOfWork.GetRepository<CustomerProfile>().Query(filter: x => (x.CMND == request.IdentifierCode || x.IDNumber == request.IdentifierCode) && (string.IsNullOrEmpty(request.Phone) || x.Phone.Contains(request.Phone)) && x.Status == 1).ToListAsync();
            if (data == null || data.Count == 0) return null;
            var model = data.Select(x => SearchCustomerMobileToModel(x));
            return model;
        }

        public SearchCustomerMobileItem SearchCustomerMobileToModel(CustomerProfile model)
        {
            return new SearchCustomerMobileItem()
            {
                Birthday = model.Birthday.Value,
                Phone = model.Phone,
                CifCode = model.CIFCODE,
                IdentifierNo = !string.IsNullOrEmpty(model.IDNumber) ? model.IDNumber : model.CMND,
                IdentifierType = !string.IsNullOrEmpty(model.IDNumber) ? "CCCD" : "CMND",
                Name = model.Name
            };
        }
        public async Task<SearchPrimaryPhoneByCifCodeModel> SearchPrimaryPhoneByCifCode(string cifCode)
        {
            if (string.IsNullOrEmpty(cifCode)) throw new HttpStatusException(ConstantResponseMessage.MSG_INPUT_NOTFOUND, ConstantResponseCode.INVALID_INPUT);
            var customerProfile = _unitOfWork.GetRepository<CustomerProfile>().Query(x => x.CIFCODE == cifCode && x.Status == (int)EStatus.Activated).FirstOrDefault();
            // Validate CifCode
            if (customerProfile == null) throw new HttpStatusException("Không tồn tại khách hàng này trên hệ thống CIF. Vui lòng kiểm tra lại !", ConstantResponseCode.RECORD_NOT_FOUND);
            if (string.IsNullOrEmpty(customerProfile.Phone))
                return new SearchPrimaryPhoneByCifCodeModel()
                {
                    ClientType = customerProfile.ClientType,
                    PhoneNumber = customerProfile.Phone
                };
            var phoneArrRes = customerProfile.Phone.Split(';').Where(c => c != null && c != "").ToArray();
            var phonePrimary = string.Empty;
            if (phoneArrRes.Length > 0)
                return new SearchPrimaryPhoneByCifCodeModel()
                {
                    ClientType = customerProfile.ClientType,
                    PhoneNumber = phoneArrRes[0].Trim()
                };
            else
                return new SearchPrimaryPhoneByCifCodeModel()
                {
                    ClientType = customerProfile.ClientType,
                    PhoneNumber = string.Empty
                };

        }
        public IEnumerable<CustomerProfileResponse> Search(string identifyCode, string identifyType, string CustomerName, string Birthday, string Account, string ClientType, string phone, string cifCode)
        {
            var items = _unitOfWork.GetRepository<CustomerProfileResponse>().Search(identifyCode, identifyType, CustomerName, Birthday, Account, ClientType, phone, cifCode);
            items = items.ToList();
            foreach (var itemFolder in items)
            {
                if (itemFolder.CompanyID != null)
                {
                    var company = _unitOfWork.GetRepository<Company>().Query(c => c.ID == (int)itemFolder.CompanyID).ToList();
                    itemFolder.Companies = company;
                }
                // get list customerFile
                itemFolder.CustomerFiles = new List<CustomerFile>();
                var customerFiles = _unitOfWork.GetRepository<CustomerFile>().Query(c => c.CustomerID == itemFolder.ID && c.Status == (int)EStatus.Activated).OrderByDescending(x => x.Created).ToList();
                itemFolder.CustomerFiles.AddRange(customerFiles);
            }
            return items;
        }
        private void ValidateInputData(CIFRequest item)
        {
            if (item.profile.RequestSystem != ERequestSystem.Los.GetCode() && item.profile.RequestSystem != ERequestSystem.UICif.GetCode())
            {
                throw new HttpStatusException(ConstantResponseMessage.MSG_SOURCE_INVALID, ConstantResponseCode.SOURCE_INVALID);
            }
            if (item == null || item.profile == null)
            {
                throw new HttpStatusException(ConstantResponseMessage.MSG_PROFILE_NOTFOUND, ConstantResponseCode.INVALID_INPUT);
            }
            if (item.profile.ClientType == ECustomerType.Personal.GetCode() && item.companies != null)
            {
                throw new HttpStatusException(ConstantResponseMessage.MSG_INDIVIDUAL, ConstantResponseCode.INVALID_INPUT);
            }
            if (item.profile.ClientType == ECustomerType.Business.GetCode() && (item.companies == null || !item.companies.Any()))
            {
                throw new HttpStatusException(ConstantResponseMessage.MSG_COMPANY, ConstantResponseCode.INVALID_INPUT);
            }
        }

        public async Task<List<CifIntoCCMResponseModel>> GetListCustomerByTime(List<string> lstCif)
        {


            //var day = Convert.ToDateTime(date.Date);
            var customerProfile = await _context.CustomerProfiles.AsNoTracking().Select(x => new CifIntoCCMResponseModel()
            {
                CifCode = x.CIFCODE,
                Phone = x.Phone,
                Name = x.Name,
                Status = x.Status,
                Zalo = x.Zalo
            }).Where(x => lstCif.Contains(x.CifCode) && x.Status == (int)EStatus.Activated).ToListAsync();
            // var customerBank = await _context.CustomerBanks.AsNoTracking().Where(x => x.Created.Value >= date || x.Updated.Value >= date).ToListAsync();
           // var lst = customerProfile.Select(x => CifIntoCCMResponseModel(x));
            return customerProfile;
        }
        public Customer CifIntoCCMResponseModel(CustomerProfile profile)
        {
            return new Customer()
            {
                CifCode = profile.CIFCODE,
                CreatedDate = profile.Created,
                Name = profile.Name,
                Phone = profile.Phone,
                UpdatedDate = profile.Updated,
                Zalo = profile.Zalo
            };
        }
    }
    public class Slots
    {
        public string SlotName { get; set; }
        public DateTime SlotDate { get; set; }
    }
}
