using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Amsberg_digital_universe.Features.Posts.ConfirmPostImages;

public static class ConfirmPostImagesEndpoint
{
    public static void AddRoute(IEndpointRouteBuilder app)
    {
        app.MapPost("{postId}/images/confirm",
            async ([FromBody] ConfirmPostImagesRequest request, [FromRoute] Guid postId, ClaimsPrincipal user,
                ISender sender,
                CancellationToken ct) =>
            {
                var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userId is null)
                    return Results.Unauthorized();
                var command = new ConfirmPostImagesCommand(Guid.Parse(userId), postId, request.Keys);
                var result = await sender.Send(command, ct);
                return Results.Ok(result);
            });
    }
}