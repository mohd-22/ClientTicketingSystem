using ClientTicketingSystem.CORE.Models;
namespace SupportHub.DATA.Repositories.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        public Task<Product> GetProductWithItemsAsync(Guid id);

    }
}