using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Amsberg_digital_universe.Features.Posts.GetPostImageUploadLink;

public static class PostImageUploadLinkEndpoint
{
    public static void AddRoute(IEndpointRouteBuilder app)
    {
        app.MapGet("{postId}/images/upload-urls",
            async ([FromBody] PostImageUploadLinkRequest request, ClaimsPrincipal user, [FromRoute] Guid postId, ISender sender,
                CancellationToken ct) =>
            {
                var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userId is null)
                    return Results.Unauthorized();
                var command = new PostImageUploadLinkCommand(Guid.Parse(userId), postId, request.Images);
                var result = await sender.Send(command, ct);
                return Results.Ok(result);
            });
    }
}