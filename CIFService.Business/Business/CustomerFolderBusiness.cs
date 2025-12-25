using CIFService.Business.IBusiness;
using CIFService.Entities.Models;
using CIFService.Entities.Models.Response;
using CIFService.Repositories;
using CIFService.Repositories.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIFService.Business.Business
{
    public class CustomerFolderBusiness : ICustomerFolderBusiness
    {
        private readonly IUnitOfWork _unitOfWork;
        public CustomerFolderBusiness(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }



        public async Task<List<CustomerFolderResponse>> GetListFolder(string assetCategoryCode, int pawnId, string customerType)
        {
            try
            {
                this.GetAssetCategoryCode(ref assetCategoryCode);
                //List<CustomerFolder> result = new List<CustomerFolder>();
                //var foldersParent = _unitOfWork.GetRepository<CustomerFolder>().Query(x => x.Status != -1 && x.ParentCode == null).OrderBy(x => x.Order).ToList();
                //var foldersChild = _unitOfWork.FromSql<CustomerFolder>("SELECT * FROM `foldercategorycode` as fcc inner join folder as f ON fcc.FolderCode = f.Code LEFT JOIN pawnimage as pi ON fcc.FolderCode = pi.FolderCode where fcc.AssetCategoryCode = 17 GROUP BY fcc.id").ToList();
                //List<CustomerFolder> childFolder = _unitOfWork.GetRepository<CustomerFolder>().Query(c => c.ParentCode == null).ToList();
                List<CustomerFolder> parentFolder = _unitOfWork.GetRepository<CustomerFolder>().Query(c => c.ParentCode == null && c.CustomerType == customerType).ToList();
                List<CustomerFolderResponse> childFolder = _unitOfWork.GetRepository<CustomerFolderResponse>().GetFolder(assetCategoryCode, pawnId, customerType);
                var parentFolderResponses = parentFolder.Select(x => new CustomerFolderResponse
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Name,
                    NameEn = x.NameEn,
                    ParentCode = x.ParentCode,
                    Type = x.Type,
                    Status = x.Status,
                    Order = x.Order,
                    CustomerType = x.CustomerType
                }).ToList();

                var childFolderResponse = childFolder.Select(x => new CustomerFolderResponse
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Name,
                    NameEn = x.NameEn,
                    ParentCode = x.ParentCode,
                    Type = x.Type,
                    Status = x.Status,
                    Order = x.Order,
                    CustomerType = x.CustomerType,
                    PawnImageName = x.PawnImageName,
                    PawnImagePath = x.PawnImagePath
                }).ToList();

                foreach (var parent in parentFolderResponses)
                {
                    GetChil(parent, childFolderResponse);
                }
                return parentFolderResponses;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw e;
            }
        }

        private void GetAssetCategoryCode(ref string assetCategoryCode)
        {
            switch (assetCategoryCode)
            {
                case "17"://Đăng ký xe máy
                case "15"://Đăng ký ô tô
                case "05"://Ô tô
                case "01"://Xe máy
                    break;
                default:
                    assetCategoryCode = "khac";
                    break;
            }
        }

        private void GetChil(CustomerFolderResponse customerFolderResponse, List<CustomerFolderResponse> childFolderResponse)
        {
            foreach (var item in childFolderResponse)
            {
                if (item.ParentCode == customerFolderResponse.Code)
                {
                    customerFolderResponse.SubFolder.Add(item);
                    GetChil(item, childFolderResponse);
                }
            }
        }
    }
}
