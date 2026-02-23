using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SupportHub.Application.Interfaces;
using SupportHub.Domain.Entities;

namespace SupportHub.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IRepository<Customer> _customerRepository;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(
            IRepository<Customer> customerRepository,
            ILogger<CustomerService> logger)
        {
            _customerRepository = customerRepository;
            _logger = logger;
        }

        public async Task<Customer> CreateAsync(Customer customer)
        {
            customer.CreatedAt = DateTime.UtcNow;
            await _customerRepository.AddAsync(customer);
            _logger.LogInformation("Customer created with ID {CustomerId}", customer.Id);
            return customer;
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
            {
                _logger.LogWarning("Customer with ID {CustomerId} not found", id);
            }
            return customer;
        }

        public async Task<IEnumerable<Ticket>> GetTicketsAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                _logger.LogWarning("Customer with ID {CustomerId} not found", customerId);
                return Enumerable.Empty<Ticket>();
            }

            return customer.Tickets;
        }

        public async Task<Customer> UpdateAsync(int id, Customer customer)
        {
            var existingCustomer = await _customerRepository.GetByIdAsync(id);
            if (existingCustomer == null)
            {
                _logger.LogWarning("Customer with ID {CustomerId} not found", id);
                throw new KeyNotFoundException("Customer not found.");
            }

            existingCustomer.Name = customer.Name;
            existingCustomer.Email = customer.Email;

            await _customerRepository.UpdateAsync(existingCustomer);
            _logger.LogInformation("Customer with ID {CustomerId} updated", id);
            return existingCustomer;
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
            {
                _logger.LogWarning("Customer with ID {CustomerId} not found", id);
                throw new KeyNotFoundException("Customer not found.");
            }

            await _customerRepository.DeleteAsync(customer);
            _logger.LogInformation("Customer with ID {CustomerId} deleted", id);
        }
    }
}