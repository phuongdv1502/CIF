using CIFService.Common;
using CIFService.Entities;
using CIFService.Entities.Models;
using CIFService.Entities.Models.Response;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;


namespace CIFService.Repositories
{
    public static class CustomerFolderRepositoryExtensions
    {

        public static List<T> GetFolder<T>
                (this IGenericRepository<T> repo, string assetCategoryCode, int pawnId, string customerType) where T : CustomerFolderResponse
        {
            return repo.QuerySqlProc("cif_GetCustomerFolder"
                            , new MySqlParameter("assetCategoryCode", MySqlDbType.Text) { Value = assetCategoryCode }
                            , new MySqlParameter("pawnId", MySqlDbType.Int32) { Value = pawnId }
                            , new MySqlParameter("customerType", MySqlDbType.Text) { Value = customerType }
                        );
        }
        
    }
}
