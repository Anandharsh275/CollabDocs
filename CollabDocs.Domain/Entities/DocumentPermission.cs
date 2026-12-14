using CollabDocs.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollabDocs.Domain.Entities
{
    public class DocumentPermission
    {
        public Guid Id { get; set; }=Guid.NewGuid();
        public Guid DocumentId { get; set; }
        public Guid UserId { get; set; }
        public DocumentRole Role { get; set; }
        public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
        
        public Document Document { get; set; } = null!;
    }
}
