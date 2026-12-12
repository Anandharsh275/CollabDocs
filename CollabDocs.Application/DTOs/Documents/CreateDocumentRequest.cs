using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CollabDocs.Application.DTOs.Documents
{
    public class CreateDocumentRequest
    {
        [Required]
        [StringLength(150, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
    }
    }

