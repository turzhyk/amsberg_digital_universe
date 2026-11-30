using Amsberg_digital_universe.Features.Profile.ConfirmProfilepic;

namespace Amsberg_digital_universe.Features.Posts.ConfirmPostImages;

public record ConfirmPostImagesResponse(IReadOnlyCollection<PostImageResponse> Responses);
public record PostImageResponse(ConfirmImageResult Result, string Key);