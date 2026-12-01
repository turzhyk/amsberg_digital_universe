using Amsberg_digital_universe.Domain.Post;
using Amsberg_digital_universe.Features.Posts.PostImageUploadLink;
using Amsberg_digital_universe.Features.Shared;
using MediatR;

namespace Amsberg_digital_universe.Features.Posts.GetPostImageUploadLink;

public record PostImageUploadLinkCommand(Guid UserId, Guid PostId, List<ImageRequest> Images)
    : IRequest<PostImageUploadLinkResponse>;