using Cykloservis.API.Entities;

namespace Cykloservis.API.Repositories
{
    public class InMemoryCustomerRepository : ICustomerRepository
    {
        private readonly List<Customer> _customers = new()
    {
        new Customer { Id = 1, FirstName = "Jan", LastName = "Novák", Phone = "+420777111222", Email = "jan.novak@example.com" },
        new Customer { Id = 2, FirstName = "Petr", LastName = "Svoboda", Phone = "+420608999888", Email = "petr.svoboda@example.com" },
        new Customer { Id = 3, FirstName = "Eva", LastName = "Dvořáková", Phone = "+420731456789", Email = null }
    };

        public Task<IEnumerable<Customer>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Customer>>(_customers);
        }

        public Task<Customer?> GetByIdAsync(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.Id == id);
            return Task.FromResult(customer);
        }
    }
}