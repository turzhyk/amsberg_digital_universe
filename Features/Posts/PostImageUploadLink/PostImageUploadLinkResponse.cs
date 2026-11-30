namespace Amsberg_digital_universe.Features.Posts.PostImageUploadLink;

public record PostImageUploadLinkResponse(List<PostImageUploadLink> Links);
public record PostImageUploadLink(Uri Link, string Key);