using TS.App.Shared.DTOs;

namespace TS.App.Interfaces.AI;

public interface ICommentForRatingChecker
{
    Task<CommentRatingCheckResult> IsCommentEqualsBadRating(string? comment, CancellationToken ct);
}