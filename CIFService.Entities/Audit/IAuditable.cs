using System;

namespace CIFService.Entities.Audit
{
    public interface IAuditable
    {
        //Guid Guid { get; set; }
        Nullable<int> CreatedBy { get; set; }
        Nullable<DateTime> Created { get; set; }
        Nullable<int> UpdatedBy { get; set; }
        Nullable<DateTime> Updated { get; set; }
    }
}
