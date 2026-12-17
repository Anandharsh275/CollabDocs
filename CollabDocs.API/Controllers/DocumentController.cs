using CollabDocs.Application.DTOs.Documents;
using CollabDocs.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace CollabDocs.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentService _documentService;
        
        public DocumentController(IDocumentService documentService)
        {
            _documentService = documentService;
        }
        private Guid GetCurrentUserId()
        {
            var x = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
            var userId=User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(!Guid.TryParse(userId, out var parsedUserId))
            {
                throw new UnauthorizedAccessException("Invalid user ID");
            }
            return parsedUserId;
        }
        //create
        [HttpPost]
        public async Task<IActionResult>Create(CreateDocumentRequest request)
        {
            var userId= GetCurrentUserId();
            var result=await _documentService.CreatedAsync(userId, request);
            return CreatedAtAction(nameof(GetById), new { id=result.Id }, result);
        }
        //Get all
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = GetCurrentUserId();
            var result = await _documentService.GetAllAsync(userId);
            return Ok(result);
        }
        //Get by Id
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var userId = GetCurrentUserId();
            var result = await _documentService.GetByIdAsync(userId, id);
            if (result == null)
            {
                return NotFound(new {message="Document not found"});
            }
            return Ok(result);
        }
        //update
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateDocumentRequest request)
        {
            var userId = GetCurrentUserId();
            var result = await _documentService.UpdateAsync(userId, id, request);
            if (result == null)
            {
                return NotFound(new {message="Document not found"});
            }
            return Ok(result);
        }
        //Delete
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = GetCurrentUserId();
            var result = await _documentService.DeleteAsync(userId, id);
            if (!result)
            {
                return NotFound(new { message = "Document not found" });
            }
            return NoContent();
        }
    }
}
