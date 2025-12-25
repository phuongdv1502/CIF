using CIFService.Entities;
using CIFService.Entities.Audit;
using CIFService.Entities.Models;
using MySql.Data.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity;
using System.Text;

namespace CIFService.Repositories
{
    [DbConfigurationType(typeof(MySqlEFConfiguration))]
    public class CIFServiceDbContext : DbContext
    {
        public CIFServiceDbContext(string connString) : base(connString)
        { }

        // Constructor to use on a DbConnection that is already opened
        public CIFServiceDbContext(DbConnection existingConnection, bool contextOwnsConnection)
          : base(existingConnection, contextOwnsConnection)
        {

        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<tbltest>().Property(e => e.Name).IsRequired().HasMaxLength(1000);

            base.OnModelCreating(modelBuilder);
        }

        public override int SaveChanges()
        {
            //Do soft deletes
            foreach (var deletableEntity in ChangeTracker.Entries<ISoftDeletable>())
            {
                if (deletableEntity.State == EntityState.Deleted)
                {
                    //Deleted - set the deleted flag
                    deletableEntity.State = EntityState.Unchanged; //We need to set this to unchanged here, because setting it to modified seems to set ALL of its fields to modified
                    deletableEntity.Entity.IsDeleted = true; //This will set the entity's state to modified for the next time we query the ChangeTracker
                }
            }

            //Do concurrency
            foreach (var versionableEntity in ChangeTracker.Entries<IVersionable>())
            {
                switch (versionableEntity.State)
                {
                    case EntityState.Added:
                        //Added - Start with version 1
                        versionableEntity.Entity.Version = 1;
                        break;
                    case EntityState.Modified:
                        //Modified (or deleted from above) - Increment the version number
                        versionableEntity.Entity.Version++;
                        break;
                }
            }

            //Do audit trails
            var currentDateTime = DateTime.Now;
            //var currentApplicationUser = CurrentUserContext.Name;

            foreach (var auditEntity in ChangeTracker.Entries<IAuditable>())
            {
                if (auditEntity.State == EntityState.Added || auditEntity.State == EntityState.Modified)
                {
                    //Adding or modifying - update the modified audit trails
                    auditEntity.Entity.Updated = currentDateTime;
                    //auditEntity.Entity.ModifiedBy = currentApplicationUser;
                    //if (auditEntity.Entity.Guid == Guid.Empty)
                    //    auditEntity.Entity.Guid = Guid.NewGuid();

                    switch (auditEntity.State)
                    {
                        case EntityState.Added:
                            //Adding - set the created audit trails
                            auditEntity.Entity.Created = currentDateTime;
                            //auditEntity.Entity.CreatedBy = currentApplicationUser;
                            break;
                        case EntityState.Modified:
                            // Keep the original creator and creation date
                            auditEntity.Property(p => p.CreatedBy).IsModified = false;
                            auditEntity.Property(p => p.Created).IsModified = false;

                            break;
                    }
                }
            }

            return base.SaveChanges();
        }

        public DbSet<tbltest> tbltests { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyLog> CompanyLogs { get; set; }
        public DbSet<CustomerProfile> CustomerProfiles { get; set; }
        public DbSet<CustomerProfileLog> CustomerProfileLogs { get; set; }
        public DbSet<CustomerContact> CustomerContacts { get; set; }
        public DbSet<CustomerContactLog> CustomerContactLogs { get; set; }
        public DbSet<CustomerBank> CustomerBanks { get; set; }
        public DbSet<CustomerBankLog> CustomerBankLogs { get; set; }
        public DbSet<CustomerFile> CustomerFiles { get; set; }
        public DbSet<CustomerFolder> CustomerFolder { get; set; }
        public DbSet<CustomerFolderCategoryCode> CustomerFolderCategoryCode { get; set; }
        public DbSet<CustomerPawnImage> CustomerPawnImage { get; set; }
        public DbSet<CustomerFileLog> CustomerFileLogs { get; set; }
        public DbSet<GEN_CIF> GEN_CIF { get; set; }
        public DbSet<MasterData> MasterDatas { get; set; }
        public DbSet<CustomerIdentify> CustomerIdentify { get; set; }
        public DbSet<CustomerIdentifier> CustomerIdentifier { get; set; }
        public DbSet<CustomerPhone> CustomerPhone { get; set; }

    }
}
