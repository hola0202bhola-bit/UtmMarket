namespace UtmMarket.Application;

using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using System;
using System.Threading;
using System.Threading.Tasks;

public class CreateSaleUseCaseImpl(ISaleRepository repository) : ICreateSaleUseCase
{
    public Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        if (sale.Details.Count == 0) throw new ArgumentException("A sale must have at least one detail.");
        if (string.IsNullOrWhiteSpace(sale.Folio)) throw new ArgumentException("Folio is required.");

        return repository.AddAsync(sale, cancellationToken);
    }
}
