using Amsberg_digital_universe.Features.Profile.ConfirmProfilepic;
using MediatR;

namespace Amsberg_digital_universe.Features.Posts.ConfirmPostImages;

public record ConfirmPostImagesCommand(Guid UserId, Guid PostId,IReadOnlyCollection<string> Keys)
    : IRequest<ConfirmPostImagesResponse>;