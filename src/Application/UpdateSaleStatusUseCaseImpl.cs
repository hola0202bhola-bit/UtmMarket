namespace UtmMarket.Application;

using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using System.Threading;
using System.Threading.Tasks;

public class UpdateSaleStatusUseCaseImpl(ISaleRepository repository) : IUpdateSaleStatusUseCase
{
    public async Task<bool> ExecuteAsync(int saleId, SaleStatus status, CancellationToken cancellationToken = default)
    {
        if (saleId <= 0) return false;

        // In a real scenario, we might want to Fetch the sale first to validate transition
        return await repository.CancelAsync(saleId, cancellationToken); 
        // Note: The interface ISaleRepository only has CancelAsync, 
        // so for now UpdateSaleStatus is effectively Cancel if the requirement matches.
        // If other status updates are needed, ISaleRepository would need UpdateAsync or specific status methods.
    }
}
