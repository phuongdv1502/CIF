using CIFService.Entities.Models;
using CIFService.Entities.Models.Request;
using CIFService.Entities.Models.Response;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CIFService.Repositories.Repository
{
    public static class CIFRepository
    {
        public static List<T> Search<T>
                (this IGenericRepository<T> repo, string identifyCode, string identifyType, string CustomerName = "", string Birthday = "", string Account = "", string ClientType = "", string phone = "", string cifCode = "") where T : CustomerProfileResponse
        {
            return repo.QuerySqlProc("cif_Search"
                , new MySqlParameter("identifyCode", MySqlDbType.Text) { Value = identifyCode }
                , new MySqlParameter("identifyType", MySqlDbType.Int32) { Value = !string.IsNullOrEmpty(identifyType) ? int.Parse(identifyType) : 0 }
                , new MySqlParameter("Name", MySqlDbType.Text) { Value = CustomerName }
                 , new MySqlParameter("Birthday", MySqlDbType.Text) { Value = Birthday }
                   , new MySqlParameter("Account", MySqlDbType.Text) { Value = Account }
                   , new MySqlParameter("ClientType", MySqlDbType.Text) { Value = ClientType }
                   , new MySqlParameter("phone", MySqlDbType.Text) { Value = phone }
                   , new MySqlParameter("cifCode", MySqlDbType.Text) { Value = cifCode }
                );
        }
    }
}
