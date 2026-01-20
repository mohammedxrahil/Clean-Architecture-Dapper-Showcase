using CodeShowcase.Core.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CodeShowcase.Core.Services
{
    // Simple Domain Model
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }

    public class CustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _unitOfWork.Repository<Customer>().GetAllAsync();
        }

        public async Task RegisterCustomerAsync(Customer customer)
        {
            // Business Logic here (e.g., validation)
            if (string.IsNullOrEmpty(customer.Name))
                throw new System.ArgumentException("Name is required");

            await _unitOfWork.Repository<Customer>().AddAsync(customer);
            
            // Commit the transaction
            _unitOfWork.Commit();
        }
    }
}
