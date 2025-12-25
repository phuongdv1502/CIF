using CIFService.Common;
using CIFService.Entities;
using CIFService.Entities.Models.Response;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;


namespace CIFService.Repositories
{
    public static class CustomerProfileRepositoryExtensions
    {
        public static IQueryable<T> GetByCustomerID<T>
                (this IGenericRepository<T> repo, long customerId) where T : CustomerProfile
        {
            return repo.Query(p => p.CustomerID == customerId);
        }
        public static List<T> GetPaging<T>
                (this IGenericRepository<T> repo, out int total, string conditions, string orderby = "", int currentPage = 1, int pageSize = 50) where T : CustomerProfile
        {

            return repo.QuerySqlProcPaging("cif_CustomerProfilePaging", out total
                , new MySqlParameter("ptotal", MySqlDbType.Int32) { Direction = ParameterDirection.Output }
                , new MySqlParameter("pcode", MySqlDbType.Text) { Direction = ParameterDirection.Output }
                , new MySqlParameter("pindex", MySqlDbType.Int32) { Value = currentPage, Direction = ParameterDirection.Input }
                , new MySqlParameter("psize", MySqlDbType.Int32) { Value = pageSize, Direction = ParameterDirection.Input }
                , new MySqlParameter("pwhere", MySqlDbType.Text) { Value = conditions, Direction = ParameterDirection.Input }
                , new MySqlParameter("porder", MySqlDbType.Text) { Value = orderby, Direction = ParameterDirection.Input }
            );
            
        }
        public static List<T> Search<T>
                (this IGenericRepository<T> repo, string identifyCode, string identifyType, string CustomerName = "", string Birthday = "", string ContactCode = "", string Account = "") where T : CustomerProfile
        {
            return repo.QuerySqlProc("cif_CustomerProfileSearch"
                //, new MySqlParameter("ptotal", MySqlDbType.Int32) { Direction = ParameterDirection.Output }
                //, new MySqlParameter("pcode", MySqlDbType.Text) { Direction = ParameterDirection.Output }
                , new  MySqlParameter("identifyCode", MySqlDbType.Text) { Value = identifyCode, Direction = ParameterDirection.Input }
                , new MySqlParameter("identifyType", MySqlDbType.Int32) { Value = int.Parse(identifyType), Direction = ParameterDirection.Input }
                , new MySqlParameter("Name", MySqlDbType.Text) { Value = CustomerName, Direction = ParameterDirection.Input }
                 , new MySqlParameter("Birthday", MySqlDbType.Text) { Value = Birthday, Direction = ParameterDirection.Input }
                  , new MySqlParameter("ContactCode", MySqlDbType.Text) { Value = ContactCode, Direction = ParameterDirection.Input }
                   , new MySqlParameter("Account", MySqlDbType.Text) { Value = Account, Direction = ParameterDirection.Input }
                );
        }
        
        public static IQueryable<T> GetByIdentity<T>
                (this IGenericRepository<T> repo, string identity) where T : CustomerProfile
        {
            return repo.Query(p => p.CMND == identity || p.GPLX == identity || p.Passport == identity || p.IDNumber == identity || p.OtherId == identity);
        }

        public static List<T> GetByIdentityAndName<T>
                (this IGenericRepository<T> repo, string identifyCode, string identifyType, string CustomerName = "", string Birthday = "", string ContactCode = "", string Account = "", string ClientType = "") where T : CustomerProfileResponse
        {
            return repo.QuerySqlProc("cif_GetCustomerProfileByIdentityAndName"
                , new MySqlParameter("identifyCode", MySqlDbType.Text) { Value = identifyCode }
                , new MySqlParameter("identifyType", MySqlDbType.Int32) { Value = int.Parse(identifyType) }
                , new MySqlParameter("Name", MySqlDbType.Text) { Value = CustomerName }
                 , new MySqlParameter("Birthday", MySqlDbType.Text) { Value = Birthday }
                  , new MySqlParameter("ContactCode", MySqlDbType.Text) { Value = ContactCode }
                   , new MySqlParameter("Account", MySqlDbType.Text) { Value = Account }
                   , new MySqlParameter("ClientType", MySqlDbType.Text) { Value = ClientType }
                );
        }

        public static List<T> FilterProfile<T>
                (this IGenericRepository<T> repo, string cifCode, string identifyCode, string identifyType = "", string customerName = "", string birthday = "") where T : CustomerProfileResponse
        {
            return repo.QuerySqlProc("cif_FilterProfile"
                , new MySqlParameter("cifCode", MySqlDbType.Text) { Value = cifCode }
                , new MySqlParameter("identifyCode", MySqlDbType.Text) { Value = identifyCode }
                , new MySqlParameter("identifyType", MySqlDbType.Text) { Value = identifyType }
                , new MySqlParameter("name", MySqlDbType.Text) { Value = customerName }
                , new MySqlParameter("birthday", MySqlDbType.Text) { Value = birthday }
            );
        }
        //
        public static List<T> FilterProfileV2<T>
        (this IGenericRepository<T> repo, string keyword, string customerName = "", string birthday = "") where T : CustomerProfileResponse
        {
            return repo.QuerySqlProc("cif_FilterProfileV2"
                , new MySqlParameter("keyword", MySqlDbType.Text) { Value = keyword }
                , new MySqlParameter("name", MySqlDbType.Text) { Value = customerName }
                , new MySqlParameter("birthday", MySqlDbType.Text) { Value = birthday }
            );
        }

        public static T Filter<T>(this IGenericRepository<T> repo, string cifCode, string identifyCode, string identifyType = "", string customerName = "", string birthday = "") where T : CustomerProfile
        {
            return repo.FindOneProc("cif_GetCIF"
                , new MySqlParameter("cifCode", MySqlDbType.Text) { Value = cifCode }
                , new MySqlParameter("identifyCode", MySqlDbType.Text) { Value = identifyCode }
                , new MySqlParameter("identifyType", MySqlDbType.Text) { Value = identifyType }
                , new MySqlParameter("name", MySqlDbType.Text) { Value = customerName }
                , new MySqlParameter("birthday", MySqlDbType.Text) { Value = birthday }
            );
        }

    }
}
