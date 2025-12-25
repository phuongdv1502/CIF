namespace CIFService.Entities.Audit
{
    public interface ISoftDeletable
    {
        bool IsDeleted { get; set; }
    }
}
