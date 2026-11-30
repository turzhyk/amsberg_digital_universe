using Amsberg_digital_universe.Domain.Post;

namespace Amsberg_digital_universe.Features.Posts.GetPostImageUploadLink;

public record PostImageUploadLinkRequest(List<ImageRequest> Images);