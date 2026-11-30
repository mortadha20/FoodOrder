using FoodOrder.Api.Data.Entities;

namespace FoodOrder.Api.Repositories;

public interface IPaiementRepository
{
    Task<(Commande? Commande, bool Found)> GetCommandeWithPaiementAsync(int commandeId, CancellationToken ct = default);
    Task<(Commande? Commande, bool Found)> GetCommandeWithPaiementReadonlyAsync(int commandeId, CancellationToken ct = default);
    Task AddAsync(Paiement paiement, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
