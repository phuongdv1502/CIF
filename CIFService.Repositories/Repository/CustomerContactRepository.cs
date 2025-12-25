using CIFService.Common;
using CIFService.Entities;
using System.Collections.Generic;
using System.Linq;


namespace CIFService.Repositories
{
    public static class CustomerContactRepositoryExtensions
    {
        public static IQueryable<T> GetByCustomerID<T>
                (this IGenericRepository<T> repo, long customerId) where T : CustomerContact
        {
            return repo.Query(p => p.CustomerID == customerId);
        }
        public static IQueryable<T> Seach<T>
                (this IGenericRepository<T> repo, string ContactCode) where T : CustomerContact
        {
            return repo.Query(p => p.ContactCode == ContactCode);
        }
    }
}
