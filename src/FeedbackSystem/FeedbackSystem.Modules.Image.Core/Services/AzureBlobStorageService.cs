using System.Collections.Concurrent;
using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using FeedbackSystem.Modules.Image.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Image.Core.DAL.Repositories;
using FeedbackSystem.Modules.Image.Core.DTO;
using FeedbackSystem.Modules.Image.Core.Entities;
using FeedbackSystem.Modules.Image.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.Blob;
using Microsoft.Extensions.Logging;

namespace FeedbackSystem.Modules.Image.Core.Services;

public class AzureBlobStorageService : IAzureBlobStorageService
{
    private readonly AzureBlobOptions _options;
    private readonly ILogger<AzureBlobStorageService> _logger;
    private readonly BlobContainerClient _client;
    private readonly IImageReferenceRepository _repository;
    private readonly ImageDbContext _context;

    public AzureBlobStorageService(AzureBlobOptions options, ILogger<AzureBlobStorageService> logger, IImageReferenceRepository repository, ImageDbContext context)
    {
        _options = options;
        _logger = logger;
        _repository = repository;
        _context = context;
        _client = new BlobContainerClient(_options.ConnectionString, _options.ContainerName);
    }

    public async Task<BlobResponseDto> UploadAsync(BlobUploadDto blob)
    {
        // Create new upload response object that we can return to the requesting method
        BlobResponseDto response = new();

        //await container.CreateAsync();
        try
        {
            // Get a reference to the blob just uploaded from the API in a container from configuration settings
            var imageRef = new ImageReferenceEntity(blob.ReferenceId, blob.File.FileName);
            BlobClient client = _client.GetBlobClient(imageRef.GetFileNameFormat());

            // Open a stream for the file we want to upload
            await using (Stream? data = blob.File.OpenReadStream())
            {
                // Uploads the file to Azure DevOps project
                await client.UploadAsync(data);
            }
            
            response.Status = $"File {blob.File.FileName} Uploaded Successfully";
            response.Blob.Uri = client.Uri.AbsoluteUri;
            response.Blob.Name = client.Name;
            
            // Add image reference to database
            await _repository.AddAsync(imageRef);
        }
        // If the file already exists, we catch the exception and do not upload it
        catch (RequestFailedException ex)
            when (ex.ErrorCode == BlobErrorCode.BlobAlreadyExists)
        {
            _logger.LogError(
                $"File with name {blob.File.FileName} already exists in container. Set another name to store the file in the container: '{_options.ContainerName}.'");
            throw new BlobFileNameAlreadyExistsException(blob.File.FileName);
        }
        // If we get an unexpected error, we catch it here and throw the message
        catch (RequestFailedException ex)
        {
            // Log error to console and create a new response we can return to the requesting method
            _logger.LogError($"Unhandled Exception. ID: {ex.StackTrace} - Message: {ex.Message}");
            throw new BlobUnexpectedErrorException(ex);
        }

        // Return the BlobUploadResponse object
        return response;
    }

    public async Task<List<BlobResponseDto>> UploadManyAsync(BlobsUploadDto blobs)
    {
        var responses = new List<BlobResponseDto>();

        foreach (var blob in blobs.Files)
        {
            var response = await UploadAsync( new ()
            {
                ReferenceId = blobs.ReferenceId,
                File = blob
            });
            responses.Add(response);
        }

        return responses;
    }

    public async Task DeleteAsync(Guid referenceId)
    {
        var imageRefs = _context.ImageReferences.Where(x => x.ReferenceId == referenceId);

        foreach (var imageRef in imageRefs)
        {
            string blobFileName = $"{imageRef.ReferenceId}_{imageRef.FileName}";
            var file = _client.GetBlobClient(blobFileName);
            await file.DeleteAsync();
        }

        await _repository.DeleteManyAsync(imageRefs);
    }
    
    public async Task<BlobDto> DownloadBlobAsync(string fileName)
    { 
        var file = _client.GetBlobClient(fileName);
        var response = await file.DownloadAsync();
        var memoryStream = new MemoryStream();
        await response.Value.Content.CopyToAsync(memoryStream);

        
        return new BlobDto
        {
            Uri = file.Uri.ToString(),
            Name = file.Name,
            ContentType = response.Value.ContentType,
            Content = memoryStream.ToArray()
        };
    }
    
    public async Task<List<BlobDto>> DownloadManyBlobsAsync(Guid referenceId)
    {
        var imageRefs = _context.ImageReferences.Where(x => x.ReferenceId == referenceId);
        var images = new List<BlobDto>();
        
        foreach (var imageRef in imageRefs)
        {
            var fileName = $"{imageRef.ReferenceId.ToString()}_{imageRef.FileName}";
            var blob = await DownloadBlobAsync(fileName);
            images.Add(blob);
        }

        return images;
    }
}