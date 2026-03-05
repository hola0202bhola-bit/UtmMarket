namespace UtmMarket.Core.Repositories;

using UtmMarket.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Criteria for filtering sales records.
/// Uses C# 14 record with primary constructor for immutability and AOT compatibility.
/// </summary>
/// <param name="StartDate">Filter by minimum sale date.</param>
/// <param name="EndDate">Filter by maximum sale date.</param>
/// <param name="Status">Filter by specific sale status.</param>
/// <param name="Folio">Filter by partial or exact folio match.</param>
public record SaleFilter(
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    SaleStatus? Status = null,
    string? Folio = null);

/// <summary>
/// Defines the persistence contract for the Sale aggregate root.
/// Operates exclusively on domain objects to maintain Clean Architecture principles.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Retrieves all sales as an asynchronous stream.
    /// Optimized for memory efficiency in .NET 10 by avoiding large list allocations.
    /// </summary>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>An async stream of Sale domain objects.</returns>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a complete Sale aggregate by its unique identifier.
    /// </summary>
    /// <param name="id">The unique database identifier for the sale.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>The Sale aggregate if found; otherwise, null.</returns>
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds sales matching the specified criteria.
    /// </summary>
    /// <param name="filter">Object containing search parameters.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>An async stream of matching Sale domain objects.</returns>
    IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new Sale aggregate, including its details.
    /// </summary>
    /// <param name="sale">The domain aggregate to persist.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>The persisted Sale aggregate with its assigned database identity.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing Sale aggregate and its associated details.
    /// </summary>
    /// <param name="sale">The domain aggregate containing updated information.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>True if the update was successful.</returns>
    Task<bool> UpdateAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancels a sale by updating its status.
    /// </summary>
    /// <param name="id">The unique identifier of the sale to cancel.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>True if the status was successfully updated to Cancelled.</returns>
    Task<bool> CancelAsync(int id, CancellationToken cancellationToken = default);
}
