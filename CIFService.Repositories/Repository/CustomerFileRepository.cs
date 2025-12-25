using CIFService.Common;
using CIFService.Entities;
using CIFService.Entities.Models;
using CIFService.Entities.Models.Response;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Linq;


namespace CIFService.Repositories
{
    public static class CustomerFileRepositoryExtensions
    {
        public static IQueryable<T> GetByCustomerID<T>
                (this IGenericRepository<T> repo, long customerId) where T : CustomerFile
        {
            return repo.Query(p => p.CustomerID == customerId);
        }

        public static List<T> GetCustomerFiles<T> (this IGenericRepository<T> repo, string cifCode, string folderCode) where T : CustomerFileResponse
        {
            return repo.QuerySqlProc("cif_GetFile"
                , new MySqlParameter("cifCode", MySqlDbType.Text) { Value = cifCode }
                , new MySqlParameter("folderCode", MySqlDbType.Text) { Value = folderCode }
            );
        }
    }
}
