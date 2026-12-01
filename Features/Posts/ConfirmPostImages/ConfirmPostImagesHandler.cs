using Amsberg_digital_universe.Domain.Common;
using Amsberg_digital_universe.Domain.Common.Storage;
using Amsberg_digital_universe.Features.Profile.ConfirmProfilepic;
using Amsberg_digital_universe.Infrastructure.Extensions;
using Amsberg_digital_universe.Infrastructure.Persistence;
using Amsberg_digital_universe.Infrastructure.Validation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Amsberg_digital_universe.Features.Posts.ConfirmPostImages;

public class ConfirmPostImagesHandler(
    AppDbContext context,
    IBlobStorage blobStorage,
    IImageValidator validator,
    IOptionsMonitor<ImageValidationOptions> options)
    : IRequestHandler<ConfirmPostImagesCommand, ConfirmPostImagesResponse>
{
    // TEMP
    public async Task<ConfirmPostImagesResponse> Handle(ConfirmPostImagesCommand command, CancellationToken ct)
    {
        var profileId = await context.GetProfileId(command.UserId, ct);
        var specOptions = options.Get(nameof(ImageValidationProperty.Post));
        var post = await context.Posts.FirstOrDefaultAsync(x => x.Id == command.PostId, ct);
        if (post is null || post.ProfileId != profileId)
            throw new UnauthorizedAccessException();
        var storageFiles = await context.StorageFiles
            .Where(x => command.Keys.Contains(x.Key) && x.AuthorId == profileId).ToListAsync(ct);
        if (storageFiles.Count == 0)
            throw new UnauthorizedAccessException();

        var result = new List<PostImageResponse>(command.Keys.Count);
        foreach (var item in command.Keys)
        {
            var blobProps = await blobStorage.GetPropertiesAsync("staging", item, ct);
            if (blobProps is null)
            {
                storageFiles.FirstOrDefault(x => x.Key == item)?.Reject();
                await context.SaveChangesAsync(ct);
                result.Add(new PostImageResponse(ConfirmImageResult.NotFound, item));
                continue;
            }

            if (blobProps.ContentLength > specOptions.MaxFileSize)
            {
                storageFiles.FirstOrDefault(x => x.Key == item)?.Reject();
                await context.SaveChangesAsync(ct);
                result.Add(new PostImageResponse(ConfirmImageResult.TooBig, item));
                continue;
            }

            var download = await blobStorage.GetFileAsync("staging", item, ct);
            var validationResult = validator.IsValid(download, nameof(ImageValidationProperty.Post));

            if (validationResult is not ImageValidationResult.Valid)
            {
                storageFiles.FirstOrDefault(x => x.Key == item)?.Reject();
                
                Console.WriteLine("Invalid avatar", validationResult);
                var confirmResult = validationResult switch
                {
                    ImageValidationResult.SizeTooBig => ConfirmImageResult.TooBig,
                    ImageValidationResult.ResolutionTooBig => ConfirmImageResult.TooBig,
                    ImageValidationResult.WrongFormat => ConfirmImageResult.WrongType,
                    ImageValidationResult.Invalid => ConfirmImageResult.Invalid,
                    _ => ConfirmImageResult.NotFound
                };
                result.Add(new PostImageResponse(confirmResult, item));
                continue;
            }
            result.Add(new PostImageResponse(ConfirmImageResult.Success, item));
            storageFiles.FirstOrDefault(x => x.Key == item)?.ConfirmUpload();
        }

        await context.SaveChangesAsync(ct);
        return new ConfirmPostImagesResponse(result);
    }
}