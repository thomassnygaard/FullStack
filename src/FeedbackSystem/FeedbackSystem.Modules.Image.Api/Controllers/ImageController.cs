using FeedbackSystem.Modules.Image.Core.DTO;
using FeedbackSystem.Modules.Image.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackSystem.Modules.Image.Api.Controllers
{

    public class ImageController : BaseController
    {
        private readonly IAzureBlobStorageService _storageService;


        public ImageController(IAzureBlobStorageService storageService)
        {
            _storageService = storageService;
        }

        // [HttpGet(nameof(Get))]
        // public async Task<IActionResult> Get(string fileName)
        // {
        //     // Get all files at the Azure Storage Location and return them
        //     var image = await _storageService.DownloadAsync(fileName);
        //
        //     // Returns an empty array if no files are present at the storage container
        //     return StatusCode(StatusCodes.Status200OK, image);
        // }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromQuery]BlobUploadDto upload)
        {
            BlobResponseDto? response = await _storageService.UploadAsync(upload);
            return Ok(response);
        }
        
        [HttpPost("upload-many")]
        public async Task<IActionResult> UploadMany([FromForm] BlobsUploadDto uploads)
        {
            await _storageService.UploadManyAsync(uploads);
            return Ok();
        }

        [HttpGet("download")]
        public async Task<IActionResult> Download(Guid id)
        {
            var result =  await _storageService.DownloadManyBlobsAsync(id);
            return Ok(result);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _storageService.DeleteAsync(id);
            return Ok();
        }
    }
}