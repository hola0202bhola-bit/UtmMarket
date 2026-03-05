namespace UtmMarket.Core.UseCases;

using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Use case for updating the active status of a client.
/// </summary>
public interface IUpdateClientStatusUseCase
{
    /// <summary>
    /// Executes the update of a client's active status.
    /// </summary>
    /// <param name="id">The client ID.</param>
    /// <param name="isActive">The new active status.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the update was successful; otherwise, false.</returns>
    Task<bool> ExecuteAsync(int id, bool isActive, CancellationToken cancellationToken = default);
}
