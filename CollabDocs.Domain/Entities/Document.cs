using System;
using System.Collections.Generic;
using System.Text;

namespace CollabDocs.Domain.Entities
{
    public class Document
    {
        public Guid Id { get; set; }=Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public Guid OwnerId { get; set; }//we are using Guid for OwnerId because our Identity user IDs are also GUIDs.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
