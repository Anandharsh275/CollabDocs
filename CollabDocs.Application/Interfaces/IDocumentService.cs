using CollabDocs.Application.DTOs.Documents;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollabDocs.Application.Interfaces
{
    public interface IDocumentService
    {
        Task<DocumentResponse>CreatedAsync(Guid ownerId, CreateDocumentRequest request);
        Task<List<DocumentResponse>> GetAllAsync(Guid userId);
        Task<DocumentResponse> GetByIdAsync(Guid userId, Guid documentId);
        Task<DocumentResponse> UpdateAsync(Guid userId, Guid documentId, UpdateDocumentRequest request);
        Task<bool>DeleteAsync(Guid userId, Guid documentId);
        Task<DocumentPermissionResponse> ShareAsync(Guid ownerId, Guid documentId, ShareDocumentRequest request);
        Task<List<DocumentPermissionResponse>> GetPermissionsAsync(Guid userId, Guid documentId);
        Task<bool> RemovePermissionAsync(Guid ownerId, Guid documentId, Guid permissionId);
    }
}
