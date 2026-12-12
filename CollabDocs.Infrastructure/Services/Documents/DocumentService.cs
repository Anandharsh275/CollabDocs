using CollabDocs.Application.DTOs.Documents;
using CollabDocs.Application.Interfaces;
using CollabDocs.Domain.Entities;
using CollabDocs.Infrastructure.Persistence;
using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

using System.Text;


namespace CollabDocs.Infrastructure.Services.Documents
{
    public class DocumentService:IDocumentService
    {
        private readonly ApplicationDbContext _context;
        public DocumentService(ApplicationDbContext context)
        {
            _context = context;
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
            var documents=await _context.Documents.Where(d=>d.OwnerId == ownerId).OrderByDescending(d => d.UpdatedAt).ToListAsync();
            return documents.Select(MapToResponse).ToList();
        }
        //Get single document
        public async Task<DocumentResponse?>GetByIdAsync(Guid ownerId,Guid documentId)
        {
            var document=await _context.Documents.FirstOrDefaultAsync(d=>d.Id==documentId&& d.OwnerId == ownerId);
            if (document == null)
            {
                return null;
            }
            return MapToResponse(document);

        }
        //Update a document
        public async Task<DocumentResponse?>UpdateAsync(Guid ownerId,Guid documentId,UpdateDocumentRequest request)
        {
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
            var document = await _context.Documents.FirstOrDefaultAsync(d => d.Id == documentId && d.OwnerId == ownerId);
            if (document == null)
            {
                return false;
            }
            _context.Documents.Remove(document);
            await _context.SaveChangesAsync();
            return true;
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
