using System.Collections.Generic;
using System.Threading.Tasks;
using Ywmina.Infrastructure.DTOS;
using Ywmina.Infrastructure.Entites;

namespace Ywmina.Core.Interface
{
    public interface ISubscriptionService
    {
        Task<List<Subscription>> GetAllSubscriptions();
        Task<string> AddSubscription(SubscriptionDto dto);
        Task DeleteSubscription(int id);
    }
}
