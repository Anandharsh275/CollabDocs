using CollabDocs.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using CollabDocs.Domain.Entities;

namespace CollabDocs.Infrastructure.Persistence
{
    public class ApplicationDbContext:IdentityDbContext<ApplicationUser,IdentityRole<Guid>,Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Document> Documents { get; set; }
        public DbSet<DocumentPermission> DocumentPermissions { get; set; }
        protected override void
        OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<DocumentPermission>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.HasOne(p => p.Document).WithMany().HasForeignKey(p => p.DocumentId).OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(p => new { p.DocumentId, p.UserId }).IsUnique();
                entity.Property(p => p.Role).HasConversion<string>();
            });
               
        }
    }
}
