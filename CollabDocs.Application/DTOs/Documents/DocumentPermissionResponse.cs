using CollabDocs.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollabDocs.Application.DTOs.Documents
{
    public class DocumentPermissionResponse
    {
        public Guid Id { get; set; }
        public Guid DocumentId { get; set; }
        public Guid UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public DocumentRole Role { get; set; }
        public DateTime GrantedAt { get; set; }
    }
}
