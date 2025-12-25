using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Text;

namespace CIFService.Repositories.Generic
{
    public class CustomRepository<T>
    {
        protected readonly CIFServiceDbContext _context;
        protected Database _database;

        public CustomRepository(CIFServiceDbContext context)
        {
            _context = context;
            _database = context.Database;
        }

        public object SelectSQL(string sql, params object[] parameters)
        {
            return _context.Database.SqlQuery<object>(sql, parameters).ToListAsync();
        }


        public int ExecuteSQL(string sql, params object[] parameters)
        {
            var noOfRows =
             _context.Database.ExecuteSqlCommand(sql, parameters);
            return noOfRows;
        }
    }
}
