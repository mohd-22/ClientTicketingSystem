using ClientTicketingSystem.CORE.Models;
using ClientTicketingSystem.DATA.Data;
using Microsoft.EntityFrameworkCore;
using SupportHub.DATA.Repositories.Interfaces;

namespace SupportHub.DATA.Repositories;
public class ProductRepository : GenericRepository<Product>,IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }
    public async Task<Product> GetProductWithItemsAsync(Guid id)
    {
        return (await _context.Set<Product>()
        .Include(c => c.ProductModules)
        .FirstOrDefaultAsync(c => c.Id == id))!;
    }

}