using CollabDocs.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CollabDocs.Application.DTOs.Documents
{
    public class ShareDocumentRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        public DocumentRole Role { get; set; }

    }
}
