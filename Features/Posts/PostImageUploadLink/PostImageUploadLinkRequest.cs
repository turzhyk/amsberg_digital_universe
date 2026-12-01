using Amsberg_digital_universe.Domain.Post;
using Amsberg_digital_universe.Features.Shared;

namespace Amsberg_digital_universe.Features.Posts.GetPostImageUploadLink;

public record PostImageUploadLinkRequest(List<ImageRequest> Images);