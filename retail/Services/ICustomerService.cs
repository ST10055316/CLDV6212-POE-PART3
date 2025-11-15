using ABCRetailers.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ABCRetailers.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetAllCustomersAsync();
        Task<Customer?> GetCustomerByIdAsync(string id);
        Task<Customer> CreateCustomerAsync(Customer customer);
        Task<Customer> UpdateCustomerAsync(string id, Customer customer);
        Task DeleteCustomerAsync(string id);
        Task<int> GetCustomerCountAsync();
    }
}