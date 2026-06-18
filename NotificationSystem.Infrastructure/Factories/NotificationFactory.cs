using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NotificationSystem.Application.Interfaces;
using NotificationSystem.Domain.Interfaces;

namespace NotificationSystem.Infrastructure.Factories
{
    public class NotificationFactory : INotificationFactory
    {
        private readonly Dictionary<string, INotification> _notifications;

        public NotificationFactory(IEnumerable<INotification> notifications)
        {
            _notifications = notifications.ToDictionary(
                x => x.GetType().Name.Replace("Notification", "").ToLower(),
                x => x
            );
        }

        public INotification Create(string type)
        {
            if (_notifications.TryGetValue(type.ToLower(), out var notification))
                return notification;

            throw new ArgumentException("Invalid notification type");
        }
    }
}
