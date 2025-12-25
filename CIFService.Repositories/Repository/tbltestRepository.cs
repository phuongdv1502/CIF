using CIFService.Common;
using CIFService.Entities;
using System.Collections.Generic;
using System.Linq;


namespace CIFService.Repositories
{
    //public class tbltestRepository : GenericRepository<tbltest>, ItbltestRepository
    //{
    //    public tbltestRepository(CIFServiceDbContext context) : base(context)
    //    {

    //    }

    //    public ResultBase GetByName(string Name)
    //    {
    //        if (string.IsNullOrEmpty(Name)) Name = "NvK";
    //        Logging.APILogger.Info("Log trong repository");

    //        //var items = _context.tbltests.Where(x => x.Name == Name).ToList();
    //        var items = Query(x => x.Name == Name).ToList();
    //        return new ResultBase()
    //        {
    //            data = items
    //        };
    //    }
    //}

    

    public static class tbltestRepositoryExtensions
    {
        public static IQueryable<T> GetByName<T>
                (this IGenericRepository<T> repo, string name) where T : tbltest
        {
            return repo.Query(p => p.Name == name);
        }
    }
}
