using FeedbackSystem.Modules.Image.Core.DTO;
using Microsoft.AspNetCore.Http;

namespace FeedbackSystem.Modules.Image.Core.Services;

public interface IAzureBlobStorageService
{

    Task<BlobResponseDto> UploadAsync(BlobUploadDto blob);

    Task<List<BlobResponseDto>> UploadManyAsync(BlobsUploadDto blobs);
    Task<List<BlobDto>> DownloadManyBlobsAsync(Guid referenceId);
    Task<BlobDto> DownloadBlobAsync(string fileName);
    Task DeleteAsync(Guid referenceId);
}