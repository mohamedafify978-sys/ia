using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SmartRent.Models;

namespace SmartRent.Data.Interface
{
    public interface INotificationRepository
    {
        Task<IEnumerable<Notification>> GetByUserIdAsync(Guid userId);

        Task AddAsync(Notification notification);

        Task MarkAsReadAsync(Guid notificationId);

        Task MarkAllAsReadAsync(Guid userId);
    }
}