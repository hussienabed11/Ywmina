using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.DTOS;
using Ywmina.Infrastructure.Entites;
using Ywmina.Infrastructure.Data;

namespace Ywmina.Core.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly AppDbContext _context;

        public SubscriptionService(AppDbContext context)
        {
            _context = context;
        }

        // Get all subscriptions
        public async Task<List<Subscription>> GetAllSubscriptions()
        {
            return await _context.Subscriptions.ToListAsync();
        }

        // Add a new subscription
        public async Task<string> AddSubscription(SubscriptionDto dto)
        {
            var subscription = new Subscription
            {
                Email = dto.Email
            };

            _context.Subscriptions.Add(subscription);
            await _context.SaveChangesAsync();

            return "Subscription added successfully";
        }

        // Delete a subscription by Id
        public async Task DeleteSubscription(int id)
        {
            var subscription = await _context.Subscriptions.FindAsync(id);
            if (subscription != null)
            {
                _context.Subscriptions.Remove(subscription);
                await _context.SaveChangesAsync();
            }
        }
    }
}
