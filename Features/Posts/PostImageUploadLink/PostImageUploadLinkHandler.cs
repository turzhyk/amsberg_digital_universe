using Amsberg_digital_universe.Domain.Common.Storage;
using Amsberg_digital_universe.Domain.Post;
using Amsberg_digital_universe.Features.Posts.GetPostImageUploadLink;
using Amsberg_digital_universe.Infrastructure.Extensions;
using Amsberg_digital_universe.Infrastructure.Persistence;
using Amsberg_digital_universe.Infrastructure.Storage;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Amsberg_digital_universe.Features.Posts.PostImageUploadLink;

public class PostImageUploadLinkHandler(
    AppDbContext context,
    IBlobStorage blobStorage,
    IOptions<PostOptions> options,
    TimeProvider time)
    : IRequestHandler<PostImageUploadLinkCommand, PostImageUploadLinkResponse>
{
    private readonly PostOptions _options = options.Value;

    public async Task<PostImageUploadLinkResponse> Handle(PostImageUploadLinkCommand command, CancellationToken ct)
    {
        
        var now = time.GetUtcNow().UtcDateTime;
        var profileId = await context.GetProfileId(command.UserId, ct);

        await using var transaction = await context.Database.BeginTransactionAsync(ct);
        
        var post = await context.Posts.FirstOrDefaultAsync(x => x.Id == command.PostId && x.ProfileId == profileId, ct);
        if (post is null)
            throw new UnauthorizedAccessException();
        var allowedImageCount = post.AvailableImageCount(_options.MaxImageCount);
        if (allowedImageCount <= 0)
            throw new ArgumentException();

        var requestImages = command.Images.Take(allowedImageCount).ToList();
        List<PostImageUploadLink> sasLinks = new List<PostImageUploadLink>(requestImages.Count);
        List<StorageFile> items = new List<StorageFile>(requestImages.Count);
        foreach (var img in requestImages)
        {
            var key = StorageKeyGenerator.Create("posts", profileId);
            var link = await blobStorage.GetUploadLink("staging", key, img.ContentType, TimeSpan.FromMinutes(10));
            sasLinks.Add(new PostImageUploadLink(link, key));
            items.Add(StorageFile.Create("staging", key, profileId, now));
        }

        context.StorageFiles.AddRange(items);
        await context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        var result = new PostImageUploadLinkResponse(sasLinks);
        return result;
    }
}