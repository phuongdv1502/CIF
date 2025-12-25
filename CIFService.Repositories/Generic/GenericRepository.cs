using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Threading.Tasks;
using CIFService.Common.Utils;
using MySql.Data.MySqlClient;
using System.Data.Common;
using System.Reflection;
using System.Data;

namespace CIFService.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly CIFServiceDbContext _context;
        protected DbSet<T> Dbset;
        protected Database _database;

        public GenericRepository(CIFServiceDbContext context)
        {
            _context = context;
            Dbset = context.Set<T>();
            _database = context.Database;
        }

        public T Get(long id)
        {
            return Dbset.Find(id);
        }

        //public async Task<IEnumerable<T>> GetAll()
        //{
        //    return await _context.Set<T>().;
        //}

        public T Add(T entity)
        {
            return Dbset.Add(entity);
        }

        public bool Delete(dynamic id)
        {
            var entity = Get(id);
            if (entity == null)
            {
                return false;
            }
            Dbset.Remove(entity);
            return true;
        }

        public T Update(T entity)
        {
            var dbEntityEntry = _context.Entry(entity);
            if (dbEntityEntry.State == EntityState.Detached)
            {
                Dbset.Attach(entity);
            }
            _context.Entry(entity).State = EntityState.Modified;
            return entity;
        }

        public async Task<T> GetAsyncById(long id)
        {
            return await Dbset.FindAsync(id);
        }

        public IQueryable<T> GetAll()
        {
            return Dbset;
        }

        public IQueryable<T> Query(Expression<Func<T, bool>> filter, bool enableTracking = false)
        {
            return enableTracking ? Dbset.Where(filter) : Dbset.AsNoTracking().Where(filter);
        }

        public IQueryable<T> QueryPaging(Expression<Func<T, bool>> predicate, int currentPage, int pageSize, out int totalPage, string sortFieldName, bool asc = false)
        {
            if (string.IsNullOrEmpty(sortFieldName) || typeof(T).GetProperties().FirstOrDefault(c=>string.Equals(c.Name, sortFieldName.Trim())) == null)
            {
                sortFieldName = typeof(T).GetProperties().FirstOrDefault().Name;
            }

            currentPage = currentPage <= 0 ? 1 : currentPage;
            pageSize = pageSize <= 0 ? 10 : pageSize;

            int totalDocuments = Dbset.Where(predicate).Count();
            totalPage = (int)Math.Ceiling(((decimal)totalDocuments / pageSize));

            return Dbset.Where(predicate)
                //.OrderByDescending(x => x.GetType().GetProperty(sortFieldName).GetValue(x, null))
                .OrderByField(sortFieldName, asc)
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize);
        }

        public IQueryable<T> QueryPaging(IQueryable<T> items, int currentPage, int pageSize, out int totalPage, string sortFieldName, bool asc = false)
        {
            if (string.IsNullOrEmpty(sortFieldName) || typeof(T).GetProperties().FirstOrDefault(c => string.Equals(c.Name, sortFieldName.Trim())) == null)
            {
                sortFieldName = typeof(T).GetProperties().FirstOrDefault().Name;
            }

            currentPage = currentPage <= 0 ? 1 : currentPage;
            pageSize = pageSize <= 0 ? 10 : pageSize;

            int totalDocuments = items.Count();
            totalPage = (int)Math.Ceiling(((decimal)totalDocuments / pageSize));

            return items
                .OrderByField(sortFieldName, asc)
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize);
        }

        public IQueryable<T> QueryConditions(Dictionary<string, string> predicate, int currentPage, int pageSize, out int totalPage, string sortFieldName, bool asc = false)
        {
            if (string.IsNullOrEmpty(sortFieldName) || typeof(T).GetProperties().FirstOrDefault(c => string.Equals(c.Name, sortFieldName.Trim())) == null)
            {
                sortFieldName = typeof(T).GetProperties().FirstOrDefault().Name;
            }

            currentPage = currentPage <= 0 ? 1 : currentPage;
            pageSize = pageSize <= 0 ? 10 : pageSize;

            var items = Dbset.Where(c=>1==1);
            foreach (var paraItem in predicate)
            {
                items = items.Where(paraItem.Key + " == @0", paraItem.Value);
            }

            //Expression<Func<T, Boolean>> result = null;
            //result = model => true;

            //foreach (var paraItem in predicate)
            //{
            //    Expression<Func<T, Boolean>> expr = model => model.GetType().GetProperty(paraItem.Key).GetValue(model, null) == paraItem.Value;
            //    result = ExpressionExtension<T>.AndAlso(result, expr);
            //}

            //items = items.Where(result);

            int totalDocuments = items.Count();
            totalPage = (int)Math.Ceiling(((decimal)totalDocuments / pageSize));

            return items
                .OrderByField(sortFieldName, asc)
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize);
        }
        public List<T> AddMulti(List<T> entity)
        {
            foreach (var item in entity)
            {
                Dbset.Add(item);
            }
            return entity;
        }

        public bool DeleteMulti(List<T> entity)
        {
            try
            {
                Dbset.RemoveRange(entity);
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }

        public List<T> UpdateMulti(List<T> listItem)
        {
            foreach (var item in listItem)
            {
                Update(item);
            }
            return listItem;
        }

        /// <summary>
        /// Query get one object and include another tables relationship
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="includes"></param>
        /// <returns></returns>
        public T Find(Expression<Func<T, bool>> expression, params Expression<Func<T, object>>[] includes)
        {
            var query = Dbset.AsQueryable();

            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }
            query = query.Where(expression);
            return query.FirstOrDefault();
        }

        public List<T> FindAll(Expression<Func<T, bool>> expression, params Expression<Func<T, object>>[] includes)
        {
            var query = Dbset.AsQueryable();
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }
            if (expression != null)
            {
                query = query.Where(expression);
            }
            return query.ToList();
        }

        /// <summary>
        /// Execute sql or store procedure
        /// Ex: var result= _unitOfWork.SqlQuery("sp_Get @FromDateTime, @ToDateTime, @CountyId",
        ///              new SqlParameter("FromDateTime", SqlDbType.DateTime) { Value = Request.FromDateTime },
        ///              new SqlParameter("ToDateTime", SqlDbType.DateTime) { Value = Request.TripToDateTime },
        ///              new SqlParameter("CountyId", SqlDbType.Int) { Value = Convert.ToInt32(Request.County) }
        /// ).ToList();
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public List<T> QuerySqlProc(string storedProcedureName, params object[] parameters)
        {
            int total = 0;
            string pcode = string.Empty;
            string storedProcedureCommand = "CALL " + storedProcedureName + "(";

            List<object> augmentedParameters = parameters.ToList();

            storedProcedureCommand = AddParametersToCommand(storedProcedureCommand, augmentedParameters);

            storedProcedureCommand += ");";

            var items = _database.SqlQuery<T>(storedProcedureCommand, parameters).ToList<T>();

            return items;

        }

        public T FindOneProc(string storedProcedureName, params object[] parameters)
        {
            string storedProcedureCommand = "CALL " + storedProcedureName + "(";

            List<object> augmentedParameters = parameters.ToList();

            storedProcedureCommand = AddParametersToCommand(storedProcedureCommand, augmentedParameters);

            storedProcedureCommand += ");";

            var item = _database.SqlQuery<T>(storedProcedureCommand, parameters).FirstOrDefault();

            return item;
        }

        public List<T> QuerySqlProcPaging(string storedProcedureName, out int total,params object[] parameters)
        {
            total = 0;
            string pcode = string.Empty;
            using (_database.Connection)
            {
                _database.Connection.Open();
                DbCommand cmd = _database.Connection.CreateCommand();
                cmd.CommandText = storedProcedureName;
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (MySqlParameter item in parameters)
                {
                    cmd.Parameters.Add(item);
                }
                List<T> items;
                using (var reader = cmd.ExecuteReader())
                {
                    items = reader.MapToList<T>();
                }
                //Access output variable after reader is closed
                foreach (MySqlParameter item in parameters)
                {
                    if (item.Direction == System.Data.ParameterDirection.Output && item.ParameterName == "ptotal")
                    {
                        total = (int)item.Value;
                    }
                    if (item.Direction == System.Data.ParameterDirection.Output && item.ParameterName == "pcode")
                    {
                        pcode = item.Value + "";
                    }
                }
                return items;
            }
        }

        public List<T> QuerySql(string sql, params object[] parameters)
        {
            var ret = _database.SqlQuery<T>(sql, parameters).ToList();

            return ret;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public int ExecuteSql(string sql, params object[] parameters)
        {
            var ret = _database.ExecuteSqlCommand(sql, parameters);
            return ret;
        }

        private string AddParametersToCommand(string storedProcedureCommand, List<object> augmentedParameters)
        {
            for (int i = 0; i < augmentedParameters.Count(); i++)
            {
                storedProcedureCommand += "@" + ((MySqlParameter)augmentedParameters[i]).ParameterName;

                if (i < augmentedParameters.Count - 1)
                {
                    storedProcedureCommand += ",";
                }
            }
            return storedProcedureCommand;
        }


        //public void RunWithTransaction(CIFServiceDbContext scope, Action<CIFServiceDbContext> myDelegate)
        //{
        //    using (var transaction = scope.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            myDelegate(scope);
        //            transaction.Commit();
        //        }
        //        catch (Exception ex)
        //        {
        //            transaction.Rollback();
        //            throw ex;
        //        }
        //    }
        //}
    }

}
