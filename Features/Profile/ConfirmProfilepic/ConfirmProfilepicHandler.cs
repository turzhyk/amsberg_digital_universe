using Amsberg_digital_universe.Domain.Common;
using Amsberg_digital_universe.Domain.Common.Storage;
using Amsberg_digital_universe.Infrastructure.Extensions;
using Amsberg_digital_universe.Infrastructure.Persistence;
using Amsberg_digital_universe.Infrastructure.Validation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Amsberg_digital_universe.Features.Profile.ConfirmProfilepic;

public class ConfirmProfilepicHandler(
    AppDbContext context,
    IBlobStorage blobStorage,
    IImageValidator valiador,
    IOptionsMonitor<ImageValidationOptions> options)
    : IRequestHandler<ConfirmProfilepicCommand, ConfirmImageResult>
{
    public async Task<ConfirmImageResult> Handle(ConfirmProfilepicCommand command, CancellationToken ct)
    {
        var specOptions = options.Get("Avatar");
        var profileId = await context.GetProfileId(command.UserId, ct);
        var profile = await context.Profiles
            .FirstOrDefaultAsync(x => x.Id == profileId, ct);


        var storageFile = await context.StorageFiles
            .Where(x => x.AuthorId == profileId && x.Key == command.Key && x.Status == StorageFileStatus.Pending)
            .FirstOrDefaultAsync(ct);
        if (profile is null || storageFile is null)
            return ConfirmImageResult.NotFound;


        var blobProps = await blobStorage.GetPropertiesAsync("staging", command.Key, ct);
        if (blobProps is null)
        {
            storageFile.Reject();
            await context.SaveChangesAsync(ct);
            return ConfirmImageResult.NotFound;
        }
        if (blobProps.ContentLength > specOptions.MaxFileSize)
        {
            storageFile.Reject();
            await context.SaveChangesAsync(ct);
            return ConfirmImageResult.TooBig;
        }

        var download = await blobStorage.GetFileAsync("staging", command.Key, ct);
        var validationResult = valiador.IsValid(download, nameof(ImageValidationProperty.Avatar));

        if (validationResult is not ImageValidationResult.Valid)
        {
            storageFile.Reject();
            await context.SaveChangesAsync(ct);
            Console.WriteLine("Invalid avatar", validationResult);
            return validationResult switch
            {
                ImageValidationResult.SizeTooBig => ConfirmImageResult.TooBig,
                ImageValidationResult.ResolutionTooBig => ConfirmImageResult.TooBig,
                ImageValidationResult.WrongFormat => ConfirmImageResult.WrongType,
                ImageValidationResult.Invalid => ConfirmImageResult.Invalid,
                _=> ConfirmImageResult.NotFound
            };
        }


        var oldAvatarKey = profile.SetProfilepicUrl(command.Key);
        if (oldAvatarKey is not null)
        {
            var oldAvatarStorageFile = await context.StorageFiles.FirstOrDefaultAsync(x => x.Key == oldAvatarKey, ct);
            if (oldAvatarStorageFile is not null)
                oldAvatarStorageFile.Delete();
        }

        storageFile.ConfirmUpload();
        await context.SaveChangesAsync(ct);
        return ConfirmImageResult.Success;
    }
}