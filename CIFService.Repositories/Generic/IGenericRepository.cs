using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace CIFService.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        T Get(long id);
        Task<T> GetAsyncById(long id);
        IQueryable<T> GetAll();
        /// <summary>
        /// Function use in the case Query have condition
        /// </summary>
        /// <param name="filter">Condition of query</param>
        /// <returns></returns>
        IQueryable<T> Query(Expression<Func<T, bool>> filter, bool enableTracking = false);
        IQueryable<T> QueryPaging(Expression<Func<T, bool>> predicate, int currentPage, int pageSize, out int totalPage, string sortFieldName, bool asc = false);
        IQueryable<T> QueryPaging(IQueryable<T> items, int currentPage, int pageSize, out int totalPage, string sortFieldName, bool asc = false);
        IQueryable<T> QueryConditions(Dictionary<string, string> predicate, int currentPage, int pageSize, out int totalPage, string sortFieldName, bool asc = false);
        //Task<IEnumerable<T>> GetAll();
        T Add(T entity);
        List<T> AddMulti(List<T> entity);
        bool Delete(dynamic id);
        bool DeleteMulti(List<T> entity);
        T Update(T entity);
        List<T> UpdateMulti(List<T> listItem);
        /// <summary>
        /// Query get one object and include another tables relationship
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="includes"></param>
        /// <returns></returns>
        T Find(Expression<Func<T, bool>> expression, params Expression<Func<T, object>>[] includes);
        /// <summary>
        /// Query by condition and include multiple tables relationship
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="includes"></param>
        /// <returns></returns>
        List<T> FindAll(Expression<Func<T, bool>> expression, params Expression<Func<T, object>>[] includes);
        T FindOneProc(string storedProcedureName, params object[] parameters);
        List<T> QuerySqlProc(string storedProcedureName, params object[] parameters);
        List<T> QuerySqlProcPaging(string storedProcedureName, out int total, params object[] parameters);
        List<T> QuerySql(string sql, params object[] parameters);
        int ExecuteSql(string sql, params object[] parameters);
    }
}
