using ABCRetailers.Services.Interfaces;
using ABCRetailers.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ABCRetailers.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly IFunctionsApi _functionsApi;

        public CustomerService(IFunctionsApi functionsApi)
        {
            _functionsApi = functionsApi;
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            return await _functionsApi.GetCustomersAsync();
        }

        public async Task<Customer?> GetCustomerByIdAsync(string id)
        {
            return await _functionsApi.GetCustomerByIdAsync(id); // Fixed method name
        }

        public async Task<Customer> CreateCustomerAsync(Customer customer)
        {
            return await _functionsApi.CreateCustomerAsync(customer);
        }

        public async Task<Customer> UpdateCustomerAsync(string id, Customer customer)
        {
            return await _functionsApi.UpdateCustomerAsync(id, customer);
        }

        public async Task DeleteCustomerAsync(string id)
        {
            await _functionsApi.DeleteCustomerAsync(id);
        }

        public async Task<int> GetCustomerCountAsync()
        {
            var customers = await _functionsApi.GetCustomersAsync();
            return customers.Count;
        }
    }
}