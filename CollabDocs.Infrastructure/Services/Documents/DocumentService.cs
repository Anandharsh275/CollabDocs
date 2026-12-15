using CollabDocs.Application.DTOs.Documents;
using CollabDocs.Application.Interfaces;
using CollabDocs.Domain.Entities;
using CollabDocs.Infrastructure.Persistence;
using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using System.Text;
using CollabDocs.Infrastructure.Identity;
using CollabDocs.Domain.Entities.Enums;


namespace CollabDocs.Infrastructure.Services.Documents
{
    public class DocumentService:IDocumentService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public DocumentService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        //create a new document
        public async Task<DocumentResponse>CreatedAsync(Guid OwnerId,CreateDocumentRequest request)
        {
            var document = new Document
            {
                Title = request.Title,
                Content = request.Content,
                OwnerId = OwnerId
            };

            _context.Documents.Add(document);
             await _context.SaveChangesAsync();
            return MapToResponse(document);

        }
        //Get all documents for a specific user
        public async Task<List<DocumentResponse>>GetAllAsync(Guid ownerId)
        {
            var ownedDocuments= await _context.Documents.Where(d => d.OwnerId == ownerId).OrderByDescending(d => d.UpdatedAt).ToListAsync();
            var sharedDocuments = await _context.DocumentPermissions
                .Where(p => p.UserId == ownerId)
                .Select(p => p.Document)
                .OrderByDescending(d => d.UpdatedAt)
                .ToListAsync();
            var documents = ownedDocuments
    .Concat(sharedDocuments)
    .DistinctBy(d => d.Id)
    .OrderByDescending(d => d.UpdatedAt)
    .ToList();
            return documents.Select(MapToResponse).ToList();
        }
        //Get single document
        public async Task<DocumentResponse?> GetByIdAsync(Guid ownerId, Guid documentId)
        {
            var role = await GetUserRoleAsync(ownerId, documentId);
            if(role==null)
            {
                return null;
            }
            var document = await _context.Documents.FirstOrDefaultAsync(d => d.Id == documentId);
            if (document == null)
            {
                return null;
            }
            return MapToResponse(document);
        }
        //Update a document
        public async Task<DocumentResponse?>UpdateAsync(Guid ownerId,Guid documentId,UpdateDocumentRequest request)
        {
            var role= await GetUserRoleAsync(ownerId, documentId);
            if(role != DocumentRole.Owner&&role!=DocumentRole.Editor)
            {
                return null;
            }
            var document=await _context.Documents.FirstOrDefaultAsync(d=>d.Id == documentId && d.OwnerId == ownerId);
            if (document == null)
            {
                return null;
            }
            document.Title = request.Title;
            document.Content = request.Content;
            document.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return MapToResponse(document);
        }
        //Delete a document
        public async Task<bool> DeleteAsync(Guid ownerId, Guid documentId)
        {
            var role=await GetUserRoleAsync(ownerId, documentId);
            if(role != DocumentRole.Owner)
            {
                return false;
            }
            var document = await _context.Documents.FirstOrDefaultAsync(d => d.Id == documentId && d.OwnerId == ownerId);
            if (document == null)
            {
                return false;
            }
            _context.Documents.Remove(document);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<DocumentPermissionResponse> ShareAsync(Guid ownerId, Guid documentId, ShareDocumentRequest request)
        {
            var document = await _context.Documents.FirstOrDefaultAsync(d => d.Id == documentId && d.OwnerId == ownerId);
            if (document == null)
            {
                throw new InvalidOperationException("Document not found or you are not the owner");
            }
            if (request.Role != DocumentRole.Editor && request.Role != DocumentRole.Viewer)
            {
                throw new ArgumentException("Invalid role specified");
            }
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }
            if (user.Id == ownerId)
            {
                throw new InvalidOperationException("Owner cannot share the document with themselves");
            }
            var permission = await _context.DocumentPermissions.FirstOrDefaultAsync(p => p.DocumentId == documentId && p.UserId == user.Id);
            if (permission == null)
            {
                permission = new DocumentPermission
                {
                    DocumentId = documentId,
                    UserId = user.Id,
                    Role = request.Role
                };
                _context.DocumentPermissions.Add(permission);

            }
            else
            {
                permission.Role = request.Role;
                permission.GrantedAt = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();
            return new DocumentPermissionResponse
            {
                Id = permission.Id,
                DocumentId = permission.DocumentId,
                UserId = permission.UserId,
                Email = user.Email,
                Role = permission.Role,
                GrantedAt = permission.GrantedAt
            };
        }

        public async Task<List<DocumentPermissionResponse>> GetPermissionsAsync(Guid userId, Guid documentId)
        {
            var document = await _context.Documents.FirstOrDefaultAsync(d => d.Id == documentId && d.OwnerId == userId);
            if (document == null)
            {
                throw new InvalidOperationException("Document not found or you are not the owner");
            }
            var permissions = await _context.DocumentPermissions
                .Where(p => p.DocumentId == documentId).ToListAsync();

            var userIds = permissions.Select(p => p.UserId).ToList();
            var users = await _userManager.Users.Where(u => userIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.Email);
            return permissions.Select(p => new DocumentPermissionResponse
            {
                Id = p.Id,
                DocumentId = p.DocumentId,
                UserId = p.UserId,
                Email = users.TryGetValue(p.UserId,out var email) ? email : string.Empty,
                Role = p.Role,
                GrantedAt = p.GrantedAt
            }).ToList();

        }

        public async Task<bool> RemovePermissionAsync(Guid ownerId, Guid documentId, Guid permissionId)
        {
            var document = await _context.Documents.FirstOrDefaultAsync(d => d.Id == documentId && d.OwnerId == ownerId);
            if (document == null)
            {
                throw new InvalidOperationException("Document not found or you are not the owner");
            }
            var permission = await _context.DocumentPermissions.FirstOrDefaultAsync(p => p.Id == permissionId && p.DocumentId == documentId);
            if (permission == null)
            {
                return false;
            }
            _context.DocumentPermissions.Remove(permission);
            await _context.SaveChangesAsync();
            return true;
        }
        private async Task<DocumentRole?>GetUserRoleAsync(Guid userId,Guid documentId)
        {
            var document = await _context.Documents.FirstOrDefaultAsync(d => d.Id == documentId);
            if (document == null)
            {
                return null;
            }
            if (document.OwnerId == userId)
            {
                return DocumentRole.Owner;
            }
            var permission=await _context.DocumentPermissions.FirstOrDefaultAsync(p => p.DocumentId == documentId && p.UserId == userId);
            return permission?.Role;
        }
       
        //Entity to DTO mapping
        private static DocumentResponse MapToResponse(Document document)
        {
            return new DocumentResponse
            {
                Id = document.Id,
                Title = document.Title,
                Content = document.Content,
                OwnerId = document.OwnerId,
                CreatedAt = document.CreatedAt,
                UpdatedAt = document.UpdatedAt
            };
        }
    }
}
