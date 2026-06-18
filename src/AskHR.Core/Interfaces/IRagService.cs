namespace AskHR.Core.Interfaces;

using AskHR.Core.Models;

public interface IRagService
{
    Task<AskResponse> AskAsync(string question, CancellationToken cancellationToken = default);
}