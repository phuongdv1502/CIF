using CIFService.Common;
using CIFService.Common.SendMail.Model;
using CIFService.Common.Utils;
using CIFService.Entities;
using CIFService.Entities.Models;
using CIFService.Entities.Models.Request;
using CIFService.Entities.Models.Response;
using CIFService.Repositories;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static CIFService.Common.Utils.EnumHelper;

namespace CIFService.Business
{
    public class CustomerFileBusiness : ICustomerFileBusiness
    {
        private readonly IUnitOfWork _unitOfWork;
        //private readonly IConnectionMultiplexer _multiplexer;
        //private readonly IDistributedCache _distributedCache;
        //private readonly IConfiguration _configuration;

        //public CustomerFileBusiness(IUnitOfWork unitOfWork, IConnectionMultiplexer multiplexer, IDistributedCache distributedCache, IConfiguration configuration)
        public CustomerFileBusiness(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            //_multiplexer = multiplexer;
            //_distributedCache = distributedCache;
            //_configuration = configuration;
        }

        public bool Add(CustomerFile item)
        {
            var ret = _unitOfWork.GetRepository<CustomerFile>().Add(item);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            //delete all cache 
            //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_CustomerFile");

            return true;
        }
        public bool Update(CustomerFile item)
        {
            var ret = _unitOfWork.GetRepository<CustomerFile>().Update(item);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            //delete all cache 
            //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_CustomerFile");

            return true;
        }
        public bool UpdateOrCreate(FileRequest item)
        {
            if (item.CifCode != null && item.Files.Count > 0)
            {
                var profile = _unitOfWork.GetRepository<CustomerProfile>().Query(c => c.CIFCODE == item.CifCode).FirstOrDefault();
                if (profile != null)
                {
                    // Delete file not exist
                    var files = _unitOfWork.GetRepository<CustomerFile>().Query(c => c.CustomerID == profile.ID).ToList();
                    foreach (var file in files)
                    {
                        var checkFile = item.Files.FirstOrDefault(c => c.Name == file.Name && c.Path == file.Path);
                        if (checkFile == null)
                        {
                            file.Status = (int)EStatus.Deactivated;
                            file.Updated = DateTime.Now;
                            _unitOfWork.GetRepository<CustomerFile>().Update(file);
                            _unitOfWork.Complete();
                        }
                    }
                    foreach (var file in item.Files)
                    {
                        var isFile = _unitOfWork.GetRepository<CustomerFile>()
                            .Query(c => c.CustomerID == profile.ID && c.Name == file.Name && c.Path == file.Path && c.Status == (int)EStatus.Activated)
                            .FirstOrDefault();
                        if (isFile == null)
                        {
                            // với ảnh nhân thân (ảnh chân dung, CCCD, CMND) thì deactive ảnh cũ đi, insert ảnh mới
                            if (file.FolderCode == EFolderPawnImage.Selfie.GetCode() || file.FolderCode == EFolderPawnImage.CardID.GetCode()|| file.FolderCode == EFolderPawnImage.CitizenID.GetCode()
                                || file.FolderCode == EFolderPawnImage.FrontCitizenID.GetCode() || file.FolderCode == EFolderPawnImage.BacksideCitizenID.GetCode()
                                || file.FolderCode == EFolderPawnImage.FrontCardID.GetCode() || file.FolderCode == EFolderPawnImage.BacksideCardID.GetCode()
                                || file.FolderCode == EFolderPawnImage.BacksideCardID_CitizenID.GetCode() || file.FolderCode == EFolderPawnImage.FrontCardID_CitizenID.GetCode()
                                || file.FolderCode == EFolderPawnImage.FrontCardID_Business.GetCode() || file.FolderCode == EFolderPawnImage.BacksideCardID_Business.GetCode()
                                || file.FolderCode == EFolderPawnImage.FrontCitizenID_Business.GetCode() || file.FolderCode == EFolderPawnImage.BacksideCitizenID_Business.GetCode()
                                || file.FolderCode == EFolderPawnImage.FrontCardID_Representative.GetCode() || file.FolderCode == EFolderPawnImage.BacksideCitizenID_Representative.GetCode()
                                || file.FolderCode == EFolderPawnImage.FrontCitizenID_Representative.GetCode() || file.FolderCode == EFolderPawnImage.BacksideCitizenID_Representative.GetCode()
                                || file.FolderCode == EFolderPawnImage.OtherID.GetCode())
                            {
                                var fileByFolderCode = _unitOfWork.GetRepository<CustomerFile>().Query(c => c.FolderCode == file.FolderCode && c.CustomerID == profile.ID && c.Status == (int)EStatus.Activated).FirstOrDefault();
                                if (fileByFolderCode != null)
                                {
                                    fileByFolderCode.Status = (int)EStatus.Deactivated;
                                    fileByFolderCode.Updated = DateTime.Now;
                                    _unitOfWork.GetRepository<CustomerFile>().Update(file);
                                }
                            }
                            file.CustomerID = profile.ID;
                            file.Status = (int)EStatus.Activated;
                            file.Created = DateTime.Now;
                            _unitOfWork.GetRepository<CustomerFile>().Add(file);
                            _unitOfWork.Complete();
                        }
                    }
                }
            }
            return true;
        }
        public bool Delete(long id)
        {
            var ret = _unitOfWork.GetRepository<CustomerFile>().Delete(id);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            //delete all cache 
            //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_CustomerFile");

            return true;
        }
        public CustomerFile Get(long id)
        {
            //var keyCache = string.Format("CIF_CustomerFile_GetByCustomerID_{0}", customerId);
            //var item = _distributedCache.GetOrSetCacheAsync(keyCache, () => _unitOfWork.GetRepository<CustomerFile>().GetByCustomerID(customerId).FirstOrDefault(), _configuration);

            var item = _unitOfWork.GetRepository<CustomerFile>().Get(id);
            return item;
        }
        public IEnumerable<CustomerFile> GetByCustomerID(long customerId)
        {
            var items = _unitOfWork.GetRepository<CustomerFile>().GetByCustomerID(customerId);
            return items.ToList();
        }
        public IEnumerable<CustomerFile> GetPaging(out int totalPage, Dictionary<string, string> conditions, int currentPage = 0, int pageSize = 50)
        {
            var items = _unitOfWork.GetRepository<CustomerFile>().QueryPaging(x => 1 == 1, currentPage, pageSize, out totalPage, string.Empty);
            return items.ToList();
        }

        public IEnumerable<CustomerFileResponse> GetCustomerFiles(string cifCode, string folderCode)
        {
            var items = _unitOfWork.GetRepository<CustomerFileResponse>().GetCustomerFiles(cifCode, folderCode);
            return items.ToList();
        }
        public IEnumerable<CustomerFileByFolderCodesResponse> GetCustomerFileByListFolderCode(CustomerFileByFolderCodeRequest request)
        {
            var results = new List<CustomerFileByFolderCodesResponse>();
            var customerFiles = new List<CustomerFile>();
            if (!string.IsNullOrEmpty(request.CifCode) && request.FolderCodes != null && request.FolderCodes.Any())
            {
                var customer = _unitOfWork.GetRepository<CustomerProfile>().Query(x => x.CIFCODE == request.CifCode).FirstOrDefault();
                customerFiles = _unitOfWork.GetRepository<CustomerFile>().Query(x => request.FolderCodes.Contains(x.FolderCode) 
                                                                                        && x.CustomerID == customer.ID 
                                                                                        && x.Status == (int)EStatus.Activated).ToList();


            }
            else if (string.IsNullOrEmpty(request.CifCode) && request.FolderCodes != null && request.FolderCodes.Any())
            {
                customerFiles = _unitOfWork.GetRepository<CustomerFile>().Query(x => request.FolderCodes.Contains(x.FolderCode) && x.Status == (int)EStatus.Activated).ToList();
            }
            else if (!string.IsNullOrEmpty(request.CifCode) && (request.FolderCodes == null || !request.FolderCodes.Any()))
            {
                var customer = _unitOfWork.GetRepository<CustomerProfile>().Query(x => x.CIFCODE == request.CifCode).FirstOrDefault();
                customerFiles = _unitOfWork.GetRepository<CustomerFile>().Query(x => x.CustomerID == customer.ID
                                                                                        && x.Status == (int)EStatus.Activated).ToList();
            }
            foreach (var file in customerFiles)
            {
                var item = new CustomerFileByFolderCodesResponse()
                {
                    CustomerID = file.CustomerID,
                    FolderCode = file.FolderCode,
                    Code = file.Code,
                    Created = Utils.ConvertToUnixTimeStamp(file.Created),
                    CreatedBy = file.CreatedBy,
                    Description = file.Description,
                    FileType = file.FileType,
                    Name = file.Name,
                    Path = file.Path,
                    Path2 = file.Path2,
                    Status = file.Status,
                    Updated = Utils.ConvertToUnixTimeStamp(file.Updated),
                    UpdatedBy = file.UpdatedBy,
                };
                results.Add(item);
            }
            return results;
        }
    }
}
