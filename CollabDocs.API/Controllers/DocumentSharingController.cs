using CollabDocs.Application.DTOs.Documents;
using CollabDocs.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CollabDocs.API.Controllers
{
    [Authorize]
    [Route("api/documents/{documentId:guid}/sharing")]
    [ApiController]
    public class DocumentSharingController : ControllerBase
    {
        private readonly IDocumentService _documentService;
        public DocumentSharingController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

       private Guid GetCurrentUserId()
        {
            var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userId, out var parsedUserId))
            {
                throw new UnauthorizedAccessException("Invalid user ID");
            }
            return parsedUserId;
        }
        [HttpPost]
        public async Task<IActionResult> Share(Guid documentId, ShareDocumentRequest request)
        {
            try
            {
                var result = await _documentService.ShareAsync(GetCurrentUserId(), documentId, request);
                return Ok(result);
            }
            catch (InvalidOperationException e)
            {
                return BadRequest(new { message = e.Message });
            }
            catch (ArgumentException e)
            {
                return BadRequest(new { message = e.Message });
            }
        
        }
        [HttpGet]
        public async Task<IActionResult> GetPermissions(Guid documentId)
        {
            try
            {
                var result = await _documentService.GetPermissionsAsync(GetCurrentUserId(), documentId);
                return Ok(result);
            }
            catch (InvalidOperationException e)
            {
                return BadRequest(new { message = e.Message });
            }
        }
        [HttpDelete("{userId:guid}")]
        public async Task<IActionResult> RemovePermission(Guid documentId, Guid UserId)
        {
            try
            {
                var result=await _documentService.RemovePermissionAsync(GetCurrentUserId(), documentId, UserId);
                if (!result)
                {
                    return NotFound(new { message = "Permission not found" });
                   
                }
                return NoContent();
            }
            catch (InvalidOperationException e)
            {
                return BadRequest(new { message = e.Message });
            }
        }

    }
}
