using CIFService.Common;
using CIFService.Entities;
using System.Collections.Generic;
using System.Linq;


namespace CIFService.Repositories
{
    public static class tbltest1RepositoryExtensions
    {
        public static IQueryable<T> GetByAge<T>
                (this IGenericRepository<T> repo, int age) where T : tbltest1
        {
            return repo.Query(p => p.Age == age);
        }
    }
}
