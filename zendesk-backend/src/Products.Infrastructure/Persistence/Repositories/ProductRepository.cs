using Microsoft.EntityFrameworkCore;
using Products.Core.Entities;
using Products.Core.Interfaces;

namespace Products.Infrastructure.Persistence.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Products.ToListAsync(cancellationToken);

    public async Task<IEnumerable<Product>> GetByColourAsync(
        string colour,
        CancellationToken cancellationToken = default) =>
        await _context.Products
            .Where(p => p.Colour.Value.ToLower() == colour.ToLower())
            .ToListAsync(cancellationToken);

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Products.FindAsync([id], cancellationToken);

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default) =>
        await _context.Products.AddAsync(product, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);
}
